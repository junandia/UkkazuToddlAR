// Ukkazu ToddlAR — satu APK berisi banyak game AR untuk anak TK/toddler.
// Fondasi bersama: kamera HP jadi latar, gyro + seret layar, UI prosedural,
// suara sintesis. Game pertama: Tangkap Warna & Angka.
// Menambah game baru: buat folder Assets/Scripts/<NamaGame>/ berisi
// partial class Hub (lihat TangkapWarnaAngka.cs) + satu kartu di BuildHub().
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UkkazuToddlAR
{
    public partial class Hub : MonoBehaviour
    {
        public static Hub Instance;
        public Camera PlayerCamera;

        // --- kamera / gyro ---
        WebCamTexture webcam;
        GameObject webcamQuad;
        int webcamQuadW, webcamQuadH, webcamQuadRot;
        float webcamQuadAspect;
        float yaw, pitch, yawOffset;
        bool gyroOn, calibrated, smoothInit;
        Quaternion smoothedRot;
        Vector2 lastDrag;
        bool dragging;

        // --- UI / pengaturan bersama ---
        Canvas canvas;
        Transform safeRoot;
        GameObject hubPanel;
        Text hubSoundText, hubVibrateText, hubInfoText;
        AudioSource audioSource;
        AudioClip popClip, softClip, yayClip;
        bool soundOn = true, vibrateOn = true;
        float musicTimer;

        static readonly Color Navy = new Color32(10, 35, 55, 255);
        static readonly Color Cream = new Color32(255, 248, 230, 255);
        static readonly Color Orange = new Color32(230, 126, 34, 255);
        static readonly Color Teal = new Color32(20, 163, 154, 255);
        static readonly Color Pink = new Color32(240, 120, 170, 255);
        static readonly Color Grey = new Color32(130, 145, 160, 255);
        static readonly Color Brown = new Color32(150, 95, 55, 255);
        static readonly Color ScarfRed = new Color32(220, 50, 50, 255);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (Instance != null) return;
            var go = new GameObject("UkkazuToddlAR");
            DontDestroyOnLoad(go);
            go.AddComponent<Hub>();
        }

        void Awake()
        {
            Instance = this;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            soundOn = PlayerPrefs.GetInt("ToddlARSound", 1) == 1;
            vibrateOn = PlayerPrefs.GetInt("ToddlARVibrate", 1) == 1;
            BuildCamera();
            BuildAudio();
            BuildCanvas();
            BuildHub();
            BuildKidsUI();
            BuildSharedUI();
            BuildCariUI();
            BuildHurufUI();
            BuildHijaiyahUI();
            BuildMusikUI();
            BuildHewanUI();
            ShowHub();
            StartCoroutine(StartWebcam());
            InitGyro();
        }

        void Update()
        {
            ApplySafeArea();
            UpdateLook();
            UpdateWebcamQuad();
            if (kidsActive) KidsUpdate();
            if (cariActive) CariUpdate();
            if (hurufActive) HurufUpdate();
            if (hijaiyahActive) HijaiyahUpdate();
            if (musikActive) MusikUpdate();
            if (hewanActive) HewanUpdate();
            // Musik latar lembut: nada pentatonik pelan bergiliran.
            // Diam saat Musik Bintang supaya nada anak terdengar jelas.
            musicTimer -= Time.deltaTime;
            if (musicTimer <= 0f)
            {
                musicTimer = 1.15f;
                if (soundOn && !musikActive)
                {
                    float[] notes = { 523.25f, 587.33f, 659.25f, 783.99f, 880f };
                    Play(Tone(notes[UnityEngine.Random.Range(0, notes.Length)],
                        0.7f, 0.045f));
                }
            }
        }

        // ================= KAMERA & GYRO =================
        void BuildCamera()
        {
            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
                cam.gameObject.SetActive(false);
            var camGo = new GameObject("PlayerCamera");
            camGo.transform.SetParent(transform, false);
            camGo.transform.position = new Vector3(0f, 1.4f, 0f);
            PlayerCamera = camGo.AddComponent<Camera>();
            PlayerCamera.clearFlags = CameraClearFlags.SolidColor;
            PlayerCamera.backgroundColor = new Color32(135, 206, 235, 255);
            PlayerCamera.fieldOfView = 65f;
            PlayerCamera.nearClipPlane = 0.05f;
            PlayerCamera.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
            var lightGo = new GameObject("Light");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
        }

        IEnumerator StartWebcam()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(
                    UnityEngine.Android.Permission.Camera))
                UnityEngine.Android.Permission.RequestUserPermission(
                    UnityEngine.Android.Permission.Camera);
            yield return new WaitForSeconds(0.5f);
