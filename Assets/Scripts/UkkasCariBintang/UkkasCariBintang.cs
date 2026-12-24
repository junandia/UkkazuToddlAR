// Ukkas Cari Bintang — Ukkas/Momo/Boni/benda bersembunyi di sekeliling
// ruangan, anak memutar badan mencarinya dibantu kilau bintang, panah
// arah, dan nada petunjuk yang makin cepat saat makin dekat.
// Tanpa kalah, tanpa timer.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UkkazuToddlAR
{
    public partial class Hub
    {
        bool cariActive, cariAccepting, cariFound;
        int cariStars, cariRound;
        float cariNextRoundAt = -1f, cariHintAt, cariPraiseUntil;
        GameObject cariHud, cariTarget;
        Text cariInstruction, cariPraise, cariStarsText, cariArrowText;
        Image cariChip;
        Vector3 cariBasePos;
        float cariTargetYaw;

        static readonly CharKind[] CariKinds =
        {
            CharKind.Ukkas, CharKind.Momo, CharKind.Boni,
            CharKind.Apple, CharKind.Ball, CharKind.StarItem
        };
        static readonly string[] CariNames =
        {
            "Ukkas", "Momo", "Boni", "apel merah", "bola biru",
            "bintang emas"
        };

        void BuildCariUI()
        {
            cariHud = MakeGameHud("CariHud",
                () => OpenParentSettings("UKKAS CARI BINTANG",
                    "MULAI DARI UKKAS",
                    () => { cariRound = 0; NextCariRound(); }),
                out cariInstruction, out cariPraise, out cariStarsText,
                out cariChip);
            cariChip.sprite = Sprites.Star;
            cariChip.color = new Color32(245, 197, 40, 255);
            cariArrowText = MakeText(cariHud.transform, "", 120,
                new Color32(245, 197, 40, 255),
                new Vector2(0f, 0.42f), new Vector2(1f, 0.62f),
                Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, true);
        }

        void EnterCariGame()
        {
            EnterWithSafety(() =>
            {
                cariActive = true;
                cariHud.SetActive(true);
                cariStars = PlayerPrefs.GetInt("ToddlARCariStars", 0);
                cariStarsText.text = cariStars.ToString();
                cariRound = 0;
                NextCariRound();
            });
        }

        void CariCleanup()
        {
            cariActive = false;
            cariAccepting = false;
            cariNextRoundAt = -1f;
            if (cariTarget != null) Destroy(cariTarget);
            cariTarget = null;
            ClearBalloonsAndConfetti();
            if (cariHud != null) cariHud.SetActive(false);
        }

        void NextCariRound()
        {
            cariNextRoundAt = -1f;
            if (cariTarget != null) Destroy(cariTarget);
            cariFound = false;
            cariAccepting = true;
            cariPraise.text = "";
            int idx = cariRound % CariKinds.Length;
            cariInstruction.text = "Di mana " + CariNames[idx] + "?";
            // Sembunyi di samping/belakang arah pandang: anak memutar
            // badan mencarinya, dibantu panah + nada petunjuk.
            float side = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            float offset = side * UnityEngine.Random.Range(75f, 165f);
            cariTargetYaw = CamYaw + offset;
            cariBasePos = OrbitPos(cariTargetYaw,
                UnityEngine.Random.Range(3.2f, 4.0f),
                UnityEngine.Random.Range(1.15f, 1.75f));
            cariTarget = MakeCharacter(CariKinds[idx], cariBasePos, 1.15f);
            // Kilau bintang mengelilingi yang bersembunyi.
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                SpriteQuad(cariTarget.transform, Sprites.Star.texture,
                    new Color32(245, 197, 40, 255),
                    new Vector3(Mathf.Cos(a) * 0.85f,
                        Mathf.Sin(a) * 0.85f, 0f), 0.34f);
            }
            cariHintAt = Time.time + 0.8f;
            PlayMelody(659.25f, 783.99f);
        }

        void CariUpdate()
        {
            UpdateConfetti();
            if (cariTarget != null)
            {
                float bob = Mathf.Sin(Time.time * 2.2f) * 0.08f;
                float jump = 0f;
                if (cariFound)
                    jump = Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.45f;
                cariTarget.transform.position =
                    cariBasePos + new Vector3(0f, bob + jump, 0f);
                FaceCamera(cariTarget.transform);
                if (cariFound)
                    cariTarget.transform.Rotate(0f,
                        Mathf.Sin(Time.time * 6f) * 18f, 0f);
            }
            // Panah arah + nada petunjuk makin dekat makin cepat/tinggi.
            float diff = Mathf.DeltaAngle(CamYaw, cariTargetYaw);
            if (cariAccepting && !cariFound)
            {
                if (Mathf.Abs(diff) < 28f)
                    cariArrowText.text = "Di depanmu! Ketuk dia!";
                else
                    cariArrowText.text = diff > 0f
                        ? "Putar ke kanan  >>>"
                        : "<<<  Putar ke kiri";
                if (Time.time >= cariHintAt && soundOn)
                {
                    float closeness = 1f - Mathf.Clamp01(
                        Mathf.Abs(diff) / 180f);
                    cariHintAt = Time.time +
                        Mathf.Lerp(1.5f, 0.4f, closeness);
                    Play(Tone(Mathf.Lerp(440f, 880f, closeness),
                        0.22f, 0.16f));
                }
            }
            else cariArrowText.text = "";

            if (cariPraiseUntil > 0f && Time.time > cariPraiseUntil)
            {
                cariPraise.text = "";
                cariPraiseUntil = -1f;
            }
            if (cariNextRoundAt > 0f && Time.time >= cariNextRoundAt)
            {
                cariNextRoundAt = -1f;
                if (cariActive && cariHud.activeSelf) NextCariRound();
            }
            if (cariAccepting && cariHud.activeSelf && !ParentPanelOpen)
                DetectTapGeneric(pos =>
                {
                    if (TapHitsObject(pos, cariTarget, 260f))
                        CariFound();
                });
        }

        void CariFound()
        {
            cariAccepting = false;
            cariFound = true;
            cariStars++;
            cariRound++;
            PlayerPrefs.SetInt("ToddlARCariStars", cariStars);
            PlayerPrefs.Save();
            cariStarsText.text = cariStars.ToString();
            cariPraise.text = "Ketemu! " + RandomPraise();
            cariPraiseUntil = Time.time + 2f;
            SpawnConfetti(cariTarget.transform.position, 34);
            SpawnHearts(cariTarget.transform.position, 8, false);
            PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f);
            Vibrate();
            cariNextRoundAt = Time.time + 2.6f;
        }
    }
}
