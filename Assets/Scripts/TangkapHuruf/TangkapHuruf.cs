// Tangkap Huruf — balon huruf A-Z melayang di ruangan, anak mengetuk
// huruf yang diminta. Mulai dari vokal + huruf mudah, bertambah
// bertahap. Benar: contoh benda berawalan huruf itu. Tanpa hukuman.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UkkazuToddlAR
{
    public partial class Hub
    {
        bool hurufActive, hurufAccepting;
        int hurufStars, hurufCorrect;
        float hurufNextRoundAt = -1f, hurufPraiseUntil;
        GameObject hurufHud;
        Text hurufInstruction, hurufPraise, hurufStarsText;
        Image hurufChip;

        // Urutan belajar: vokal dulu, lalu huruf yang sering dipakai.
        static readonly string[] HurufOrder =
        {
            "A", "I", "U", "E", "O", "B", "M", "P", "S", "T",
            "K", "L", "N", "R", "D", "G", "H", "J", "C", "F",
            "V", "W", "X", "Y", "Z", "Q"
        };
        static readonly Dictionary<string, string> HurufWords =
            new Dictionary<string, string>
            {
                { "A", "Apel" }, { "I", "Ikan" }, { "U", "Ular" },
                { "E", "Elang" }, { "O", "Obor" }, { "B", "Bola" },
                { "M", "Mangga" }, { "P", "Pisang" }, { "S", "Sapi" },
                { "T", "Topi" }, { "K", "Kucing" }, { "L", "Lampu" },
                { "N", "Nanas" }, { "R", "Roti" }, { "D", "Domba" },
                { "G", "Gajah" }, { "H", "Hujan" }, { "J", "Jeruk" },
                { "C", "Cicak" }, { "F", "Foto" }, { "V", "Vas" },
                { "W", "Wortel" }, { "X", "Xilofon" }, { "Y", "Yoyo" },
                { "Z", "Zebra" }, { "Q", "Quran" }
            };

        void BuildHurufUI()
        {
            hurufHud = MakeGameHud("HurufHud",
                () => OpenParentSettings("TANGKAP HURUF",
                    "JUMLAH PILIHAN: " + kidsChoices,
                    () =>
                    {
                        kidsChoices = kidsChoices >= 4 ? 2 : kidsChoices + 1;
                        SaveKidsSettings();
                        NextHurufRound();
                    }),
                out hurufInstruction, out hurufPraise, out hurufStarsText,
                out hurufChip);
            hurufChip.color = Pink;
        }

        void EnterHurufGame()
        {
            EnterWithSafety(() =>
            {
                hurufActive = true;
                hurufHud.SetActive(true);
                hurufStars = PlayerPrefs.GetInt("ToddlARHurufStars", 0);
                hurufCorrect = PlayerPrefs.GetInt("ToddlARHurufCorrect", 0);
                hurufStarsText.text = hurufStars.ToString();
                NextHurufRound();
            });
        }

        void HurufCleanup()
        {
            hurufActive = false;
            hurufAccepting = false;
            hurufNextRoundAt = -1f;
            ClearBalloonsAndConfetti();
            if (hurufHud != null) hurufHud.SetActive(false);
        }

        int HurufUnlocked =>
            Mathf.Min(HurufOrder.Length, 8 + hurufCorrect / 3);

        void NextHurufRound()
        {
            hurufNextRoundAt = -1f;
            foreach (var b in balloons)
                if (b.go != null) Destroy(b.go);
            balloons.Clear();
            hurufAccepting = true;
            hurufPraise.text = "";
            int unlocked = HurufUnlocked;
            int count = Mathf.Min(kidsChoices, unlocked);
            var values = new List<int>();
            while (values.Count < count)
            {
                int v = UnityEngine.Random.Range(0, unlocked);
                if (!values.Contains(v)) values.Add(v);
            }
            int targetIdx = UnityEngine.Random.Range(0, count);
            string target = HurufOrder[values[targetIdx]];
            hurufInstruction.text = "Ketuk huruf " + target + "!";
            PlayMelody(659.25f, 783.99f);

            float spread = count <= 2 ? 34f : count == 3 ? 52f : 66f;
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0f : (float)i / (count - 1);
                float ang = CamYaw + Mathf.Lerp(-spread, spread, t) +
                    UnityEngine.Random.Range(-6f, 6f);
                var pos = OrbitPos(ang,
                    UnityEngine.Random.Range(3.1f, 4.1f),
                    UnityEngine.Random.Range(1.15f, 2.0f));
                Color col = ColorValues[
                    UnityEngine.Random.Range(0, 7)];
                SpawnBalloon(pos, col, HurufOrder[values[i]],
                    i == targetIdx);
                balloons[balloons.Count - 1].go.name =
                    "Huruf_" + HurufOrder[values[i]];
            }
        }

        void HurufUpdate()
        {
            AnimateBalloons();
            UpdateConfetti();
            if (hurufPraiseUntil > 0f && Time.time > hurufPraiseUntil)
            {
                hurufPraise.text = "";
                hurufPraiseUntil = -1f;
            }
            if (hurufNextRoundAt > 0f && Time.time >= hurufNextRoundAt)
            {
                hurufNextRoundAt = -1f;
                if (hurufActive && hurufHud.activeSelf) NextHurufRound();
            }
            if (hurufAccepting && hurufHud.activeSelf && !ParentPanelOpen)
                DetectTapGeneric(pos =>
                {
                    Balloon hit = FindBalloonAt(pos);
                    if (hit == null) return;
                    if (hit.isTarget) HurufCorrect(hit);
                    else
                    {
                        hit.wiggleUntil = Time.time + 0.6f;
                        hurufPraise.text = "Coba lagi ya";
                        hurufPraise.color = Cream;
                        hurufPraiseUntil = Time.time + 1.2f;
                        Play(softClip);
                    }
                });
        }

        void HurufCorrect(Balloon b)
        {
            hurufAccepting = false;
            hurufStars++;
            hurufCorrect++;
            PlayerPrefs.SetInt("ToddlARHurufStars", hurufStars);
            PlayerPrefs.SetInt("ToddlARHurufCorrect", hurufCorrect);
            PlayerPrefs.Save();
            hurufStarsText.text = hurufStars.ToString();
            string letter = b.go.name.Replace("Huruf_", "");
            string word = HurufWords.TryGetValue(letter, out var w)
                ? w : "";
            hurufPraise.color = new Color32(245, 197, 40, 255);
            hurufPraise.text = letter + " untuk " + word + "! " +
                RandomPraise();
            hurufPraiseUntil = Time.time + 2f;
            SpawnConfetti(b.go.transform.position, 26);
            PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f);
            Vibrate();
            Destroy(b.go);
            balloons.Remove(b);
            hurufNextRoundAt = Time.time + 1.8f;
        }
    }
}
