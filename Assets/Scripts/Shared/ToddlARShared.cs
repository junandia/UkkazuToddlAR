// Fondasi bersama semua game Ukkazu ToddlAR: gerbang kartu keamanan,
// panel orang tua bersama, deteksi ketuk generik, HUD game standar,
// dan karakter 3D prosedural (Ukkas/Momo/Boni/hewan/benda).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UkkazuToddlAR
{
    public partial class Hub
    {
        enum CharKind { Ukkas, Momo, Boni, Cat, Chicken, Apple, Ball, StarItem }

        Action safetyContinue;
        GameObject parentPanel;
        Text parentTitleText, parentSoundText;
        Button parentExtraButton;
        Text parentExtraText;
        Action parentExtraAction;

        // ================= GERBANG KEAMANAN =================
        // Kartu keamanan orang tua tampil sekali sebelum game pertama;
        // sesudah itu langsung masuk game yang dipilih.
        void EnterWithSafety(Action start)
        {
            if (hubPanel != null) hubPanel.SetActive(false);
            PlayMelody(523.25f, 659.25f, 783.99f);
            if (PlayerPrefs.GetInt("ToddlARKidsSafetySeen", 0) == 0)
            {
                safetyContinue = start;
                kidsSafetyPanel.SetActive(true);
            }
            else start();
        }

        void ExitToHub()
        {
            ShowHub();
            Play(popClip);
        }

        // ================= PANEL ORANG TUA BERSAMA =================
        void BuildSharedUI()
        {
            parentPanel = MakePanel("ParentSettings",
                new Color32(10, 35, 55, 200));
            var card = MakeBox(parentPanel.transform, "Card", Cream,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1100f, 780f));
            card.raycastTarget = true;
            parentTitleText = MakeText(card.transform, "PENGATURAN ORANG TUA",
                54, Navy, new Vector2(0f, 0.85f), Vector2.one,
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            parentTitleText.GetComponent<Outline>().enabled = false;
            MakeText(card.transform,
                "Tanpa iklan dan tanpa pembelian di area anak.\n" +
                "Dampingi anak, main di ruangan lapang,\n" +
                "berhenti bila anak pusing atau lelah.",
                38, Navy, new Vector2(0.06f, 0.66f), new Vector2(0.94f, 0.85f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true)
                .GetComponent<Outline>().enabled = false;
            parentExtraButton = MakeButton(card.transform, "", Orange,
                new Vector2(0f, 0f), new Vector2(0.5f, 0f),
                new Vector2(60f, 300f), new Vector2(-20f, 420f),
                () =>
                {
                    if (parentExtraAction != null) parentExtraAction();
                    RefreshParentSoundText();
                }, 38);
            parentExtraText = parentExtraButton.GetComponentInChildren<Text>();
            var snd = MakeButton(card.transform, "", Teal,
                new Vector2(0.5f, 0f), new Vector2(1f, 0f),
                new Vector2(20f, 300f), new Vector2(-60f, 420f),
                () =>
                {
                    soundOn = !soundOn; SaveSharedSettings();
                    RefreshParentSoundText(); Play(popClip);
                }, 38);
            parentSoundText = snd.GetComponentInChildren<Text>();
            MakeButton(card.transform, "KELUAR KE HUB", Pink,
                new Vector2(0f, 0f), new Vector2(0.5f, 0f),
                new Vector2(60f, 170f), new Vector2(-20f, 280f),
                ExitToHub, 38);
            MakeButton(card.transform, "TUTUP", Navy,
                new Vector2(0.5f, 0f), new Vector2(1f, 0f),
                new Vector2(20f, 170f), new Vector2(-60f, 280f),
                () => parentPanel.SetActive(false), 38);
            parentPanel.SetActive(false);
        }

        void RefreshParentSoundText()
        {
            if (parentSoundText != null)
                parentSoundText.text = "SUARA: " + (soundOn ? "NYALA" : "MATI");
        }

        // extraLabel/extraAction: pengaturan khusus game (boleh null).
        void OpenParentSettings(string title, string extraLabel,
            Action extraAction)
        {
            parentTitleText.text = title;
            parentExtraAction = extraAction;
            parentExtraButton.gameObject.SetActive(
                !string.IsNullOrEmpty(extraLabel));
            if (parentExtraText != null) parentExtraText.text = extraLabel;
            RefreshParentSoundText();
            parentPanel.SetActive(true);
            Play(popClip);
        }

        bool ParentPanelOpen =>
            parentPanel != null && parentPanel.activeSelf;

        // ================= HUD GAME STANDAR =================
        // Banner instruksi raksasa + bintang + pujian + tombol tahan
        // RUMAH (kiri atas) dan ORANG TUA (kanan bawah).
        GameObject MakeGameHud(string name, Action onParent,
            out Text instruction, out Text praise, out Text starsText,
            out Image chip)
        {
            var hud = MakePanel(name, new Color(0f, 0f, 0f, 0f));
            hud.GetComponent<Image>().raycastTarget = false;
            var banner = MakeBox(hud.transform, "Banner",
                new Color32(255, 248, 230, 235), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -24f),
                new Vector2(1250f, 170f));
            banner.raycastTarget = false;
            chip = MakeBox(banner.transform, "Chip", Teal,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(36f, 0f), new Vector2(120f, 120f), Sprites.Circle);
            instruction = MakeText(banner.transform, "", 76, Navy,
                Vector2.zero, Vector2.one, new Vector2(180f, 0f),
                new Vector2(-30f, 0f), TextAnchor.MiddleCenter, true);
            instruction.GetComponent<Outline>().enabled = false;
            MakeBox(hud.transform, "StarIcon",
                new Color32(245, 197, 40, 255), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-330f, -95f),
                new Vector2(110f, 110f), Sprites.Star);
            starsText = MakeText(hud.transform, "0", 84, Color.white,
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-260f, -170f), new Vector2(-40f, -20f),
                TextAnchor.MiddleLeft, true);
            praise = MakeText(hud.transform, "", 120,
                new Color32(245, 197, 40, 255), new Vector2(0f, 0.55f),
                new Vector2(1f, 0.8f), Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, true);
            MakeMascot(hud.transform, new Vector2(0f, 0f),
                new Vector2(150f, 150f), 240f);
            MakeHoldButton(hud.transform, "RUMAH\n(tahan)",
                new Vector2(0f, 1f), new Vector2(44f, -44f),
                new Vector2(190f, 130f), ExitToHub);
            MakeHoldButton(hud.transform, "ORANG TUA\n(tahan)",
                new Vector2(1f, 0f), new Vector2(-44f, 44f),
                new Vector2(230f, 130f), onParent);
            hud.SetActive(false);
            return hud;
        }

        // ================= INPUT GENERIK =================
        bool PointerState(out Vector2 pos, out bool pressed,
            out bool released, out bool held)
        {
            pos = Vector2.zero; pressed = released = held = false;
#if ENABLE_INPUT_SYSTEM
            if (Touchscreen.current != null &&
                (Touchscreen.current.primaryTouch.press.isPressed ||
                 Touchscreen.current.primaryTouch.press
                     .wasReleasedThisFrame))
            {
                var touch = Touchscreen.current.primaryTouch;
                pos = touch.position.ReadValue();
                pressed = touch.press.wasPressedThisFrame;
                released = touch.press.wasReleasedThisFrame;
                held = touch.press.isPressed;
            }
            else if (Mouse.current != null)
            {
                pos = Mouse.current.position.ReadValue();
                pressed = Mouse.current.leftButton.wasPressedThisFrame;
                released = Mouse.current.leftButton.wasReleasedThisFrame;
                held = Mouse.current.leftButton.isPressed;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position;
                pressed = t.phase == TouchPhase.Began;
                released = t.phase == TouchPhase.Ended;
                held = t.phase != TouchPhase.Ended;
            }
            else
            {
                pos = Input.mousePosition;
                pressed = Input.GetMouseButtonDown(0);
                released = Input.GetMouseButtonUp(0);
                held = Input.GetMouseButton(0);
            }
#endif
            return true;
        }

        // Ketukan singkat (bukan seretan memutar pandangan), di luar
        // sudut tombol RUMAH/ORANG TUA.
        void DetectTapGeneric(Action<Vector2> onTap)
        {
            PointerState(out Vector2 pos, out bool pressed,
                out bool released, out bool _);
            if (pressed)
            {
                tapTracking = true;
                tapStartPos = pos;
                tapStartTime = Time.time;
            }
            if (released && tapTracking)
            {
                tapTracking = false;
                // Ambang longgar ramah jari anak: ketukan boleh agak
                // lama dan agak bergeser, tetap dihitung ketuk.
                if (Time.time - tapStartTime > 0.7f) return;
                if (Vector2.Distance(pos, tapStartPos) > 110f) return;
                if (pos.x < Screen.width * 0.14f &&
                    pos.y > Screen.height * 0.82f) return;
                if (pos.x > Screen.width * 0.84f &&
                    pos.y < Screen.height * 0.18f) return;
                SpawnTapRipple(pos);
                onTap(pos);
            }
        }

        // Umpan balik visual tiap ketukan terbaca: bintang kuning
        // membesar lalu memudar di titik ketuk, mengenai apa pun.
        void SpawnTapRipple(Vector2 screenPos)
        {
            if (canvas == null) return;
            var img = MakeBox(canvas.transform, "TapRipple",
                new Color32(245, 197, 40, 255), Vector2.zero,
                new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(70f, 70f), Sprites.Star);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            float sx = 1920f / Mathf.Max(1, Screen.width);
            float sy = 1080f / Mathf.Max(1, Screen.height);
            rt.anchoredPosition = new Vector2(screenPos.x * sx,
                screenPos.y * sy);
            StartCoroutine(TapRippleRoutine(img));
        }

        System.Collections.IEnumerator TapRippleRoutine(Image img)
        {
            float t = 0f;
            while (t < 0.45f && img != null)
            {
                t += Time.deltaTime;
                float k = t / 0.45f;
                float size = Mathf.Lerp(70f, 190f, k);
                img.rectTransform.sizeDelta = new Vector2(size, size);
                var c = img.color;
                c.a = 1f - k;
                img.color = c;
                yield return null;
            }
            if (img != null) Destroy(img.gameObject);
        }

        // Balon yang kena ketuk: raycast dulu, cadangan balon terdekat
        // di layar dalam radius besar ramah jari anak.
        Balloon FindBalloonAt(Vector2 screenPos)
        {
            Ray ray = PlayerCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit rh, 30f))
            {
                foreach (var b in balloons)
                    if (b.go != null &&
                        rh.transform.IsChildOf(b.go.transform))
                        return b;
            }
            Balloon hit = null;
            float best = 220f;
            foreach (var b in balloons)
            {
                if (b.go == null) continue;
                Vector3 sp = PlayerCamera.WorldToScreenPoint(
                    b.go.transform.position);
                if (sp.z < 0f) continue;
                float d = Vector2.Distance(screenPos,
                    new Vector2(sp.x, sp.y));
                if (d < best) { best = d; hit = b; }
            }
            return hit;
        }

        bool TapHitsObject(Vector2 screenPos, GameObject target,
            float screenRadius = 240f)
        {
            if (target == null) return false;
            Ray ray = PlayerCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit rh, 30f) &&
                rh.transform.IsChildOf(target.transform))
                return true;
            Vector3 sp = PlayerCamera.WorldToScreenPoint(
                target.transform.position);
            if (sp.z < 0f) return false;
            return Vector2.Distance(screenPos, new Vector2(sp.x, sp.y)) <=
                screenRadius;
        }

        // Animasi balon + confetti bersama (dipakai beberapa game).
        void AnimateBalloons()
        {
            foreach (var b in balloons)
            {
                if (b.go == null) continue;
                float bob = Mathf.Sin(Time.time * 1.6f + b.phase) * 0.09f;
                float sway = Mathf.Sin(Time.time * 1.1f + b.phase) * 0.06f;
                float wig = Time.time < b.wiggleUntil
                    ? Mathf.Sin(Time.time * 30f) * 0.05f : 0f;
                b.go.transform.position = b.basePos +
                    new Vector3(sway + wig, bob, 0f);
                FaceCamera(b.go.transform);
            }
        }

        void UpdateConfetti()
        {
            for (int i = confetti.Count - 1; i >= 0; i--)
            {
                var c = confetti[i];
                c.life -= Time.deltaTime;
                if (c.life <= 0f || c.go == null)
                {
                    if (c.go != null) Destroy(c.go);
                    confetti.RemoveAt(i);
                    continue;
                }
                c.vel += Vector3.down * 2.2f * Time.deltaTime;
                c.go.transform.position += c.vel * Time.deltaTime;
                c.go.transform.Rotate(180f * Time.deltaTime,
                    240f * Time.deltaTime, 0f);
            }
        }

        void ClearBalloonsAndConfetti()
        {
            foreach (var b in balloons)
                if (b.go != null) Destroy(b.go);
            balloons.Clear();
            foreach (var c in confetti)
                if (c.go != null) Destroy(c.go);
            confetti.Clear();
        }

        // Objek menghadap kamera (wajah dibangun ke arah -Z lokal).
        void FaceCamera(Transform t)
        {
            Vector3 toCam = PlayerCamera.transform.position - t.position;
            toCam.y = 0f;
            if (toCam.sqrMagnitude > 0.01f)
                t.rotation = Quaternion.LookRotation(-toCam, Vector3.up);
        }

        // Posisi melayang di arah yaw tertentu dari kamera.
        Vector3 OrbitPos(float yawDeg, float dist, float height)
        {
            float rad = yawDeg * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(rad) * dist, height,
                Mathf.Cos(rad) * dist);
        }

        float CamYaw => PlayerCamera.transform.eulerAngles.y;

        // ================= KARAKTER 3D PROSEDURAL =================
        static GameObject Part(Transform parent, PrimitiveType type,
            Color color, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            ApplyColor(go, color);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            return go;
        }

        static void Eyes(Transform root, float y, float z, float spread,
            float size, Color color)
        {
            foreach (float sx in new[] { -spread, spread })
                Part(root, PrimitiveType.Sphere, color,
                    new Vector3(sx, y, z), Vector3.one * size);
        }

        static void Cheeks(Transform root, float y, float z, float spread)
        {
            foreach (float sx in new[] { -spread, spread })
                Part(root, PrimitiveType.Sphere, Pink,
                    new Vector3(sx, y, z), new Vector3(0.13f, 0.08f, 0.05f));
        }

        // Sprite 2D jadi quad melayang (bintang/hati/glyph hijaiyah).
        static GameObject SpriteQuad(Transform parent, Texture tex,
            Color color, Vector3 pos, float size)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * size;
            var sh = TransparentShader();
            if (sh != null)
            {
                var mat = new Material(sh);
                mat.mainTexture = tex;
                mat.color = color;
                go.GetComponent<Renderer>().material = mat;
            }
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            return go;
        }

        GameObject MakeCharacter(CharKind kind, Vector3 pos, float scale = 1f)
        {
            var root = new GameObject("Char_" + kind);
            root.transform.position = pos;
            root.transform.localScale = Vector3.one * scale;
            var tap = root.AddComponent<SphereCollider>();
            tap.radius = 0.75f;
            var cream = Cream;
            switch (kind)
            {
                case CharKind.Ukkas:
                    Part(root.transform, PrimitiveType.Sphere, Brown,
                        new Vector3(0.42f, 0.25f, 0.28f),
                        new Vector3(0.45f, 0.85f, 0.45f)); // ekor besar
                    Part(root.transform, PrimitiveType.Sphere, Brown,
                        new Vector3(0f, -0.28f, 0f),
                        new Vector3(0.62f, 0.7f, 0.55f)); // badan
                    Part(root.transform, PrimitiveType.Sphere, cream,
                        new Vector3(0f, -0.32f, -0.2f),
                        new Vector3(0.4f, 0.48f, 0.3f)); // perut
                    foreach (float sx in new[] { -0.24f, 0.24f })
                        Part(root.transform, PrimitiveType.Sphere, Brown,
                            new Vector3(sx, 0.62f, 0f),
                            new Vector3(0.2f, 0.34f, 0.16f)); // telinga
                    Part(root.transform, PrimitiveType.Sphere, Brown,
                        new Vector3(0f, 0.28f, 0f),
                        new Vector3(0.72f, 0.68f, 0.62f)); // kepala
                    Part(root.transform, PrimitiveType.Sphere, cream,
                        new Vector3(0f, 0.12f, -0.26f),
                        new Vector3(0.42f, 0.3f, 0.26f)); // moncong
                    Eyes(root.transform, 0.4f, -0.3f, 0.15f, 0.09f, Navy);
                    Cheeks(root.transform, 0.2f, -0.3f, 0.27f);
                    Part(root.transform, PrimitiveType.Sphere, ScarfRed,
                        new Vector3(0f, 0.2f, -0.4f),
                        new Vector3(0.11f, 0.08f, 0.08f)); // hidung
                    Part(root.transform, PrimitiveType.Cylinder, ScarfRed,
                        new Vector3(0f, -0.08f, 0f),
                        new Vector3(0.58f, 0.13f, 0.58f)); // syal merah
                    Part(root.transform, PrimitiveType.Cube, ScarfRed,
                        new Vector3(0.24f, -0.32f, -0.24f),
                        new Vector3(0.16f, 0.34f, 0.05f)); // ujung syal
                    break;
                case CharKind.Momo:
                    Part(root.transform, PrimitiveType.Sphere,
                        new Color32(120, 95, 80, 255), new Vector3(0f, -0.1f, 0f),
                        new Vector3(0.72f, 0.88f, 0.6f)); // badan burung hantu
                    Part(root.transform, PrimitiveType.Sphere, cream,
                        new Vector3(0f, -0.24f, -0.22f),
                        new Vector3(0.48f, 0.56f, 0.3f)); // perut
                    foreach (float sx in new[] { -0.42f, 0.42f })
                        Part(root.transform, PrimitiveType.Sphere,
                            new Color32(100, 78, 64, 255),
                            new Vector3(sx, -0.08f, 0.05f),
                            new Vector3(0.24f, 0.6f, 0.4f)); // sayap
                    foreach (float sx in new[] { -0.26f, 0.26f })
                        Part(root.transform, PrimitiveType.Cylinder,
                            new Color32(120, 95, 80, 255),
                            new Vector3(sx, 0.48f, 0f),
                            new Vector3(0.12f, 0.2f, 0.12f)); // jambul
                    foreach (float sx in new[] { -0.17f, 0.17f })
                    {
                        Part(root.transform, PrimitiveType.Sphere, Color.white,
                            new Vector3(sx, 0.18f, -0.3f),
                            Vector3.one * 0.3f); // mata besar
                        Part(root.transform, PrimitiveType.Sphere, Navy,
                            new Vector3(sx, 0.18f, -0.44f),
                            Vector3.one * 0.12f);
                        // Kacamata bulat khas Momo.
                        SpriteQuad(root.transform, Sprites.Ring.texture, Navy,
                            new Vector3(sx, 0.18f, -0.46f), 0.42f);
                    }
                    Part(root.transform, PrimitiveType.Cylinder, Orange,
                        new Vector3(0f, -0.02f, -0.34f),
                        new Vector3(0.14f, 0.1f, 0.14f)); // paruh
                    Cheeks(root.transform, 0.0f, -0.3f, 0.3f);
                    break;
                case CharKind.Boni:
                    Part(root.transform, PrimitiveType.Sphere, Color.white,
                        new Vector3(0f, -0.3f, 0f),
                        new Vector3(0.6f, 0.66f, 0.54f)); // badan
                    foreach (float sx in new[] { -0.16f, 0.16f })
                    {
                        Part(root.transform, PrimitiveType.Sphere, Color.white,
                            new Vector3(sx, 0.72f, 0f),
                            new Vector3(0.18f, 0.62f, 0.12f)); // telinga panjang
                        Part(root.transform, PrimitiveType.Sphere, Pink,
                            new Vector3(sx, 0.72f, -0.05f),
                            new Vector3(0.09f, 0.44f, 0.05f));
                    }
                    Part(root.transform, PrimitiveType.Sphere, Color.white,
                        new Vector3(0f, 0.24f, 0f),
                        new Vector3(0.66f, 0.62f, 0.58f)); // kepala
                    Eyes(root.transform, 0.36f, -0.29f, 0.14f, 0.09f, Navy);
                    Cheeks(root.transform, 0.16f, -0.29f, 0.26f);
                    Part(root.transform, PrimitiveType.Sphere, Pink,
                        new Vector3(0f, 0.22f, -0.34f),
                        new Vector3(0.1f, 0.07f, 0.07f)); // hidung
                    Part(root.transform, PrimitiveType.Cube, Color.white,
                        new Vector3(0f, 0.08f, -0.32f),
                        new Vector3(0.14f, 0.14f, 0.04f)); // gigi
                    break;
                case CharKind.Cat:
                    var catCol = new Color32(245, 180, 110, 255);
                    Part(root.transform, PrimitiveType.Sphere, catCol,
                        new Vector3(0f, -0.3f, 0f),
                        new Vector3(0.6f, 0.64f, 0.54f));
                    Part(root.transform, PrimitiveType.Cylinder, catCol,
                        new Vector3(0.4f, -0.15f, 0.2f),
                        new Vector3(0.1f, 0.42f, 0.1f)); // ekor
                    foreach (float sx in new[] { -0.24f, 0.24f })
                    {
                        Part(root.transform, PrimitiveType.Cylinder, catCol,
                            new Vector3(sx, 0.58f, 0f),
                            new Vector3(0.2f, 0.22f, 0.1f)); // telinga segitiga kasar
                        Part(root.transform, PrimitiveType.Sphere, Pink,
                            new Vector3(sx, 0.56f, -0.05f),
                            new Vector3(0.09f, 0.14f, 0.04f));
                    }
                    Part(root.transform, PrimitiveType.Sphere, catCol,
                        new Vector3(0f, 0.24f, 0f),
                        new Vector3(0.68f, 0.62f, 0.58f));
                    Part(root.transform, PrimitiveType.Sphere, cream,
                        new Vector3(0f, 0.08f, -0.24f),
                        new Vector3(0.4f, 0.28f, 0.26f));
                    Eyes(root.transform, 0.36f, -0.29f, 0.15f, 0.1f, Navy);
                    Cheeks(root.transform, 0.16f, -0.29f, 0.27f);
                    Part(root.transform, PrimitiveType.Sphere, Pink,
                        new Vector3(0f, 0.2f, -0.38f),
                        new Vector3(0.1f, 0.07f, 0.07f));
                    break;
                case CharKind.Chicken:
                    Part(root.transform, PrimitiveType.Sphere,
                        new Color32(255, 240, 170, 255),
                        new Vector3(0f, -0.18f, 0f),
                        new Vector3(0.68f, 0.78f, 0.6f)); // badan anak ayam
                    foreach (float sx in new[] { -0.4f, 0.4f })
                        Part(root.transform, PrimitiveType.Sphere,
                            new Color32(250, 220, 130, 255),
                            new Vector3(sx, -0.2f, 0.04f),
                            new Vector3(0.22f, 0.44f, 0.36f)); // sayap
                    foreach (float dx in new[] { -0.12f, 0f, 0.12f })
                        Part(root.transform, PrimitiveType.Sphere, ScarfRed,
                            new Vector3(dx, 0.42f, 0f),
                            Vector3.one * 0.16f); // jambul merah
                    Eyes(root.transform, 0.16f, -0.31f, 0.15f, 0.1f, Navy);
                    Cheeks(root.transform, -0.02f, -0.3f, 0.27f);
                    Part(root.transform, PrimitiveType.Cylinder, Orange,
                        new Vector3(0f, 0.0f, -0.36f),
                        new Vector3(0.18f, 0.1f, 0.18f)); // paruh
                    break;
                case CharKind.Apple:
                    Part(root.transform, PrimitiveType.Sphere,
                        new Color32(231, 60, 50, 255), Vector3.zero,
                        new Vector3(0.62f, 0.58f, 0.58f));
                    Part(root.transform, PrimitiveType.Cylinder, Brown,
                        new Vector3(0f, 0.36f, 0f),
                        new Vector3(0.06f, 0.22f, 0.06f)); // tangkai
                    Part(root.transform, PrimitiveType.Sphere,
                        new Color32(60, 190, 90, 255),
                        new Vector3(0.18f, 0.42f, 0f),
                        new Vector3(0.3f, 0.12f, 0.16f)); // daun
                    Eyes(root.transform, 0.04f, -0.29f, 0.13f, 0.08f, Navy);
                    Cheeks(root.transform, -0.12f, -0.28f, 0.24f);
                    break;
                case CharKind.Ball:
                    Part(root.transform, PrimitiveType.Sphere,
                        new Color32(45, 130, 230, 255), Vector3.zero,
                        Vector3.one * 0.66f);
                    Part(root.transform, PrimitiveType.Cylinder, Color.white,
                        Vector3.zero, new Vector3(0.68f, 0.14f, 0.68f));
                    Eyes(root.transform, 0.14f, -0.3f, 0.14f, 0.08f, Navy);
                    Cheeks(root.transform, -0.02f, -0.31f, 0.25f);
                    break;
                case CharKind.StarItem:
                    SpriteQuad(root.transform, Sprites.Star.texture,
                        new Color32(245, 197, 40, 255), Vector3.zero, 1.15f);
                    Eyes(root.transform, 0.06f, -0.06f, 0.13f, 0.09f, Navy);
                    Cheeks(root.transform, -0.12f, -0.06f, 0.24f);
                    break;
            }
            return root;
        }

        // Hati/bintang kecil beterbangan dari satu titik.
        void SpawnHearts(Vector3 at, int count, bool hearts = true)
        {
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Floaty");
                go.transform.position = at + new Vector3(
                    UnityEngine.Random.Range(-0.4f, 0.4f),
                    UnityEngine.Random.Range(-0.2f, 0.3f), 0f);
                SpriteQuad(go.transform,
                    hearts ? Sprites.Heart.texture : Sprites.Star.texture,
                    hearts ? Pink : new Color32(245, 197, 40, 255),
                    Vector3.zero, UnityEngine.Random.Range(0.22f, 0.38f));
                confetti.Add(new Confetti
                {
                    go = go,
                    vel = new Vector3(
                        UnityEngine.Random.Range(-0.5f, 0.5f),
                        UnityEngine.Random.Range(0.9f, 1.6f),
                        UnityEngine.Random.Range(-0.3f, 0.3f)),
                    life = UnityEngine.Random.Range(1.4f, 2.2f)
                });
            }
        }

        static readonly string[] PraiseWords =
            { "Hebat!", "Pintar!", "Yay!", "Keren!", "Bagus sekali!" };

        string RandomPraise() =>
            PraiseWords[UnityEngine.Random.Range(0, PraiseWords.Length)];
    }
}
