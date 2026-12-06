using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryIsland
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public static readonly string[] SceneNames = { "MainMenu", "Level1_GreenValley", "Level2_AncientTemple", "Level3_CrystalCavern" };
        public static readonly string[] LevelTitles = { "Green Valley", "Ancient Temple", "Crystal Cavern" };
        public static int CurrentLevel = 0;
        public static int TotalCrystals = 0;

        [Header("Level setup (set by the scene)")]
        public int levelIndex = 0;
        public int musicTheme = 0;
        public PlayerController Player;
        public Vector3 CheckpointPos;
        public float CheckpointYaw;
        public float FallY = -60f;
        public int RequiredCrystals = 5;

        [Header("Runtime state")]
        public int Crystals, Hearts = 3, MaxHearts = 3, Plates;
        public bool Paused, LevelComplete, DialogueOpen, Respawning;
        public float LevelTime;
        public string Objective = "";

        readonly HashSet<string> keys = new HashSet<string>();
        readonly HashSet<string> flags = new HashSet<string>();
        bool lastLock = false;

        public bool InputBlocked { get { return Paused || LevelComplete || DialogueOpen || Respawning; } }

        void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            CurrentLevel = levelIndex;
            Hearts = MaxHearts;
        }

        void Start()
        {
            if (Player == null) Player = FindFirstObjectByType<PlayerController>();
            AudioManager.Ensure();
            AudioManager.StartTheme(musicTheme);
            GameInput.LockCursor(true);
        }

        public static int CurrentLevelFromTheme(int theme) { return Mathf.Clamp(theme, 0, 2); }

        public void Configure(LevelInfo info)
        {
            RequiredCrystals = info.required;
            levelIndex = GameManager.CurrentLevelFromTheme(info.theme);
            musicTheme = info.theme;
            CheckpointPos = info.spawn;
            CheckpointYaw = info.yaw;
            FallY = info.fallY;
            Hearts = MaxHearts;
        }

        void Update()
        {
            if (!Paused && !LevelComplete) LevelTime += Time.deltaTime;
            bool wantLock = !Paused && !LevelComplete;
            if (wantLock != lastLock || (wantLock && Cursor.lockState != CursorLockMode.Locked && Time.frameCount % 30 == 0 && !Application.isEditor))
            {
                lastLock = wantLock;
                GameInput.LockCursor(wantLock);
            }
            if (Player != null && !Respawning && !LevelComplete && Player.transform.position.y < FallY) RespawnPlayer();
        }

        // ---------------- state ----------------
        public void SetFlag(string f) { flags.Add(f); }
        public bool HasFlag(string f) { return flags.Contains(f); }
        public void AddKey(string id) { keys.Add(id); flags.Add("key:" + id); }
        public bool HasKey(string id) { return keys.Contains(id); }
        public void UseKey(string id) { keys.Remove(id); }

        public string KeysLabel()
        {
            if (keys.Count == 0) return "";
            string s = "Keys: ";
            foreach (string k in keys)
            {
                if (k == "red") s += "<color=#ff5a5a>Red Key</color>  ";
                else if (k == "gold") s += "<color=#ffd24a>Golden Key</color>  ";
                else s += k + "  ";
            }
            return s;
        }

        public void AddCrystal()
        {
            Crystals++;
            AudioManager.Play("crystal");
            if (UIManager.I != null) UIManager.I.PulseCrystal();
            if (Crystals == RequiredCrystals)
            {
                SetFlag("allCrystals");
                AudioManager.Play("portalOpen", 0.8f);
                UIManager.Say("All crystals collected! The portal awakens!", 4f);
            }
            else UIManager.Say("Crystal " + Crystals + " / " + RequiredCrystals, 1.6f);
        }

        public void SetCheckpoint(Vector3 pos, float yaw)
        {
            CheckpointPos = pos;
            CheckpointYaw = yaw;
            Hearts = MaxHearts;
        }

        // ---------------- damage / respawn ----------------
        public void DamagePlayer(Vector3 source)
        {
            if (Player == null || Respawning || LevelComplete) return;
            if (Player.IsInvulnerable) return;
            Hearts--;
            AudioManager.Play("hurt", 0.9f);
            if (UIManager.I != null) UIManager.I.FlashDamage();
            Player.Knockback(source);
            FX.Burst(Player.transform.position + Vector3.up, new Color(1f, 0.3f, 0.3f, 0.9f), 14, 3f, 0.2f, 0.6f, 0.3f);
            if (Hearts <= 0) RespawnPlayer();
        }

        public void RespawnPlayer()
        {
            if (Respawning || LevelComplete) return;
            StartCoroutine(RespawnRoutine());
        }

        IEnumerator RespawnRoutine()
        {
            Respawning = true;
            if (UIManager.I != null) UIManager.I.FadeTo(1f, 0.3f);
            yield return new WaitForSeconds(0.45f);
            if (Player != null) Player.Teleport(CheckpointPos, CheckpointYaw);
            Hearts = MaxHearts;
            UIManager.Say("Back at the last checkpoint. Try again!", 2.5f);
            if (UIManager.I != null) UIManager.I.FadeTo(0f, 0.4f);
            yield return new WaitForSeconds(0.25f);
            Respawning = false;
        }

        // ---------------- level flow ----------------
        public void CompleteLevel()
        {
            if (LevelComplete) return;
            LevelComplete = true;
            TotalCrystals += Crystals;
            AudioManager.Play("complete");
            GameInput.LockCursor(false);
            if (UIManager.I != null) UIManager.I.ShowComplete();
        }

        public void TogglePause()
        {
            if (LevelComplete) return;
            Paused = !Paused;
            Time.timeScale = Paused ? 0f : 1f;
            AudioManager.Play("click");
        }

        public void NextLevel()
        {
            Time.timeScale = 1f;
            if (CurrentLevel >= 2) { GoToMenu(); return; }
            LoadLevel(CurrentLevel + 1);
        }

        public static void LoadLevel(int level)
        {
            Time.timeScale = 1f;
            CurrentLevel = Mathf.Clamp(level, 0, 2);
            SceneManager.LoadScene(SceneNames[CurrentLevel + 1]);
        }

        public static void StartNewGame()
        {
            TotalCrystals = 0;
            LoadLevel(0);
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames[CurrentLevel + 1]);
        }

        public void GoToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames[0]);
        }
    }
}
