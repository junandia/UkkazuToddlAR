// Hewan Jinak Ukkas — anak hewan lucu datang mendekat. Ketuk apel
// untuk memberi makan, ketuk/usap hewan untuk mengelus. Hewan
// melompat, menari, hati beterbangan. Tanpa skor, tanpa hukuman.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UkkazuToddlAR
{
    public partial class Hub
    {
        bool hewanActive, hewanBusy;
        int hewanHearts, hewanIndex, hewanFed, hewanGeneration;
        float hewanPraiseUntil, hewanDanceUntil, hewanPetCooldownUntil;
        GameObject hewanHud, hewanAnimal, hewanApple;
        Text hewanInstruction, hewanPraise, hewanStarsText, hewanNextText;
        Image hewanChip;
        Vector3 hewanBasePos, hewanAppleBasePos;

        static readonly CharKind[] HewanKinds =
            { CharKind.Cat, CharKind.Boni, CharKind.Chicken };
        static readonly string[] HewanNames =
            { "kucing", "kelinci Boni", "anak ayam" };
        // Nada suara lucu tiap hewan (sintesis, bukan rekaman).
        static readonly float[] HewanVoices = { 740f, 880f, 1180f };

        void BuildHewanUI()
        {
            hewanHud = MakeGameHud("HewanHud",
                () => OpenParentSettings("HEWAN JINAK UKKAS", null, null),
                out hewanInstruction, out hewanPraise, out hewanStarsText,
                out hewanChip);
            hewanChip.sprite = Sprites.Heart;
            hewanChip.color = Pink;
            var btn = MakeButton(hewanHud.transform, "",
                new Color32(230, 160, 60, 235),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-330f, 44f), new Vector2(330f, 184f),
                () =>
                {
                    hewanIndex = (hewanIndex + 1) % HewanKinds.Length;
                    SpawnHewan();
                    Play(popClip);
                }, 44);
            hewanNextText = btn.GetComponentInChildren<Text>();
        }

        void EnterHewanGame()
        {
            EnterWithSafety(() =>
            {
                hewanActive = true;
                hewanHud.SetActive(true);
                hewanHearts = PlayerPrefs.GetInt("ToddlARHewanHearts", 0);
                hewanStarsText.text = hewanHearts.ToString();
                hewanIndex = 0;
                SpawnHewan();
            });
        }

        void HewanCleanup()
        {
            hewanActive = false;
            hewanGeneration++;
            hewanBusy = false;
            if (hewanAnimal != null) Destroy(hewanAnimal);
            if (hewanApple != null) Destroy(hewanApple);
            hewanAnimal = hewanApple = null;
            ClearBalloonsAndConfetti();
            if (hewanHud != null) hewanHud.SetActive(false);
        }

        void SpawnHewan()
        {
            hewanGeneration++;
            if (hewanAnimal != null) Destroy(hewanAnimal);
            if (hewanApple != null) Destroy(hewanApple);
            hewanFed = 0;
            hewanBusy = false;
            hewanBasePos = OrbitPos(CamYaw, 3.1f, 1.35f);
            hewanAnimal = MakeCharacter(HewanKinds[hewanIndex],
                hewanBasePos, 1.25f);
            hewanAppleBasePos = OrbitPos(CamYaw - 38f, 3.1f, 1.5f);
            hewanApple = MakeCharacter(CharKind.Apple,
                hewanAppleBasePos, 1.1f);
            hewanInstruction.text = "Ketuk apel, beri makan " +
                HewanNames[hewanIndex] + "!";
            hewanNextText.text = "HEWAN LAIN";
            PlayMelody(587.33f, 740f);
        }

        void HewanUpdate()
        {
            UpdateConfetti();
            if (hewanAnimal != null)
            {
                float bob = Mathf.Sin(Time.time * 2.4f) * 0.06f;
                float jump = Time.time < hewanDanceUntil
                    ? Mathf.Abs(Mathf.Sin(Time.time * 7f)) * 0.4f : 0f;
                hewanAnimal.transform.position =
                    hewanBasePos + new Vector3(0f, bob + jump, 0f);
                FaceCamera(hewanAnimal.transform);
                if (Time.time < hewanDanceUntil)
                    hewanAnimal.transform.Rotate(0f,
                        Mathf.Sin(Time.time * 7f) * 24f, 0f);
            }
            if (hewanApple != null && !hewanBusy)
            {
                float bob = Mathf.Sin(Time.time * 2f + 1f) * 0.09f;
                hewanApple.transform.position =
                    hewanAppleBasePos + new Vector3(0f, bob, 0f);
                FaceCamera(hewanApple.transform);
            }
            if (hewanPraiseUntil > 0f && Time.time > hewanPraiseUntil)
            {
                hewanPraise.text = "";
                hewanPraiseUntil = -1f;
            }
            if (!hewanHud.activeSelf || ParentPanelOpen) return;
            // Usap layar di atas hewan = mengelus.
            PointerState(out Vector2 pos, out bool pressed,
                out bool released, out bool held);
            if (held && !pressed && !hewanBusy &&
                Time.time >= hewanPetCooldownUntil &&
                TapHitsObject(pos, hewanAnimal, 220f))
                PetHewan();
            DetectTapGeneric(tapPos =>
            {
                if (hewanBusy) return;
                if (TapHitsObject(tapPos, hewanApple, 240f))
                    StartCoroutine(FeedHewan());
                else if (TapHitsObject(tapPos, hewanAnimal, 260f))
                    PetHewan();
            });
        }

        IEnumerator FeedHewan()
        {
            int gen = hewanGeneration;
            hewanBusy = true;
            Vector3 from = hewanApple.transform.position;
            Vector3 to = hewanAnimal.transform.position +
                new Vector3(0f, 0.1f, 0f);
            float t = 0f;
            while (t < 1f && hewanActive && gen == hewanGeneration)
            {
                t += Time.deltaTime / 0.65f;
                if (hewanApple != null)
                    hewanApple.transform.position = Vector3.Lerp(
                        from, to, Mathf.SmoothStep(0f, 1f, t)) +
                        Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.5f;
                yield return null;
            }
            if (!hewanActive || gen != hewanGeneration) yield break;
            if (hewanApple != null) Destroy(hewanApple);
            hewanApple = null;
            hewanFed++;
            AddHewanHearts(3);
            hewanDanceUntil = Time.time + 1.6f;
            hewanPraise.text = "Nyam nyam! " + RandomPraise();
            hewanPraiseUntil = Time.time + 1.8f;
            // Suara makan lucu: dua nada pendek naik.
            float v = HewanVoices[hewanIndex];
            PlayMelody(v, v * 1.25f, v);
            Vibrate();
            SpawnHearts(hewanAnimal.transform.position, 8);
            yield return new WaitForSeconds(1.1f);
            if (!hewanActive || gen != hewanGeneration) yield break;
            if (hewanFed >= 3)
            {
                // Kenyang dan senang: perayaan, lalu hewan berikutnya.
                hewanPraise.text = HewanNames[hewanIndex] +
                    " kenyang dan senang!";
                hewanPraiseUntil = Time.time + 2.2f;
                SpawnConfetti(hewanAnimal.transform.position, 36);
                PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f);
                yield return new WaitForSeconds(2f);
                if (!hewanActive || gen != hewanGeneration) yield break;
                hewanIndex = (hewanIndex + 1) % HewanKinds.Length;
                SpawnHewan();
            }
            else
            {
                hewanApple = MakeCharacter(CharKind.Apple,
                    hewanAppleBasePos, 1.1f);
                hewanInstruction.text = "Elus " + HewanNames[hewanIndex] +
                    ", atau beri apel lagi!";
                hewanBusy = false;
            }
        }

        void PetHewan()
        {
            hewanPetCooldownUntil = Time.time + 0.9f;
            hewanDanceUntil = Time.time + 1.2f;
            AddHewanHearts(1);
            hewanPraise.text = HewanNames[hewanIndex] + " senang dielus!";
            hewanPraiseUntil = Time.time + 1.5f;
            float v = HewanVoices[hewanIndex];
            Play(Tone(v * 1.1f, 0.35f, 0.22f));
            SpawnHearts(hewanAnimal.transform.position, 6);
        }

        void AddHewanHearts(int n)
        {
            hewanHearts += n;
            PlayerPrefs.SetInt("ToddlARHewanHearts", hewanHearts);
            PlayerPrefs.Save();
            hewanStarsText.text = hewanHearts.ToString();
        }
    }
}
