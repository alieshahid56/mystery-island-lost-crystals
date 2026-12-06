using UnityEngine;
using UnityEngine.UI;

namespace MysteryIsland
{
    /// <summary>Serialized button behaviour (so menus saved in the scene work without code-added listeners).</summary>
    [RequireComponent(typeof(Button))]
    public class ButtonAction : MonoBehaviour
    {
        public enum Kind { StartGame, LoadLevel, Resume, Restart, MainMenu, NextLevel, SensDown, SensUp, ToggleMusic, TogglePanel, ClosePanel, Quit }

        public Kind kind;
        public int arg;
        public GameObject target;

        void Awake()
        {
            Button b = GetComponent<Button>();
            if (b != null) b.onClick.AddListener(Click);
        }

        void Click()
        {
            AudioManager.Play("click");
            GameManager gm = GameManager.Instance;
            switch (kind)
            {
                case Kind.StartGame: GameManager.StartNewGame(); break;
                case Kind.LoadLevel: GameManager.TotalCrystals = 0; GameManager.LoadLevel(arg); break;
                case Kind.Resume: if (gm != null) gm.TogglePause(); break;
                case Kind.Restart: if (gm != null) gm.RestartLevel(); break;
                case Kind.MainMenu: if (gm != null) gm.GoToMenu(); else { Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene(GameManager.SceneNames[0]); } break;
                case Kind.NextLevel: if (gm != null) gm.NextLevel(); break;
                case Kind.SensDown: if (UIManager.I != null) UIManager.I.ChangeSens(-0.2f); break;
                case Kind.SensUp: if (UIManager.I != null) UIManager.I.ChangeSens(0.2f); break;
                case Kind.ToggleMusic: if (UIManager.I != null) UIManager.I.ToggleMusic(); break;
                case Kind.TogglePanel: if (target != null) target.SetActive(!target.activeSelf); break;
                case Kind.ClosePanel: if (target != null) target.SetActive(false); break;
                case Kind.Quit:
    #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
    #else
                    Application.Quit();
    #endif
                    break;
            }
        }
    }
}
