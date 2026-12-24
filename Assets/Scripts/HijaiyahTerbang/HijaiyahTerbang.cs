// Hijaiyah Terbang — balon huruf hijaiyah melayang di ruangan, anak
// mengetuk huruf yang diminta. Nama huruf tampil Latin (Alif, Ba, Ta)
// supaya orang tua bisa membimbing. Glyph Arab memakai tekstur
// tertanam (lihat HijaiyahGlyphs.cs), bukan font perangkat, jadi
// bentuk huruf selalu benar dan tidak jadi kotak. Bertahap per
// kelompok huruf, tanpa hukuman.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UkkazuToddlAR
{
    public partial class Hub
    {
        bool hijaiyahActive, hijaiyahAccepting;
        int hijaiyahStars, hijaiyahCorrect;
        float hijaiyahNextRoundAt = -1f, hijaiyahPraiseUntil;
        GameObject hijaiyahHud;
        Text hijaiyahInstruction, hijaiyahPraise, hijaiyahStarsText;
        Image hijaiyahChip;
        readonly Dictionary<int, Texture2D> hijaiyahTextures =
            new Dictionary<int, Texture2D>();

        Texture2D HijaiyahTexture(int index)
        {
            if (hijaiyahTextures.TryGetValue(index, out var tex))
                return tex;
            tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(Convert.FromBase64String(
                HijaiyahGlyphPng[index]));
            tex.filterMode = FilterMode.Bilinear;
            hijaiyahTextures[index] = tex;
            return tex;
        }

        Sprite HijaiyahSprite(int index)
        {
            var tex = HijaiyahTexture(index);
            return Sprite.Create(tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f));
        }

        void BuildHijaiyahUI()
        {
            hijaiyahHud = MakeGameHud("HijaiyahHud",
                () => OpenParentSettings("HIJAIYAH TERBANG",
                    "JUMLAH PILIHAN: " + kidsChoices,
                    () =>
                    {
                        kidsChoices = kidsChoices >= 4 ? 2 : kidsChoices + 1;
                        SaveKidsSettings();
                        NextHijaiyahRound();
                    }),
                out hijaiyahInstruction, out hijaiyahPraise,
                out hijaiyahStarsText, out hijaiyahChip);
            hijaiyahChip.color = new Color32(90, 170, 90, 255);
        }

        void EnterHijaiyahGame()
        {
            EnterWithSafety(() =>
            {
                hijaiyahActive = true;
                hijaiyahHud.SetActive(true);
                hijaiyahStars = PlayerPrefs.GetInt(
                    "ToddlARHijaiyahStars", 0);
                hijaiyahCorrect = PlayerPrefs.GetInt(
                    "ToddlARHijaiyahCorrect", 0);
                hijaiyahStarsText.text = hijaiyahStars.ToString();
                NextHijaiyahRound();
            });
        }

        void HijaiyahCleanup()
        {
            hijaiyahActive = false;
            hijaiyahAccepting = false;
            hijaiyahNextRoundAt = -1f;
            ClearBalloonsAndConfetti();
            if (hijaiyahHud != null) hijaiyahHud.SetActive(false);
        }

        // Kelompok awal 7 huruf, bertambah tiap 4 jawaban benar.
        int HijaiyahUnlocked => Mathf.Min(HijaiyahNames.Length,
            7 + hijaiyahCorrect / 4 * 3);

        string HijaiyahDisplayName(int index)
        {
            // ح dibaca "Ha", ه dibaca "ha" kecil (kebiasaan iqra).
            if (HijaiyahNames[index] == "ha") return "ha kecil";
            return HijaiyahNames[index];
        }

        void NextHijaiyahRound()
        {
            hijaiyahNextRoundAt = -1f;
            foreach (var b in balloons)
                if (b.go != null) Destroy(b.go);
            balloons.Clear();
            hijaiyahAccepting = true;
            hijaiyahPraise.text = "";
            int unlocked = HijaiyahUnlocked;
            int count = Mathf.Min(kidsChoices, unlocked);
            var values = new List<int>();
            while (values.Count < count)
            {
                int v = UnityEngine.Random.Range(0, unlocked);
                if (!values.Contains(v)) values.Add(v);
            }
            int targetIdx = UnityEngine.Random.Range(0, count);
            int target = values[targetIdx];
            hijaiyahInstruction.text = "Ketuk huruf " +
                HijaiyahDisplayName(target) + "!";
            // Chip instruksi menampilkan glyph huruf yang dicari.
            hijaiyahChip.sprite = HijaiyahSprite(target);
            hijaiyahChip.color = Navy;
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
                SpawnBalloon(pos, col, "", i == targetIdx);
                var balloon = balloons[balloons.Count - 1];
                balloon.go.name = "Hijaiyah_" + values[i];
                // Glyph putih besar di muka balon.
                SpriteQuad(balloon.go.transform,
                    HijaiyahTexture(values[i]), Color.white,
                    new Vector3(0f, 0.05f, -0.40f), 0.72f);
            }
        }

        void HijaiyahUpdate()
        {
            AnimateBalloons();
            UpdateConfetti();
            if (hijaiyahPraiseUntil > 0f &&
                Time.time > hijaiyahPraiseUntil)
            {
                hijaiyahPraise.text = "";
                hijaiyahPraiseUntil = -1f;
            }
            if (hijaiyahNextRoundAt > 0f &&
                Time.time >= hijaiyahNextRoundAt)
            {
                hijaiyahNextRoundAt = -1f;
                if (hijaiyahActive && hijaiyahHud.activeSelf)
                    NextHijaiyahRound();
            }
            if (hijaiyahAccepting && hijaiyahHud.activeSelf &&
                !ParentPanelOpen)
                DetectTapGeneric(pos =>
                {
                    Balloon hit = FindBalloonAt(pos);
                    if (hit == null) return;
                    if (hit.isTarget) HijaiyahCorrect(hit);
                    else
                    {
                        hit.wiggleUntil = Time.time + 0.6f;
                        hijaiyahPraise.text = "Coba lagi ya";
                        hijaiyahPraise.color = Cream;
                        hijaiyahPraiseUntil = Time.time + 1.2f;
                        Play(softClip);
                    }
                });
        }

        void HijaiyahCorrect(Balloon b)
        {
            hijaiyahAccepting = false;
            hijaiyahStars++;
            hijaiyahCorrect++;
            PlayerPrefs.SetInt("ToddlARHijaiyahStars", hijaiyahStars);
            PlayerPrefs.SetInt("ToddlARHijaiyahCorrect", hijaiyahCorrect);
            PlayerPrefs.Save();
            hijaiyahStarsText.text = hijaiyahStars.ToString();
            int idx = int.Parse(b.go.name.Replace("Hijaiyah_", ""));
            hijaiyahPraise.color = new Color32(245, 197, 40, 255);
            hijaiyahPraise.text = HijaiyahDisplayName(idx) + "! " +
                RandomPraise();
            hijaiyahPraiseUntil = Time.time + 2f;
            SpawnConfetti(b.go.transform.position, 26);
            SpawnHearts(b.go.transform.position, 6, false);
            PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f);
            Vibrate();
            Destroy(b.go);
            balloons.Remove(b);
            hijaiyahNextRoundAt = Time.time + 1.8f;
        }
    }
}
