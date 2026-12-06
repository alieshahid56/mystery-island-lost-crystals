using UnityEngine;
using UnityEngine.UI;

namespace MysteryIsland
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager I;
        public int DialogueEndFrame = -10;

        [SerializeField] Text crystalText, keysText, objText, toastText, promptText, bannerText, dlgName, dlgBody, sensText, musicText, completeTitle, completeStats, completeBtnText;
        [SerializeField] Image[] hearts;
        [SerializeField] Image crystalIcon, damageFlash, fadeImg;
        [SerializeField] CanvasGroup toastCG, bannerCG, promptCG;
        [SerializeField] GameObject pausePanel, completePanel, dialoguePanel;
        float toastTimer, bannerTimer = 4f, flashAlpha, pulse, fadeTarget = 0f, fadeValue = 1f, fadeDur = 1f;
        int promptFrame = -10, dialogueStartFrame = -10, lineIdx;
        string[] lines; string fullLine = ""; float typed;

        public static void Say(string msg, float dur = 3f) { if (I != null) I.Toast(msg, dur); }

        /// <summary>Creates all HUD / dialogue / pause / complete / fade canvases (run once by the scene builder).</summary>
        public void BuildUI()
        {
            BuildHUD(); BuildDialogue(); BuildPause(); BuildComplete(); BuildFade();
        }

        void Awake()
        {
            I = this;
            UIF.EnsureEventSystem();
            GameInput.LookSensitivity = PlayerPrefs.GetFloat("MI_sens", 1f);
            if (crystalText == null) BuildUI();
            RefreshSettingsLabels();
        }

        void Start()
        {
            int lvl = GameManager.CurrentLevel;
            bannerText.text = "<size=42>LEVEL " + (lvl + 1) + "</size>\n<size=86>" + GameManager.LevelTitles[lvl].ToUpper() + "</size>";
            FadeTo(0f, 1.2f);
        }

        // ------------------------------------------------------------ build
        void BuildHUD()
        {
            Canvas cv = UIF.MakeCanvas("HUD", 10);
            cv.transform.SetParent(transform, false);
            Transform t = cv.transform;
            Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BC = new Vector2(0.5f, 0), TC = new Vector2(0.5f, 1), BL = new Vector2(0, 0), C = new Vector2(0.5f, 0.5f);

            damageFlash = UIF.Panel(t, "Flash", new Color(1, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, false);
            UIF.Stretch(damageFlash.gameObject);

            Image cp = UIF.Panel(t, "CrystalPanel", new Color(0.05f, 0.08f, 0.15f, 0.55f), TL, TL, new Vector2(30, -30), new Vector2(300, 74));
            crystalIcon = UIF.Icon(cp.transform, "Gem", ProcTex.GemSprite(), new Color(0.35f, 0.9f, 1f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(50, 50));
            crystalText = UIF.Label(cp.transform, "0 / 5", 42, Color.white, TextAnchor.MiddleLeft, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(84, 0), new Vector2(200, 60));

            Image hp = UIF.Panel(t, "HeartPanel", new Color(0.05f, 0.08f, 0.15f, 0.55f), TL, TL, new Vector2(30, -114), new Vector2(300, 64));
            hearts = new Image[3];
            for (int i = 0; i < 3; i++)
                hearts[i] = UIF.Icon(hp.transform, "Heart" + i, ProcTex.HeartSprite(), new Color(1f, 0.25f, 0.3f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(18 + i * 60, 0), new Vector2(48, 48));

            keysText = UIF.Label(t, "", 28, Color.white, TextAnchor.MiddleLeft, TL, TL, new Vector2(34, -190), new Vector2(700, 44));

            Image op = UIF.Panel(t, "ObjectivePanel", new Color(0.05f, 0.08f, 0.15f, 0.55f), TR, TR, new Vector2(-30, -30), new Vector2(560, 130));
            UIF.Label(op.transform, "OBJECTIVE", 22, new Color(1f, 0.85f, 0.35f), TextAnchor.UpperLeft, TL, TL, new Vector2(20, -12), new Vector2(500, 30));
            objText = UIF.Label(op.transform, "", 30, Color.white, TextAnchor.UpperLeft, TL, TL, new Vector2(20, -44), new Vector2(520, 80), FontStyle.Normal);

            bannerText = UIF.Label(t, "", 60, Color.white, TextAnchor.UpperCenter, TC, TC, new Vector2(0, -150), new Vector2(1400, 220));
            bannerCG = bannerText.gameObject.AddComponent<CanvasGroup>();

            toastText = UIF.Label(t, "", 36, Color.white, TextAnchor.MiddleCenter, BC, BC, new Vector2(0, 170), new Vector2(1500, 70));
            toastCG = toastText.gameObject.AddComponent<CanvasGroup>(); toastCG.alpha = 0f;

            Image pp = UIF.Panel(t, "Prompt", new Color(0.05f, 0.08f, 0.15f, 0.7f), BC, BC, new Vector2(0, 260), new Vector2(560, 64));
            promptText = UIF.Label(pp.transform, "", 34, new Color(1f, 0.95f, 0.6f), TextAnchor.MiddleCenter, C, C, Vector2.zero, new Vector2(540, 60));
            promptCG = pp.gameObject.AddComponent<CanvasGroup>(); promptCG.alpha = 0f;

            UIF.Label(t, "WASD move   |   Shift run   |   Space jump   |   E interact   |   Esc pause   |   Mouse camera", 22, new Color(1, 1, 1, 0.75f), TextAnchor.LowerLeft, BL, BL, new Vector2(30, 16), new Vector2(1300, 34), FontStyle.Normal);
        }

        void BuildDialogue()
        {
            Canvas cv = UIF.MakeCanvas("Dialogue", 20);
            cv.transform.SetParent(transform, false);
            Vector2 BC = new Vector2(0.5f, 0), TL = new Vector2(0, 1), BR = new Vector2(1, 0);
            Image p = UIF.Panel(cv.transform, "DialogueBox", new Color(0.06f, 0.09f, 0.18f, 0.92f), BC, BC, new Vector2(0, 40), new Vector2(1400, 250));
            dialoguePanel = p.gameObject;
            dlgName = UIF.Label(p.transform, "", 40, new Color(1f, 0.85f, 0.35f), TextAnchor.UpperLeft, TL, TL, new Vector2(34, -20), new Vector2(900, 52));
            dlgBody = UIF.Label(p.transform, "", 34, Color.white, TextAnchor.UpperLeft, TL, TL, new Vector2(34, -80), new Vector2(1330, 130), FontStyle.Normal);
            UIF.Label(p.transform, "[E] / click to continue", 24, new Color(1, 1, 1, 0.6f), TextAnchor.LowerRight, BR, BR, new Vector2(-30, 16), new Vector2(500, 34), FontStyle.Normal);
            dialoguePanel.SetActive(false);
        }

        void BuildPause()
        {
            Canvas cv = UIF.MakeCanvas("Pause", 30);
            cv.transform.SetParent(transform, false);
            Image bg = UIF.Panel(cv.transform, "PauseBG", new Color(0, 0, 0, 0.6f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, false);
            UIF.Stretch(bg.gameObject);
            bg.raycastTarget = true;
            pausePanel = bg.gameObject;
            Vector2 C = new Vector2(0.5f, 0.5f);
            Image box = UIF.Panel(bg.transform, "Box", new Color(0.08f, 0.12f, 0.22f, 0.96f), C, C, Vector2.zero, new Vector2(760, 820));
            UIF.Label(box.transform, "PAUSED", 70, Color.white, TextAnchor.MiddleCenter, C, C, new Vector2(0, 320), new Vector2(600, 90));
            Color blue = new Color(0.2f, 0.45f, 0.8f), green = new Color(0.2f, 0.65f, 0.4f), red = new Color(0.75f, 0.3f, 0.3f);
            UIF.Btn(box.transform, "Resume", new Vector2(0, 220), new Vector2(520, 80), green, ButtonAction.Kind.Resume);
            sensText = UIF.Label(box.transform, "Camera sensitivity: 1.0", 32, Color.white, TextAnchor.MiddleCenter, C, C, new Vector2(0, 120), new Vector2(560, 50));
            UIF.Btn(box.transform, "-", new Vector2(-250, 120), new Vector2(70, 60), blue, ButtonAction.Kind.SensDown);
            UIF.Btn(box.transform, "+", new Vector2(250, 120), new Vector2(70, 60), blue, ButtonAction.Kind.SensUp);
            Button musicBtn = UIF.Btn(box.transform, "Music: ON", new Vector2(0, 30), new Vector2(520, 70), blue, ButtonAction.Kind.ToggleMusic, 0, null, 32);
            musicText = musicBtn.GetComponentInChildren<Text>();
            UIF.Btn(box.transform, "Restart Level", new Vector2(0, -70), new Vector2(520, 80), blue, ButtonAction.Kind.Restart);
            UIF.Btn(box.transform, "Main Menu", new Vector2(0, -170), new Vector2(520, 80), red, ButtonAction.Kind.MainMenu);
            UIF.Label(box.transform, "Hearts refill at checkpoints. Falling in water or lava sends you to the last checkpoint.", 24, new Color(1, 1, 1, 0.7f), TextAnchor.MiddleCenter, C, C, new Vector2(0, -300), new Vector2(640, 90), FontStyle.Normal);
            pausePanel.SetActive(false);
            RefreshSettingsLabels();
        }

        void BuildComplete()
        {
            Canvas cv = UIF.MakeCanvas("Complete", 40);
            cv.transform.SetParent(transform, false);
            Image bg = UIF.Panel(cv.transform, "CompleteBG", new Color(0, 0, 0, 0.65f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, false);
            UIF.Stretch(bg.gameObject);
            bg.raycastTarget = true;
            completePanel = bg.gameObject;
            Vector2 C = new Vector2(0.5f, 0.5f);
            Image box = UIF.Panel(bg.transform, "Box", new Color(0.08f, 0.14f, 0.24f, 0.97f), C, C, Vector2.zero, new Vector2(920, 640));
            completeTitle = UIF.Label(box.transform, "LEVEL COMPLETE!", 74, new Color(1f, 0.9f, 0.4f), TextAnchor.MiddleCenter, C, C, new Vector2(0, 220), new Vector2(860, 100));
            completeStats = UIF.Label(box.transform, "", 38, Color.white, TextAnchor.MiddleCenter, C, C, new Vector2(0, 40), new Vector2(820, 280), FontStyle.Normal);
            Button b = UIF.Btn(box.transform, "Continue", new Vector2(0, -230), new Vector2(480, 90), new Color(0.2f, 0.65f, 0.4f), ButtonAction.Kind.NextLevel, 0, null, 40);
            completeBtnText = b.GetComponentInChildren<Text>();
            completePanel.SetActive(false);
        }

        void BuildFade()
        {
            Canvas cv = UIF.MakeCanvas("Fade", 100);
            cv.transform.SetParent(transform, false);
            fadeImg = UIF.Panel(cv.transform, "Fade", new Color(0, 0, 0, 1), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, false);
            UIF.Stretch(fadeImg.gameObject);
        }

        // ------------------------------------------------------------ api
        public void FadeTo(float a, float dur) { fadeTarget = a; fadeDur = Mathf.Max(0.01f, dur); }
        public void PulseCrystal() { pulse = 1f; }
        public void FlashDamage() { flashAlpha = 1f; }
        public void Toast(string msg, float dur) { toastText.text = msg; toastTimer = dur; }
        public void SetPrompt(string s) { promptText.text = s; promptFrame = Time.frameCount; }

        public void StartDialogue(string who, string[] ls)
        {
            if (ls == null || ls.Length == 0) return;
            lines = ls; lineIdx = 0; typed = 0f; fullLine = ls[0];
            dlgName.text = who; dlgBody.text = "";
            dialoguePanel.SetActive(true);
            GameManager.Instance.DialogueOpen = true;
            dialogueStartFrame = Time.frameCount;
        }

        void EndDialogue()
        {
            dialoguePanel.SetActive(false);
            GameManager.Instance.DialogueOpen = false;
            DialogueEndFrame = Time.frameCount;
        }

        public void ShowComplete()
        {
            GameManager gm = GameManager.Instance;
            int t = Mathf.FloorToInt(gm.LevelTime);
            bool last = GameManager.CurrentLevel >= 2;
            completeTitle.text = last ? "ADVENTURE COMPLETE!" : "LEVEL COMPLETE!";
            string s = "Crystals found:  " + gm.Crystals + " / " + gm.RequiredCrystals + "\nTime:  " + (t / 60) + ":" + (t % 60).ToString("00");
            s += "\nTotal crystals so far:  " + GameManager.TotalCrystals;
            if (last) s += "\n\n<size=30>You restored the Crystal Heart of Mystery Island!\n(Prototype build - more content coming in the final version)</size>";
            else s += "\n\n<size=30>Next: " + GameManager.LevelTitles[GameManager.CurrentLevel + 1] + "</size>";
            completeStats.text = s;
            completeBtnText.text = last ? "Main Menu" : "Continue";
            completePanel.SetActive(true);
        }

        public void ChangeSens(float d)
        {
            GameInput.LookSensitivity = Mathf.Clamp(GameInput.LookSensitivity + d, 0.2f, 3f);
            PlayerPrefs.SetFloat("MI_sens", GameInput.LookSensitivity);
            RefreshSettingsLabels();
        }

        public void ToggleMusic() { AudioManager.SetMusicOn(!AudioManager.MusicOn); RefreshSettingsLabels(); }

        public void RefreshSettingsLabels()
        {
            if (sensText != null) sensText.text = "Camera sensitivity: " + GameInput.LookSensitivity.ToString("0.0");
            if (musicText != null) musicText.text = AudioManager.MusicOn ? "Music: ON" : "Music: OFF";
        }

        // ------------------------------------------------------------ loop
        void Update()
        {
            GameManager gm = GameManager.Instance;
            float udt = Time.unscaledDeltaTime;
            fadeValue = Mathf.MoveTowards(fadeValue, fadeTarget, udt / fadeDur);
            fadeImg.color = new Color(0, 0, 0, fadeValue);
            fadeImg.raycastTarget = fadeValue > 0.9f;
            if (gm == null) return;

            crystalText.text = gm.Crystals + " / " + gm.RequiredCrystals;
            keysText.text = gm.KeysLabel();
            objText.text = gm.Objective;
            for (int i = 0; i < hearts.Length; i++) hearts[i].color = i < gm.Hearts ? new Color(1f, 0.25f, 0.3f) : new Color(0.2f, 0.2f, 0.25f, 0.6f);
            pulse = Mathf.MoveTowards(pulse, 0f, udt * 2.5f);
            crystalIcon.transform.localScale = Vector3.one * (1f + pulse * 0.5f);

            if (toastTimer > 0f) { toastTimer -= udt; toastCG.alpha = Mathf.Clamp01(toastTimer * 2f); } else toastCG.alpha = 0f;
            if (bannerTimer > 0f) { bannerTimer -= udt; bannerCG.alpha = Mathf.Clamp01(Mathf.Min(bannerTimer, 4f - bannerTimer + 0.2f) * 1.5f); } else bannerCG.alpha = 0f;
            flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, udt * 1.6f);
            damageFlash.color = new Color(1f, 0f, 0f, flashAlpha * 0.4f);

            if (GameInput.PauseDown && !gm.LevelComplete && !gm.DialogueOpen) { gm.TogglePause(); RefreshSettingsLabels(); }
            pausePanel.SetActive(gm.Paused);

            if (gm.DialogueOpen)
            {
                typed += udt * 48f;
                int n = Mathf.Min(fullLine.Length, Mathf.FloorToInt(typed));
                dlgBody.text = fullLine.Substring(0, n);
                if (Time.frameCount != dialogueStartFrame && GameInput.ConfirmDown)
                {
                    if (n < fullLine.Length) typed = fullLine.Length;
                    else
                    {
                        lineIdx++;
                        if (lineIdx >= lines.Length) EndDialogue();
                        else { fullLine = lines[lineIdx]; typed = 0f; AudioManager.Play("talk"); }
                    }
                }
            }
        }

        void LateUpdate()
        {
            promptCG.alpha = (promptFrame == Time.frameCount) ? 1f : 0f;
        }
    }
}
