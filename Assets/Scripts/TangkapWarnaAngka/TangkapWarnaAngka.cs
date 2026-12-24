// Tangkap Warna & Angka — game pertama Ukkazu ToddlAR.
// Anak TK/toddler memutar badan mencari balon besar di ruangan,
// lalu mengetuk balon warna/angka yang diminta. Tanpa kalah, tanpa
// timer, tanpa hukuman: salah hanya "Coba lagi ya".
// Suara: melodi/nada sintesis + teks sangat besar (TTS offline tidak
// bawaan Unity Android; tidak menjanjikan suara narator).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UkkazuToddlAR
{
    // Tombol tahan: aksi jalan setelah ditahan penuh (orang tua).
    public class HoldButton : MonoBehaviour, IPointerDownHandler,
        IPointerUpHandler, IPointerExitHandler
    {
        public float holdSeconds = 2f;
        public Action onHoldComplete;
        public Image progress;
        float held;
        bool pressing, fired;

        public void OnPointerDown(PointerEventData e)
        { pressing = true; held = 0f; fired = false; }
        public void OnPointerUp(PointerEventData e)
        { pressing = false; held = 0f; SetProgress(0f); }
        public void OnPointerExit(PointerEventData e)
        { pressing = false; held = 0f; SetProgress(0f); }

        void SetProgress(float f)
        {
            if (progress != null)
                progress.rectTransform.localScale = new Vector3(f, 1f, 1f);
        }

        void Update()
        {
            if (!pressing || fired) return;
            held += Time.deltaTime;
            SetProgress(Mathf.Clamp01(held / holdSeconds));
            if (held >= holdSeconds)
            {
                fired = true; pressing = false; SetProgress(0f);
                if (onHoldComplete != null) onHoldComplete();
            }
        }
    }

    public partial class Hub
    {
        enum KidsMode { Warna, Angka, Campur }

        class Balloon
        {
            public GameObject go;
            public Vector3 basePos;
            public float phase;
            public bool isTarget;
            public float wiggleUntil;
            public TextMesh label;
        }

        class Confetti
        {
            public GameObject go;
            public Vector3 vel;
            public float life;
        }

        bool kidsActive;
        KidsMode kidsMode = KidsMode.Campur;
        int kidsChoices = 3;
        int kidsStars, kidsCorrectStreak;
        bool kidsAccepting;
        float kidsNextRoundAt = -1f, kidsPraiseUntil;
        readonly List<Balloon> balloons = new List<Balloon>();
        readonly List<Confetti> confetti = new List<Confetti>();
        GameObject kidsHud, kidsModePanel, kidsSafetyPanel,
            kidsSettingsPanel, kidsCelebratePanel;
        Text kidsInstruction, kidsStarsText, kidsPraiseText,
            kidsSettingsText, kidsCelebrateText;
        Image kidsChip;
        Vector2 tapStartPos;
        float tapStartTime;
        bool tapTracking;

        static readonly string[] ColorNames =
        {
            "MERAH", "BIRU", "KUNING", "HIJAU", "UNGU",
            "ORANYE", "PINK", "PUTIH", "HITAM"
        };
        static readonly Color[] ColorValues =
        {
            new Color32(231, 60, 50, 255), new Color32(45, 130, 230, 255),
            new Color32(245, 197, 40, 255), new Color32(60, 190, 90, 255),
            new Color32(150, 80, 200, 255), new Color32(245, 140, 40, 255),
            new Color32(245, 140, 190, 255), new Color32(250, 250, 250, 255),
            new Color32(40, 40, 45, 255)
        };
        static readonly string[] Praises =
            { "Hebat!", "Pintar!", "Yay!", "Keren!", "Bagus sekali!" };
        static readonly string[] Stickers =
        {
            "UKKAS SI TUPAI", "MOMO SI BURUNG HANTU", "BONI SI KELINCI",
            "BINTANG EMAS", "PELANGI CERIA"
        };

        // ================= UI GAME ANAK =================
        void BuildKidsUI()
        {
            kidsMode = (KidsMode)PlayerPrefs.GetInt("ToddlARKidsMode", 2);
            kidsChoices = Mathf.Clamp(
                PlayerPrefs.GetInt("ToddlARKidsChoices", 3), 2, 4);

            // HUD saat main: instruksi raksasa + chip warna + bintang.
            kidsHud = MakePanel("KidsHud", new Color(0f, 0f, 0f, 0f));
            kidsHud.GetComponent<Image>().raycastTarget = false;
            var banner = MakeBox(kidsHud.transform, "Banner",
                new Color32(255, 248, 230, 235), new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -24f),
                new Vector2(1250f, 170f));
            banner.raycastTarget = false;
            kidsChip = MakeBox(banner.transform, "Chip", Color.red,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(36f, 0f), new Vector2(120f, 120f), Sprites.Circle);
            kidsInstruction = MakeText(banner.transform, "", 84, Navy,
                Vector2.zero, Vector2.one, new Vector2(180f, 0f),
                new Vector2(-30f, 0f), TextAnchor.MiddleCenter, true);
            kidsInstruction.GetComponent<Outline>().enabled = false;
            MakeBox(kidsHud.transform, "StarIcon",
                new Color32(245, 197, 40, 255), new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-330f, -95f),
                new Vector2(110f, 110f), Sprites.Star);
            kidsStarsText = MakeText(kidsHud.transform, "0", 84, Color.white,
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-260f, -170f), new Vector2(-40f, -20f),
                TextAnchor.MiddleLeft, true);
            kidsPraiseText = MakeText(kidsHud.transform, "", 130,
                new Color32(245, 197, 40, 255), new Vector2(0f, 0.55f),
                new Vector2(1f, 0.8f), Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, true);
            MakeMascot(kidsHud.transform, new Vector2(0f, 0f),
                new Vector2(150f, 150f), 240f);
            MakeHoldButton(kidsHud.transform, "RUMAH\n(tahan)",
                new Vector2(0f, 1f), new Vector2(44f, -44f),
                new Vector2(190f, 130f), ExitKidsToHub);
            MakeHoldButton(kidsHud.transform, "ORANG TUA\n(tahan)",
                new Vector2(1f, 0f), new Vector2(-44f, 44f),
                new Vector2(230f, 130f), OpenKidsSettings);

            // Pilih mode: kartu besar bergambar.
            kidsModePanel = MakePanel("KidsMode",
                new Color32(20, 90, 110, 170));
            MakeText(kidsModePanel.transform, "TANGKAP WARNA & ANGKA", 80,
                Color.white, new Vector2(0f, 0.82f), new Vector2(1f, 0.98f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            MakeText(kidsModePanel.transform, "Mau main yang mana?", 44, Cream,
                new Vector2(0f, 0.74f), new Vector2(1f, 0.83f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            KidsModeCard(0, "WARNA", "Ketuk balon merah,\nbiru, kuning...",
                Orange, KidsMode.Warna);
            KidsModeCard(1, "ANGKA", "Mana angka 3?\nAngka 1 sampai 10",
                Teal, KidsMode.Angka);
            KidsModeCard(2, "CAMPUR", "Warna dan angka\ngantian", Pink,
                KidsMode.Campur);
            MakeHoldButton(kidsModePanel.transform, "RUMAH\n(tahan)",
                new Vector2(0f, 1f), new Vector2(44f, -44f),
                new Vector2(190f, 130f), ExitKidsToHub);

            // Kartu keamanan orang tua, sekali tampil.
            kidsSafetyPanel = MakePanel("KidsSafety",
                new Color32(10, 35, 55, 215));
            var card = MakeBox(kidsSafetyPanel.transform, "Card", Cream,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1300f, 820f));
            card.raycastTarget = true;
            MakeText(card.transform, "UNTUK ORANG TUA", 64, Navy,
                new Vector2(0f, 0.82f), Vector2.one, Vector2.zero,
                Vector2.zero, TextAnchor.MiddleCenter, true)
                .GetComponent<Outline>().enabled = false;
            MakeText(card.transform,
                "Main di ruangan yang lapang, jauh dari tangga\n" +
                "dan barang pecah belah.\n\n" +
                "Dampingi anak selama bermain. Anak cukup\n" +
                "memutar badan pelan-pelan, tidak perlu berlari.\n\n" +
                "Berhenti bila anak pusing atau lelah.\n" +
                "Tombol RUMAH dan ORANG TUA ditahan 2 detik\n" +
                "supaya tidak kepencet anak.",
                40, Navy, new Vector2(0.06f, 0.24f), new Vector2(0.94f, 0.82f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true)
                .GetComponent<Outline>().enabled = false;
            MakeButton(card.transform, "SIAP, MULAI!", Teal,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-330f, 44f), new Vector2(330f, 184f),
                () =>
                {
                    PlayerPrefs.SetInt("ToddlARKidsSafetySeen", 1);
                    PlayerPrefs.Save();
                    kidsSafetyPanel.SetActive(false);
                    kidsModePanel.SetActive(true);
                    Play(popClip);
                }, 48);

            // Pengaturan orang tua.
            kidsSettingsPanel = MakePanel("KidsSettings",
                new Color32(10, 35, 55, 200));
            var scard = MakeBox(kidsSettingsPanel.transform, "Card", Cream,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1100f, 840f));
            scard.raycastTarget = true;
            MakeText(scard.transform, "PENGATURAN ORANG TUA", 56, Navy,
                new Vector2(0f, 0.85f), Vector2.one, Vector2.zero,
                Vector2.zero, TextAnchor.MiddleCenter, true)
                .GetComponent<Outline>().enabled = false;
            kidsSettingsText = MakeText(scard.transform, "", 40, Navy,
                new Vector2(0.06f, 0.62f), new Vector2(0.94f, 0.85f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            kidsSettingsText.GetComponent<Outline>().enabled = false;
            MakeButton(scard.transform, "GANTI MODE", Orange,
                new Vector2(0f, 0f), new Vector2(0.5f, 0f),
                new Vector2(60f, 330f), new Vector2(-20f, 450f),
                () =>
                {
                    kidsMode = (KidsMode)(((int)kidsMode + 1) % 3);
                    SaveKidsSettings(); RefreshKidsSettingsText();
                }, 40);
            MakeButton(scard.transform, "JUMLAH PILIHAN", Orange,
                new Vector2(0.5f, 0f), new Vector2(1f, 0f),
                new Vector2(20f, 330f), new Vector2(-60f, 450f),
                () =>
                {
                    kidsChoices = kidsChoices >= 4 ? 2 : kidsChoices + 1;
                    SaveKidsSettings(); RefreshKidsSettingsText();
                }, 40);
            MakeButton(scard.transform, "SUARA NYALA/MATI", Teal,
                new Vector2(0f, 0f), new Vector2(0.5f, 0f),
                new Vector2(60f, 190f), new Vector2(-20f, 310f),
                () =>
                {
                    soundOn = !soundOn; SaveSharedSettings();
                    RefreshKidsSettingsText(); Play(popClip);
                }, 40);
            MakeButton(scard.transform, "KELUAR KE HUB", Pink,
                new Vector2(0.5f, 0f), new Vector2(1f, 0f),
                new Vector2(20f, 190f), new Vector2(-60f, 310f),
                ExitKidsToHub, 40);
            MakeButton(scard.transform, "TUTUP", Navy,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-260f, 44f), new Vector2(260f, 164f),
                () => kidsSettingsPanel.SetActive(false), 44);

            // Perayaan tiap 5 benar: stiker hewan.
            kidsCelebratePanel = MakePanel("KidsCelebrate",
                new Color(0f, 0f, 0f, 0f));
            kidsCelebratePanel.GetComponent<Image>().raycastTarget = false;
            MakeBox(kidsCelebratePanel.transform, "Star",
                new Color32(245, 197, 40, 255), new Vector2(0.5f, 0.62f),
                new Vector2(0.5f, 0.62f), Vector2.zero,
                new Vector2(420f, 420f), Sprites.Star);
            kidsCelebrateText = MakeText(kidsCelebratePanel.transform, "", 72,
                Color.white, new Vector2(0f, 0.18f), new Vector2(1f, 0.42f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);

            kidsHud.SetActive(false);
            kidsModePanel.SetActive(false);
            kidsSafetyPanel.SetActive(false);
            kidsSettingsPanel.SetActive(false);
            kidsCelebratePanel.SetActive(false);
        }

        void MakeHoldButton(Transform parent, string label, Vector2 anchor,
            Vector2 offset, Vector2 size, Action onComplete)
        {
            var go = new GameObject("Hold_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color32(10, 35, 55, 200);
            AddOutline(img, 3f);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor; rt.anchorMax = anchor;
            rt.pivot = new Vector2(anchor.x, anchor.y);
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;
            var prog = MakeBox(go.transform, "Progress", Teal,
                new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero,
                new Vector2(size.x, 18f));
            prog.rectTransform.localScale = new Vector3(0f, 1f, 1f);
            MakeText(go.transform, label, 32, Color.white,
                Vector2.zero, Vector2.one, new Vector2(8f, 14f),
                new Vector2(-8f, 0f), TextAnchor.MiddleCenter, true);
            var hold = go.AddComponent<HoldButton>();
            hold.holdSeconds = 2f;
            hold.progress = prog;
            hold.onHoldComplete = onComplete;
        }

        void KidsModeCard(int index, string title, string sub, Color bg,
            KidsMode mode)
        {
            float w = 520f, gap = 48f;
            float total = w * 3 + gap * 2;
            float x = -total / 2f + index * (w + gap);
            var btn = MakeButton(kidsModePanel.transform, "", bg,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(x, -300f), new Vector2(x + w, 220f),
                () => StartKidsGame(mode), 40);
            if (mode == KidsMode.Warna)
            {
                for (int i = 0; i < 3; i++)
                    MakeBox(btn.transform, "B" + i, ColorValues[i * 3],
                        new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2((i - 1) * 150f, -130f),
                        new Vector2(130f, 155f), Sprites.Circle);
            }
            else if (mode == KidsMode.Angka)
            {
                MakeText(btn.transform, "1  2  3", 110, Color.white,
                    new Vector2(0f, 0.62f), new Vector2(1f, 0.98f),
                    Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            }
            else
            {
                MakeBox(btn.transform, "B", ColorValues[0],
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(-110f, -130f), new Vector2(130f, 155f),
                    Sprites.Circle);
                MakeText(btn.transform, "5", 110, Color.white,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(20f, -220f), new Vector2(220f, -40f),
                    TextAnchor.MiddleCenter, true);
            }
            MakeText(btn.transform, title, 72, Color.white,
                new Vector2(0f, 0.30f), new Vector2(1f, 0.62f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
            MakeText(btn.transform, sub, 36, Color.white,
                new Vector2(0f, 0.04f), new Vector2(1f, 0.30f),
                new Vector2(20f, 0f), new Vector2(-20f, 0f),
                TextAnchor.MiddleCenter, true);
        }

        void SaveKidsSettings()
        {
            PlayerPrefs.SetInt("ToddlARKidsMode", (int)kidsMode);
            PlayerPrefs.SetInt("ToddlARKidsChoices", kidsChoices);
            PlayerPrefs.Save();
        }

        void RefreshKidsSettingsText()
        {
            if (kidsSettingsText == null) return;
            string modeName = kidsMode == KidsMode.Warna ? "WARNA"
                : kidsMode == KidsMode.Angka ? "ANGKA" : "CAMPUR";
            kidsSettingsText.text =
                "Mode: " + modeName + "\n" +
                "Jumlah pilihan balon: " + kidsChoices + "\n" +
                "Suara: " + (soundOn ? "NYALA" : "MATI") +
                "   Bintang terkumpul: " + kidsStars;
        }

        void OpenKidsSettings()
        {
            RefreshKidsSettingsText();
            kidsSettingsPanel.SetActive(true);
            Play(popClip);
        }

        // ================= ALUR MAIN =================
        void EnterKidsGame()
        {
            kidsActive = true;
            if (hubPanel != null) hubPanel.SetActive(false);
            PlayMelody(523.25f, 659.25f, 783.99f);
            if (PlayerPrefs.GetInt("ToddlARKidsSafetySeen", 0) == 0)
                kidsSafetyPanel.SetActive(true);
            else
                kidsModePanel.SetActive(true);
        }

        void StartKidsGame(KidsMode mode)
        {
            kidsMode = mode;
            SaveKidsSettings();
            kidsModePanel.SetActive(false);
            kidsHud.SetActive(true);
            kidsStars = PlayerPrefs.GetInt("ToddlARKidsStars", 0);
            kidsCorrectStreak = 0;
            RefreshStars();
            PlayMelody(523.25f, 587.33f, 659.25f, 783.99f);
            NextKidsRound();
        }

        void ExitKidsToHub()
        {
            KidsCleanup();
            ShowHub();
            Play(popClip);
        }

        void KidsCleanup()
        {
            kidsActive = false;
            kidsAccepting = false;
            kidsNextRoundAt = -1f;
            foreach (var b in balloons)
                if (b.go != null) Destroy(b.go);
            balloons.Clear();
            foreach (var c in confetti)
                if (c.go != null) Destroy(c.go);
            confetti.Clear();
            if (kidsHud != null) kidsHud.SetActive(false);
            if (kidsModePanel != null) kidsModePanel.SetActive(false);
            if (kidsSafetyPanel != null) kidsSafetyPanel.SetActive(false);
            if (kidsSettingsPanel != null) kidsSettingsPanel.SetActive(false);
            if (kidsCelebratePanel != null) kidsCelebratePanel.SetActive(false);
        }

        void RefreshStars()
        {
            if (kidsStarsText != null) kidsStarsText.text = kidsStars.ToString();
        }

        void NextKidsRound()
        {
            foreach (var b in balloons)
                if (b.go != null) Destroy(b.go);
            balloons.Clear();
            kidsAccepting = true;
            kidsPraiseText.text = "";

            bool angkaRound = kidsMode == KidsMode.Angka ||
                (kidsMode == KidsMode.Campur &&
                 UnityEngine.Random.value < 0.5f);
            int count = kidsChoices;
            // Nilai unik untuk tiap balon; satu jadi target.
            var values = new List<int>();
            int maxVal = angkaRound ? 10 : ColorNames.Length;
            while (values.Count < count)
            {
                int v = UnityEngine.Random.Range(0, maxVal);
                if (!values.Contains(v)) values.Add(v);
            }
            int targetIdx = UnityEngine.Random.Range(0, count);
            int targetVal = values[targetIdx];

            if (angkaRound)
            {
                kidsInstruction.text = "Mana angka " + (targetVal + 1) + "?";
                kidsChip.color = Teal;
            }
            else
            {
                kidsInstruction.text = "Ketuk balon " +
                    ColorNames[targetVal] + "!";
                kidsChip.color = ColorValues[targetVal];
            }
            PlayMelody(659.25f, 783.99f);

            // Spawn depan-samping arah pandang saat ini, tidak di
            // belakang persis: anak memutar badan sedikit mencarinya.
            float camYaw = PlayerCamera.transform.eulerAngles.y;
            float spread = count <= 2 ? 34f : count == 3 ? 52f : 66f;
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0f : (float)i / (count - 1);
                float ang = camYaw + Mathf.Lerp(-spread, spread, t) +
                    UnityEngine.Random.Range(-6f, 6f);
                float dist = UnityEngine.Random.Range(3.1f, 4.1f);
                float rad = ang * Mathf.Deg2Rad;
                var pos = new Vector3(Mathf.Sin(rad) * dist,
                    UnityEngine.Random.Range(1.15f, 2.0f),
                    Mathf.Cos(rad) * dist);
                Color col = angkaRound
                    ? ColorValues[UnityEngine.Random.Range(0, 7)]
                    : ColorValues[values[i]];
                string label = angkaRound ? (values[i] + 1).ToString() : "";
                SpawnBalloon(pos, col, label, i == targetIdx);
            }
        }

        void SpawnBalloon(Vector3 pos, Color color, string label, bool target)
        {
            var root = new GameObject("Balloon");
            root.transform.position = pos;
            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(0.62f, 0.76f, 0.62f);
            body.GetComponent<Renderer>().material = ColoredMaterial(color);
            var col = body.GetComponent<SphereCollider>();
            col.radius = 0.85f; // area ketuk ramah jari anak
            // Simpul + tali.
            var knot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            knot.transform.SetParent(root.transform, false);
            knot.transform.localPosition = new Vector3(0f, -0.42f, 0f);
            knot.transform.localScale = new Vector3(0.12f, 0.07f, 0.12f);
            knot.GetComponent<Renderer>().material = ColoredMaterial(color);
            Destroy(knot.GetComponent<Collider>());
            var str = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            str.transform.SetParent(root.transform, false);
            str.transform.localPosition = new Vector3(0f, -0.85f, 0f);
            str.transform.localScale = new Vector3(0.015f, 0.42f, 0.015f);
            str.GetComponent<Renderer>().material =
                ColoredMaterial(new Color32(90, 90, 90, 255));
            Destroy(str.GetComponent<Collider>());
            // Wajah senyum: dua mata + pipi pink.
            Color eyeCol = color == ColorValues[8] ? Color.white : Navy;
            foreach (float sx in new[] { -0.14f, 0.14f })
            {
                var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.transform.SetParent(root.transform, false);
                eye.transform.localPosition = new Vector3(sx, 0.08f, -0.30f);
                eye.transform.localScale = Vector3.one * 0.07f;
                eye.GetComponent<Renderer>().material =
                    ColoredMaterial(eyeCol);
                Destroy(eye.GetComponent<Collider>());
                var cheek = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                cheek.transform.SetParent(root.transform, false);
                cheek.transform.localPosition =
                    new Vector3(sx * 1.7f, -0.06f, -0.28f);
                cheek.transform.localScale = new Vector3(0.1f, 0.06f, 0.04f);
                cheek.GetComponent<Renderer>().material =
                    ColoredMaterial(Pink);
                Destroy(cheek.GetComponent<Collider>());
            }
            TextMesh tm = null;
            if (!string.IsNullOrEmpty(label))
            {
                var labelGo = new GameObject("Number");
                labelGo.transform.SetParent(root.transform, false);
                labelGo.transform.localPosition = new Vector3(0f, 0.02f, -0.36f);
                tm = labelGo.AddComponent<TextMesh>();
                tm.text = label;
                tm.font = UiFont();
                tm.fontSize = 120;
                tm.characterSize = 0.16f;
                tm.anchor = TextAnchor.MiddleCenter;
                tm.alignment = TextAlignment.Center;
                tm.color = Color.white;
                tm.fontStyle = FontStyle.Bold;
                var rend = labelGo.GetComponent<MeshRenderer>();
                if (tm.font != null) rend.material = tm.font.material;
            }
            balloons.Add(new Balloon
            {
                go = root,
                basePos = pos,
                phase = UnityEngine.Random.value * 6.28f,
                isTarget = target,
                label = tm
            });
        }

        void KidsUpdate()
        {
            // Balon melayang + bergoyang, wajah/angka menghadap kamera.
            foreach (var b in balloons)
            {
                if (b.go == null) continue;
                float bob = Mathf.Sin(Time.time * 1.6f + b.phase) * 0.09f;
                float sway = Mathf.Sin(Time.time * 1.1f + b.phase) * 0.06f;
                float wig = Time.time < b.wiggleUntil
                    ? Mathf.Sin(Time.time * 30f) * 0.05f : 0f;
                b.go.transform.position = b.basePos +
                    new Vector3(sway + wig, bob, 0f);
                Vector3 toCam = PlayerCamera.transform.position -
                    b.go.transform.position;
                toCam.y = 0f;
                if (toCam.sqrMagnitude > 0.01f)
                    b.go.transform.rotation =
                        Quaternion.LookRotation(-toCam, Vector3.up);
            }
            // Confetti bintang.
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
            if (kidsPraiseUntil > 0f && Time.time > kidsPraiseUntil)
            {
                kidsPraiseText.text = "";
                kidsPraiseUntil = -1f;
            }
            if (kidsNextRoundAt > 0f && Time.time >= kidsNextRoundAt)
            {
                kidsNextRoundAt = -1f;
                kidsCelebratePanel.SetActive(false);
                if (kidsActive && kidsHud.activeSelf) NextKidsRound();
            }
            if (kidsAccepting && kidsHud.activeSelf &&
                !kidsSettingsPanel.activeSelf)
                DetectKidsTap();
        }

        void DetectKidsTap()
        {
            Vector2 pos = Vector2.zero;
            bool pressed = false, released = false;
#if ENABLE_INPUT_SYSTEM
            if (Touchscreen.current != null)
            {
                var touch = Touchscreen.current.primaryTouch;
                pos = touch.position.ReadValue();
                pressed = touch.press.wasPressedThisFrame;
                released = touch.press.wasReleasedThisFrame;
            }
            else if (Mouse.current != null)
            {
                pos = Mouse.current.position.ReadValue();
                pressed = Mouse.current.leftButton.wasPressedThisFrame;
                released = Mouse.current.leftButton.wasReleasedThisFrame;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position;
                pressed = t.phase == TouchPhase.Began;
                released = t.phase == TouchPhase.Ended;
            }
            else
            {
                pos = Input.mousePosition;
                pressed = Input.GetMouseButtonDown(0);
                released = Input.GetMouseButtonUp(0);
            }
#endif
            if (pressed)
            {
                tapTracking = true;
                tapStartPos = pos;
                tapStartTime = Time.time;
            }
            if (released && tapTracking)
            {
                tapTracking = false;
                // Ketukan singkat + tidak banyak bergerak = ketuk balon.
                // Seretan panjang = memutar pandangan.
                if (Time.time - tapStartTime > 0.45f) return;
                if (Vector2.Distance(pos, tapStartPos) > 60f) return;
                // Abaikan ketukan di tombol orang tua/rumah (sudut).
                if (pos.x < Screen.width * 0.14f &&
                    pos.y > Screen.height * 0.82f) return;
                if (pos.x > Screen.width * 0.84f &&
                    pos.y < Screen.height * 0.18f) return;
                HandleKidsTap(pos);
            }
        }

        void HandleKidsTap(Vector2 screenPos)
        {
            Balloon hit = null;
            Ray ray = PlayerCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit rh, 30f))
            {
                foreach (var b in balloons)
                    if (b.go != null &&
                        rh.transform.IsChildOf(b.go.transform))
                    { hit = b; break; }
            }
            if (hit == null)
            {
                // Cadangan ramah anak: balon terdekat di layar
                // dalam radius ketuk besar.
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
            }
            if (hit == null) return;
            if (hit.isTarget) KidsCorrect(hit);
            else KidsWrong(hit);
        }

        void KidsCorrect(Balloon b)
        {
            kidsAccepting = false;
            kidsStars++;
            kidsCorrectStreak++;
            PlayerPrefs.SetInt("ToddlARKidsStars", kidsStars);
            PlayerPrefs.Save();
            RefreshStars();
            kidsPraiseText.color = new Color32(245, 197, 40, 255);
            kidsPraiseText.text =
                Praises[UnityEngine.Random.Range(0, Praises.Length)];
            kidsPraiseUntil = Time.time + 1.6f;
            SpawnConfetti(b.go.transform.position, 26);
            PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f);
            Vibrate();
            Destroy(b.go);
            balloons.Remove(b);
            if (kidsCorrectStreak % 5 == 0)
            {
                // Perayaan besar + stiker hewan tiap 5 benar.
                int idx = (kidsCorrectStreak / 5 - 1) % Stickers.Length;
                kidsCelebrateText.text = "STIKER BARU!\n" + Stickers[idx];
                kidsCelebratePanel.SetActive(true);
                SpawnConfetti(PlayerCamera.transform.position +
                    PlayerCamera.transform.forward * 3f, 60);
                PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f);
                kidsNextRoundAt = Time.time + 2.8f;
            }
            else kidsNextRoundAt = Time.time + 1.4f;
        }

        void KidsWrong(Balloon b)
        {
            // Tanpa hukuman: balon bergoyang, nada lembut, coba lagi.
            b.wiggleUntil = Time.time + 0.6f;
            kidsPraiseText.text = "Coba lagi ya";
            kidsPraiseText.color = Cream;
            kidsPraiseUntil = Time.time + 1.2f;
            Play(softClip);
        }

        void SpawnConfetti(Vector3 at, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                go.transform.position = at;
                go.transform.localScale = Vector3.one *
                    UnityEngine.Random.Range(0.07f, 0.14f);
                go.GetComponent<Renderer>().material = ColoredMaterial(
                    ColorValues[UnityEngine.Random.Range(0, 7)]);
                Destroy(go.GetComponent<Collider>());
                confetti.Add(new Confetti
                {
                    go = go,
                    vel = new Vector3(
                        UnityEngine.Random.Range(-1.4f, 1.4f),
                        UnityEngine.Random.Range(1.2f, 2.6f),
                        UnityEngine.Random.Range(-1.4f, 1.4f)),
                    life = UnityEngine.Random.Range(1.2f, 2f)
                });
            }
        }
    }
}
