// Musik Bintang — bintang nada pentatonik melayang mengelilingi anak.
// Mode bebas: ketuk bintang, nada selalu enak didengar. Mode ikuti
// nada: Ukkas menyanyikan 3 nada (bintang menyala), anak meniru;
// salah tidak dihukum, petunjuk diulang lembut.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UkkazuToddlAR
{
    public partial class Hub
    {
        class MusicStar
        {
            public GameObject go;
            public GameObject quad;
            public Vector3 basePos;
            public float phase, pulseUntil;
            public Color color;
            public int noteIndex;
        }

        bool musikActive, musikFollowMode, musikListening;
        int musikStars, musikGeneration;
        float musikPraiseUntil;
        GameObject musikHud;
        Text musikInstruction, musikPraise, musikStarsText, musikModeText;
        Image musikChip;
        readonly List<MusicStar> musicStars = new List<MusicStar>();
        readonly List<int> musikSequence = new List<int>();
        int musikProgress;

        // Pentatonik C mayor: semua kombinasi terdengar enak.
        static readonly float[] Pentatonic =
        {
            523.25f, 587.33f, 659.25f, 783.99f,
            880f, 1046.5f, 1174.66f, 1318.51f
        };
        static readonly Color[] StarColors =
        {
            new Color32(231, 76, 60, 255), new Color32(245, 140, 40, 255),
            new Color32(245, 197, 40, 255), new Color32(60, 190, 90, 255),
            new Color32(20, 163, 154, 255), new Color32(45, 130, 230, 255),
            new Color32(150, 80, 200, 255), new Color32(245, 140, 190, 255)
        };

        void BuildMusikUI()
        {
            musikHud = MakeGameHud("MusikHud",
                () => OpenParentSettings("MUSIK BINTANG", null, null),
                out musikInstruction, out musikPraise, out musikStarsText,
                out musikChip);
            musikChip.sprite = Sprites.Star;
            musikChip.color = new Color32(150, 100, 210, 255);
            // Tombol besar anak: ganti mode bebas / ikuti nada.
            var btn = MakeButton(musikHud.transform, "",
                new Color32(150, 100, 210, 235),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-330f, 44f), new Vector2(330f, 184f),
                ToggleMusikMode, 44);
            musikModeText = btn.GetComponentInChildren<Text>();
        }

        void EnterMusikGame()
        {
            EnterWithSafety(() =>
            {
                musikActive = true;
                musikHud.SetActive(true);
                musikStars = PlayerPrefs.GetInt("ToddlARMusikStars", 0);
                musikStarsText.text = musikStars.ToString();
                musikFollowMode = false;
                SpawnMusicStars();
                SetMusikFreeMode();
            });
        }

        void MusikCleanup()
        {
            musikActive = false;
            musikGeneration++;
            musikListening = false;
            StopAllCoroutines();
            foreach (var s in musicStars)
                if (s.go != null) Destroy(s.go);
            musicStars.Clear();
            ClearBalloonsAndConfetti();
            if (musikHud != null) musikHud.SetActive(false);
        }

        void SpawnMusicStars()
        {
            foreach (var s in musicStars)
                if (s.go != null) Destroy(s.go);
            musicStars.Clear();
            for (int i = 0; i < Pentatonic.Length; i++)
            {
                float t = (float)i / (Pentatonic.Length - 1);
                float ang = CamYaw + Mathf.Lerp(-72f, 72f, t);
                var pos = OrbitPos(ang, 3.4f,
                    1.15f + Mathf.Sin(t * Mathf.PI) * 0.75f);
                var root = new GameObject("MusicStar" + i);
                root.transform.position = pos;
                var tap = root.AddComponent<SphereCollider>();
                tap.radius = 0.55f;
                var quad = SpriteQuad(root.transform,
                    Sprites.Star.texture, StarColors[i], Vector3.zero,
                    0.78f);
                Eyes(root.transform, 0.05f, -0.05f, 0.11f, 0.08f, Navy);
                musicStars.Add(new MusicStar
                {
                    go = root,
                    quad = quad,
                    basePos = pos,
                    phase = i * 0.8f,
                    color = StarColors[i],
                    noteIndex = i
                });
            }
        }

        void SetMusikFreeMode()
        {
            musikGeneration++;
            musikFollowMode = false;
            musikListening = false;
            musikInstruction.text = "Ketuk bintang, buat lagu!";
            musikModeText.text = "IKUTI NADA UKKAS";
        }

        void ToggleMusikMode()
        {
            Play(popClip);
            if (musikFollowMode) SetMusikFreeMode();
            else StartMusikSequence();
        }

        void StartMusikSequence()
        {
            musikFollowMode = true;
            musikModeText.text = "MAIN BEBAS";
            musikSequence.Clear();
            for (int i = 0; i < 3; i++)
                musikSequence.Add(UnityEngine.Random.Range(
                    0, Pentatonic.Length));
            musikProgress = 0;
            StartCoroutine(PlayMusikSequence());
        }

        IEnumerator PlayMusikSequence()
        {
            int gen = ++musikGeneration;
            musikListening = true;
            musikInstruction.text = "Dengarkan nada Ukkas...";
            yield return new WaitForSeconds(0.7f);
            foreach (int idx in musikSequence)
            {
                if (!musikActive || gen != musikGeneration) yield break;
                PulseMusicStar(musicStars[idx], true);
                yield return new WaitForSeconds(0.65f);
            }
            if (gen != musikGeneration) yield break;
            musikListening = false;
            musikInstruction.text = "Sekarang giliranmu!";
        }

        void PulseMusicStar(MusicStar s, bool sound)
        {
            s.pulseUntil = Time.time + 0.55f;
            if (sound && soundOn)
                audioSource.PlayOneShot(
                    Tone(Pentatonic[s.noteIndex], 0.9f, 0.32f));
            SpawnHearts(s.go.transform.position, 3, false);
        }

        void MusikUpdate()
        {
            UpdateConfetti();
            foreach (var s in musicStars)
            {
                if (s.go == null) continue;
                float bob = Mathf.Sin(Time.time * 1.8f + s.phase) * 0.07f;
                s.go.transform.position =
                    s.basePos + new Vector3(0f, bob, 0f);
                FaceCamera(s.go.transform);
                float pulse = Time.time < s.pulseUntil
                    ? 1f + Mathf.Sin((s.pulseUntil - Time.time) /
                        0.55f * Mathf.PI) * 0.45f
                    : 1f;
                s.quad.transform.localScale = Vector3.one * 0.78f * pulse;
                var mat = s.quad.GetComponent<Renderer>().material;
                mat.color = Time.time < s.pulseUntil
                    ? Color.Lerp(s.color, Color.white, 0.55f)
                    : s.color;
            }
            if (musikPraiseUntil > 0f && Time.time > musikPraiseUntil)
            {
                musikPraise.text = "";
                musikPraiseUntil = -1f;
            }
            if (musikHud.activeSelf && !ParentPanelOpen &&
                !musikListening)
                DetectTapGeneric(pos =>
                {
                    MusicStar hit = null;
                    float best = 240f;
                    foreach (var s in musicStars)
                    {
                        if (TapHitsObject(pos, s.go, 240f))
                        {
                            Vector3 sp = PlayerCamera.WorldToScreenPoint(
                                s.go.transform.position);
                            float d = Vector2.Distance(pos,
                                new Vector2(sp.x, sp.y));
                            if (d < best) { best = d; hit = s; }
                        }
                    }
                    if (hit != null) MusikStarTapped(hit);
                });
        }

        void MusikStarTapped(MusicStar s)
        {
            PulseMusicStar(s, true);
            Vibrate();
            if (!musikFollowMode) return;
            if (s.noteIndex == musikSequence[musikProgress])
            {
                musikProgress++;
                if (musikProgress >= musikSequence.Count)
                {
                    musikStars++;
                    PlayerPrefs.SetInt("ToddlARMusikStars", musikStars);
                    PlayerPrefs.Save();
                    musikStarsText.text = musikStars.ToString();
                    musikPraise.text = "Lagunya jadi! " + RandomPraise();
                    musikPraiseUntil = Time.time + 2f;
                    SpawnConfetti(PlayerCamera.transform.position +
                        PlayerCamera.transform.forward * 3f, 40);
                    PlayMelody(523.25f, 659.25f, 783.99f, 1046.5f);
                    StartMusikSequence();
                }
                else
                {
                    musikPraise.text = "Bagus! Lanjut...";
                    musikPraiseUntil = Time.time + 1.2f;
                }
            }
            else
            {
                // Tanpa hukuman: dengarkan lagi petunjuknya.
                musikPraise.text = "Dengarkan lagi ya";
                musikPraiseUntil = Time.time + 1.4f;
                musikProgress = 0;
                StartCoroutine(PlayMusikSequence());
            }
        }
    }
}