#endif
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                if (hubInfoText != null)
                    hubInfoText.text = "Izin kamera ditolak. Game tetap jalan; " +
                        "izinkan kamera di pengaturan HP untuk mode AR.";
                yield break;
            }
            var devices = WebCamTexture.devices;
            if (devices.Length == 0) yield break;
            string chosen = devices[0].name;
            foreach (var d in devices) if (!d.isFrontFacing) { chosen = d.name; break; }
            webcam = new WebCamTexture(chosen, 1280, 720, 30);
            webcam.Play();
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "CameraBackground";
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(PlayerCamera.transform, false);
            quad.transform.localPosition = new Vector3(0f, 0f, 45f);
            var sh = UnlitShader();
            if (sh != null)
            {
                var mat = new Material(sh);
                mat.mainTexture = webcam;
                quad.GetComponent<Renderer>().material = mat;
            }
            webcamQuad = quad;
            webcamQuadW = 0;
            UpdateWebcamQuad();
        }

        void UpdateWebcamQuad()
        {
            if (webcam == null || webcamQuad == null || !webcam.isPlaying) return;
            int w = webcam.width, hgt = webcam.height;
            if (w < 16 || hgt < 16) return;
            int rot = webcam.videoRotationAngle;
            float aspectNow = PlayerCamera.aspect;
            if (w == webcamQuadW && hgt == webcamQuadH && rot == webcamQuadRot &&
                Mathf.Abs(aspectNow - webcamQuadAspect) < 0.01f) return;
            webcamQuadW = w; webcamQuadH = hgt; webcamQuadRot = rot;
            webcamQuadAspect = aspectNow;
            bool rotated = rot == 90 || rot == 270;
            float texAspect = rotated ? (float)hgt / w : (float)w / hgt;
            float frustumH = 2f * 45f *
                Mathf.Tan(PlayerCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float frustumW = frustumH * aspectNow;
            float worldW, worldH;
            if (texAspect > aspectNow) { worldH = frustumH; worldW = frustumH * texAspect; }
            else { worldW = frustumW; worldH = frustumW / texAspect; }
            worldW *= 1.02f; worldH *= 1.02f;
            var t = webcamQuad.transform;
            t.localRotation = Quaternion.Euler(0f, 0f, -rot);
            float mirror = webcam.videoVerticallyMirrored ? -1f : 1f;
            t.localScale = rotated
                ? new Vector3(worldH, worldW * mirror, 1f)
                : new Vector3(worldW, worldH * mirror, 1f);
        }

        // PENTING: shader bawaan dari Shader.Find("Standard"/"Unlit/...")
        // ter-strip dari build Android karena tidak ada material asset
        // yang mereferensikannya -> Shader.Find mengembalikan null,
        // new Material(null) melempar exception, spawn objek terputus
        // di tengah (balon/karakter tampil pink magenta polos dan
        // tidak terdaftar sebagai target ketuk). Karena itu shader
        // milik sendiri dimuat dari Resources (selalu ikut build).
        static Shader cachedUnlit, cachedTransparent;

        static Shader UnlitShader()
        {
            if (cachedUnlit == null)
            {
                cachedUnlit = Resources.Load<Shader>("ToddlARUnlit");
                if (cachedUnlit == null)
                    cachedUnlit = Shader.Find("Sprites/Default");
                if (cachedUnlit == null)
                    cachedUnlit = Shader.Find("Unlit/Texture");
            }
            return cachedUnlit;
        }

        static Shader TransparentShader()
        {
            if (cachedTransparent == null)
            {
                cachedTransparent =
                    Resources.Load<Shader>("ToddlARTransparent");
                if (cachedTransparent == null)
                    cachedTransparent = Shader.Find("Sprites/Default");
                if (cachedTransparent == null)
                    cachedTransparent = UnlitShader();
            }
            return cachedTransparent;
        }

        // Tidak pernah mengembalikan material dari shader null.
        static Material ColoredMaterial(Color c)
        {
            var s = UnlitShader();
            if (s == null) return null;
            var m = new Material(s);
            m.color = c;
            return m;
        }

        // Pasang warna hanya bila material berhasil dibuat; bila gagal
        // objek tetap tampil dengan material bawaan primitif (putih),
        // bukan pink dan spawn tidak terputus.
        static void ApplyColor(GameObject go, Color c)
        {
            var m = ColoredMaterial(c);
            if (m != null)
                go.GetComponent<Renderer>().material = m;
        }

        void InitGyro()
        {
#if ENABLE_INPUT_SYSTEM
            if (AttitudeSensor.current != null)
            {
                InputSystem.EnableDevice(AttitudeSensor.current);
                gyroOn = true;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = true;
                gyroOn = true;
            }
#endif
        }

        Quaternion ReadGyroRotation()
        {
#if ENABLE_INPUT_SYSTEM
            if (AttitudeSensor.current != null)
            {
                var a = AttitudeSensor.current.attitude.ReadValue();
                return Quaternion.Euler(90f, 0f, 0f) *
                    new Quaternion(a.x, a.y, -a.z, -a.w);
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.gyro.enabled)
            {
                var a = Input.gyro.attitude;
                return Quaternion.Euler(90f, 0f, 0f) *
                    new Quaternion(a.x, a.y, -a.z, -a.w);
            }
#endif
            return Quaternion.Euler(pitch, yaw, 0f);
        }

        // Seret layar = putar pandangan (cadangan tanpa gyro / editor).
        // Ketukan singkat ditangani game anak sebagai "ketuk balon".
        void UpdateLook()
        {
            Vector2? dragPos = null; bool dragActive = false;
#if ENABLE_INPUT_SYSTEM
            if (Touchscreen.current != null &&
                Touchscreen.current.primaryTouch.press.isPressed)
            { dragActive = true; dragPos = Touchscreen.current.primaryTouch.position.ReadValue(); }
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            { dragActive = true; dragPos = Mouse.current.position.ReadValue(); }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0)
            { dragActive = true; dragPos = Input.GetTouch(0).position; }
            else if (Input.GetMouseButton(0))
            { dragActive = true; dragPos = Input.mousePosition; }
#endif
            if (dragActive && dragPos.HasValue)
            {
                if (dragging)
                {
                    Vector2 d = dragPos.Value - lastDrag;
                    yaw += d.x * 0.14f;
                    pitch = Mathf.Clamp(pitch - d.y * 0.14f, -50f, 50f);
                }
                lastDrag = dragPos.Value; dragging = true;
            }
            else dragging = false;

            Quaternion rot = gyroOn ? ReadGyroRotation()
                : Quaternion.Euler(pitch, yaw, 0f);
            if (!calibrated)
            {
                yawOffset = -rot.eulerAngles.y;
                calibrated = true;
            }
            rot = Quaternion.Euler(0f, yawOffset, 0f) * rot;
            Vector3 fwd = rot * Vector3.forward;
            if (Mathf.Abs(fwd.y) < 0.985f)
                rot = Quaternion.LookRotation(fwd, Vector3.up);
            if (!smoothInit) { smoothedRot = rot; smoothInit = true; }
            else
            {
                float k = 1f - Mathf.Exp(-10f * Time.deltaTime);
                if (Quaternion.Angle(smoothedRot, rot) > 0.04f)
                    smoothedRot = Quaternion.Slerp(smoothedRot, rot, k);
            }
            PlayerCamera.transform.rotation = smoothedRot;
        }

        // ================= AUDIO SINTESIS =================
        void BuildAudio()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            popClip = Tone(660f, 0.12f, 0.4f);
            softClip = Tone(330f, 0.25f, 0.22f);
            yayClip = Tone(880f, 0.3f, 0.35f);
        }

        static AudioClip Tone(float freq, float seconds, float volume)
        {
            int rate = 22050;
            int count = Mathf.Max(1, (int)(rate * seconds));
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / rate;
                float env = 1f - (float)i / count;
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * volume * env;
            }
            var clip = AudioClip.Create("tone" + freq, count, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        void Play(AudioClip clip)
        {
            if (soundOn && clip != null) audioSource.PlayOneShot(clip);
        }

        void PlayMelody(params float[] freqs)
        {
            if (soundOn) StartCoroutine(MelodyRoutine(freqs));
        }

        IEnumerator MelodyRoutine(float[] freqs)
        {
            foreach (float f in freqs)
            {
                audioSource.PlayOneShot(Tone(f, 0.35f, 0.3f));
                yield return new WaitForSeconds(0.16f);
            }
        }

        void Vibrate()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (vibrateOn) Handheld.Vibrate();
#endif
        }

        void SaveSharedSettings()
        {
            PlayerPrefs.SetInt("ToddlARSound", soundOn ? 1 : 0);
            PlayerPrefs.SetInt("ToddlARVibrate", vibrateOn ? 1 : 0);
            PlayerPrefs.Save();
        }

        // ================= UI BERSAMA =================
        static Font UiFont()
        {
            var f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        static void AddOutline(Graphic g, float dist = 2f)
        {
            var o = g.gameObject.AddComponent<Outline>();
            o.effectColor = Navy;
            o.effectDistance = new Vector2(dist, -dist);
            o.useGraphicAlpha = false;
        }

        void BuildCanvas()
        {
            var go = new GameObject("Canvas");
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.transform.SetParent(transform, false);
                es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            var safe = new GameObject("SafeRoot");
            safe.transform.SetParent(canvas.transform, false);
            var rt = safe.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            safeRoot = safe.transform;
        }

        void ApplySafeArea()
        {
            if (safeRoot == null || Screen.width <= 0 || Screen.height <= 0) return;
            Rect sa = Screen.safeArea;
            var rt = safeRoot.GetComponent<RectTransform>();
            Vector2 min = new Vector2(sa.xMin / Screen.width,
                sa.yMin / Screen.height);
            Vector2 max = new Vector2(sa.xMax / Screen.width,
                sa.yMax / Screen.height);
            if (rt.anchorMin != min) rt.anchorMin = min;
            if (rt.anchorMax != max) rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        Text MakeText(Transform parent, string text, int size, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin,
            Vector2 offsetMax, TextAnchor align = TextAnchor.MiddleCenter,
            bool bold = false)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text; t.font = UiFont(); t.fontSize = size; t.color = color;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.alignment = align; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = t.rectTransform;
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            AddOutline(t, size >= 60 ? 3f : 2f);
            return t;
        }

        Image MakeBox(Transform parent, string name, Color color,
            Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size,
            Sprite sprite = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            img.sprite = sprite;
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor; rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return img;
        }

        Button MakeButton(Transform parent, string label, Color bg,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin,
            Vector2 offsetMax, Action onClick, int fontSize = 40)
        {
            var go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bg;
            AddOutline(img, 3f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            if (!string.IsNullOrEmpty(label))
                MakeText(go.transform, label, fontSize, Color.white,
                    Vector2.zero, Vector2.one, new Vector2(16, 0),
                    new Vector2(-16, 0), TextAnchor.MiddleCenter, true);
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        GameObject MakePanel(string name, Color bg)
        {
            var go = new GameObject(name);
            go.transform.SetParent(safeRoot, false);
            var img = go.AddComponent<Image>();
            img.color = bg;
            img.raycastTarget = bg.a > 0.01f;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return go;
        }

        // Ikon prosedural putih; warna via Image.color.
        static class Sprites
        {
            static readonly Dictionary<string, Sprite> Cache =
                new Dictionary<string, Sprite>();

            static Sprite Make(string name, Func<float, float, bool> inside,
                int n = 128)
            {
                if (Cache.TryGetValue(name, out var s)) return s;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
                var px = new Color[n * n];
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float u = (x + 0.5f) / n * 2f - 1f;
                        float v = (y + 0.5f) / n * 2f - 1f;
                        px[y * n + x] = inside(u, v)
                            ? Color.white : new Color(1f, 1f, 1f, 0f);
                    }
                tex.SetPixels(px);
                tex.Apply();
                s = Sprite.Create(tex, new Rect(0, 0, n, n),
                    new Vector2(0.5f, 0.5f));
                Cache[name] = s;
                return s;
            }

            public static Sprite Circle => Make("circle",
                (u, v) => u * u + v * v <= 0.96f);
            public static Sprite Ring => Make("ring", (u, v) =>
            {
                float d = Mathf.Sqrt(u * u + v * v);
                return d <= 0.98f && d >= 0.82f;
            });
            public static Sprite Heart => Make("heart", (u, v) =>
            {
                float a = (u + 0.38f) * (u + 0.38f) + (v - 0.34f) * (v - 0.34f);
                float b = (u - 0.38f) * (u - 0.38f) + (v - 0.34f) * (v - 0.34f);
                return a <= 0.30f || b <= 0.30f ||
                    (Mathf.Abs(u) <= 0.78f * (v + 0.92f) / 1.22f && v <= 0.30f);
            });
            public static Sprite Star => Make("star", (u, v) =>
            {
                float r = Mathf.Sqrt(u * u + v * v);
                float ang = Mathf.Atan2(v, u);
                float edge = 0.55f + 0.42f *
                    Mathf.Pow(Mathf.Abs(Mathf.Cos(2.5f * (ang - Mathf.PI / 2f))), 0.7f);
                return r <= edge;
            });
            public static Sprite Diamond => Make("diamond",
                (u, v) => Mathf.Abs(u) + Mathf.Abs(v) <= 0.9f);
        }

        // Ukkas si tupai syal merah, digambar prosedural dari lingkaran.
        void MakeMascot(Transform parent, Vector2 anchor, Vector2 pos, float size)
        {
            var root = new GameObject("Ukkas");
            root.transform.SetParent(parent, false);
            var rt = root.AddComponent<RectTransform>();
            rt.anchorMin = anchor; rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size, size);
            // Ekor besar di belakang kanan.
            MakeBox(root.transform, "Tail", Brown, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(size * 0.34f, size * 0.16f),
                new Vector2(size * 0.55f, size * 0.8f), Sprites.Circle);
            // Telinga.
            MakeBox(root.transform, "EarL", Brown, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(-size * 0.24f, size * 0.4f),
                new Vector2(size * 0.24f, size * 0.34f), Sprites.Circle);
            MakeBox(root.transform, "EarR", Brown, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(size * 0.24f, size * 0.4f),
                new Vector2(size * 0.24f, size * 0.34f), Sprites.Circle);
            // Kepala + moncong krem.
            MakeBox(root.transform, "Head", Brown, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, size * 0.08f),
                new Vector2(size * 0.72f, size * 0.72f), Sprites.Circle);
            MakeBox(root.transform, "Muzzle", Cream, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -size * 0.08f),
                new Vector2(size * 0.42f, size * 0.3f), Sprites.Circle);
            // Mata + hidung.
            MakeBox(root.transform, "EyeL", Navy, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(-size * 0.15f, size * 0.18f),
                new Vector2(size * 0.09f, size * 0.12f), Sprites.Circle);
            MakeBox(root.transform, "EyeR", Navy, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(size * 0.15f, size * 0.18f),
                new Vector2(size * 0.09f, size * 0.12f), Sprites.Circle);
            MakeBox(root.transform, "Nose", ScarfRed, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, size * 0.02f),
                new Vector2(size * 0.11f, size * 0.08f), Sprites.Circle);
            // Syal merah khas Ukkas.
            MakeBox(root.transform, "Scarf", ScarfRed, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0f, -size * 0.3f),
                new Vector2(size * 0.66f, size * 0.2f), Sprites.Circle);
        }

        // ================= LAYAR HUB =================
        void BuildHub()
        {
            hubPanel = MakePanel("Hub", new Color32(20, 90, 110, 150));
            MakeMascot(hubPanel.transform, new Vector2(0.5f, 1f),
                new Vector2(-720f, -105f), 170f);
            MakeText(hubPanel.transform, "UKKAZU ToddlAR", 92, Color.white,
                new Vector2(0f, 0.85f), new Vector2(1f, 0.995f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            MakeText(hubPanel.transform,
                "Pilih game, putar badanmu, main di ruanganmu!",
                36, Cream, new Vector2(0f, 0.78f), new Vector2(1f, 0.855f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);

            // Enam game dalam kisi 3 x 2 kartu besar.
            HubCard(0, 0, "TANGKAP WARNA\n& ANGKA",
                "Ketuk balon warna dan angka", Orange, EnterKidsGame);
            HubCard(1, 0, "UKKAS CARI\nBINTANG",
                "Cari Ukkas yang bersembunyi", Teal, EnterCariGame);
            HubCard(2, 0, "TANGKAP\nHURUF",
                "Ketuk huruf A sampai Z", Pink, EnterHurufGame);
            HubCard(0, 1, "HIJAIYAH\nTERBANG",
                "Ketuk huruf hijaiyah", new Color32(90, 170, 90, 255),
                EnterHijaiyahGame);
            HubCard(1, 1, "MUSIK\nBINTANG",
                "Ketuk bintang, buat lagu", new Color32(150, 100, 210, 255),
                EnterMusikGame);
            HubCard(2, 1, "HEWAN JINAK\nUKKAS",
                "Beri makan dan elus hewan", new Color32(230, 160, 60, 255),
                EnterHewanGame);

            var snd = MakeButton(hubPanel.transform, "", Navy,
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(80f, 36f), new Vector2(520f, 128f),
                () =>
                {
                    soundOn = !soundOn; SaveSharedSettings();
                    RefreshHubSettings(); Play(popClip);
                }, 34);
            hubSoundText = snd.GetComponentInChildren<Text>();
            var vib = MakeButton(hubPanel.transform, "", Navy,
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(550f, 36f), new Vector2(990f, 128f),
                () =>
                {
                    vibrateOn = !vibrateOn; SaveSharedSettings();
                    RefreshHubSettings();
                }, 34);
            hubVibrateText = vib.GetComponentInChildren<Text>();
            hubInfoText = MakeText(hubPanel.transform,
                "Game lain segera hadir — Ukkazu Studio", 28,
                Cream, new Vector2(0.55f, 0f), new Vector2(1f, 0.09f),
                new Vector2(0f, 36f), new Vector2(-80f, 0f),
                TextAnchor.MiddleRight);
            RefreshHubSettings();
        }

        void HubCard(int col, int row, string title, string sub, Color bg,
            Action onClick)
        {
            float w = 560f, h = 280f, gapX = 40f, gapY = 36f;
            float totalW = w * 3 + gapX * 2;
            float x = -totalW / 2f + col * (w + gapX);
            float yTop = 150f - row * (h + gapY);
            var btn = MakeButton(hubPanel.transform, "", bg,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(x, yTop - h), new Vector2(x + w, yTop),
                onClick, 40);
            int index = row * 3 + col;
            if (index == 0)
            {
                var cols = new[]
                {
                    new Color32(231, 76, 60, 255),
                    new Color32(245, 197, 66, 255),
                    new Color32(52, 152, 219, 255),
                };
                for (int i = 0; i < 3; i++)
                    MakeBox(btn.transform, "Balloon" + i, cols[i],
                        new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2((i - 1) * 130f, -58f),
                        new Vector2(105f, 125f), Sprites.Circle);
                MakeText(btn.transform, "3", 68, Color.white,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(-52f, -150f), new Vector2(52f, -30f),
                    TextAnchor.MiddleCenter, true);
            }
            else if (index == 1)
            {
                MakeBox(btn.transform, "Icon",
                    new Color32(245, 197, 40, 255),
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(-80f, -66f), new Vector2(130f, 130f),
                    Sprites.Star);
                MakeMascot(btn.transform, new Vector2(0.5f, 1f),
                    new Vector2(95f, -72f), 135f);
            }
            else if (index == 2)
            {
                MakeText(btn.transform, "A  B  C", 84, Color.white,
                    new Vector2(0f, 0.6f), new Vector2(1f, 0.99f),
                    Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            }
            else if (index == 3)
            {
                MakeBox(btn.transform, "Icon",
                    new Color32(245, 197, 40, 255),
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(-95f, -66f), new Vector2(125f, 125f),
                    Sprites.Star);
                MakeText(btn.transform, "Ba", 84, Color.white,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(10f, -150f), new Vector2(190f, -30f),
                    TextAnchor.MiddleCenter, true);
            }
            else if (index == 4)
            {
                var cols = new[]
                {
                    new Color32(231, 76, 60, 255),
                    new Color32(245, 197, 66, 255),
                    new Color32(60, 190, 90, 255),
                    new Color32(52, 152, 219, 255),
                };
                for (int i = 0; i < 4; i++)
                    MakeBox(btn.transform, "Note" + i, cols[i],
                        new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2((i - 1.5f) * 105f, -62f - (i % 2) * 26f),
                        new Vector2(95f, 95f), Sprites.Star);
            }
            else
            {
                MakeBox(btn.transform, "Icon", Pink,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(-85f, -66f), new Vector2(125f, 125f),
                    Sprites.Heart);
                MakeMascot(btn.transform, new Vector2(0.5f, 1f),
                    new Vector2(95f, -72f), 135f);
            }
            MakeText(btn.transform, title, 50, Color.white,
                new Vector2(0f, 0.26f), new Vector2(1f, 0.62f),
                new Vector2(14f, 0f), new Vector2(-14f, 0f),
                TextAnchor.MiddleCenter, true);
            MakeText(btn.transform, sub, 31, Color.white,
                new Vector2(0f, 0.02f), new Vector2(1f, 0.26f),
                new Vector2(16f, 0f), new Vector2(-16f, 0f),
                TextAnchor.MiddleCenter, true);
        }

        void RefreshHubSettings()
        {
            if (hubSoundText != null)
                hubSoundText.text = "SUARA: " + (soundOn ? "NYALA" : "MATI");
            if (hubVibrateText != null)
                hubVibrateText.text = "GETAR: " + (vibrateOn ? "NYALA" : "MATI");
        }

        void ShowHub()
        {
            KidsCleanup();
            CariCleanup();
            HurufCleanup();
            HijaiyahCleanup();
            MusikCleanup();
            HewanCleanup();
            if (parentPanel != null) parentPanel.SetActive(false);
            if (hubPanel != null) hubPanel.SetActive(true);
            RefreshHubSettings();
        }
    }
}
