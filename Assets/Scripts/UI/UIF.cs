using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace MysteryIsland
{
    /// <summary>Tiny uGUI factory so every menu/HUD is built from code (no prefabs needed).</summary>
    public static class UIF
    {
        static Font font;
        public static Font Font
        {
            get
            {
                if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
                return font;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { font = null; }

        public static Canvas MakeCanvas(string name, int order)
        {
            GameObject go = new GameObject(name);
            Canvas cv = go.AddComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = order;
            CanvasScaler sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920, 1080);
            sc.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return cv;
        }

        public static void EnsureEventSystem()
        {
            EventSystem es = Object.FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject go = new GameObject("EventSystem");
            es = go.AddComponent<EventSystem>();
        }
#if ENABLE_INPUT_SYSTEM
        if (!Application.isPlaying) return;   // the input module is added at runtime (keeps the saved scene clean)
        StandaloneInputModule old = es.GetComponent<StandaloneInputModule>();
        if (old != null) Object.Destroy(old);
        InputSystemUIInputModule m = es.GetComponent<InputSystemUIInputModule>();
        if (m == null) m = es.gameObject.AddComponent<InputSystemUIInputModule>();
        m.AssignDefaultActions();
        m.enabled = false; m.enabled = true;
#else
        if (es.GetComponent<StandaloneInputModule>() == null) es.gameObject.AddComponent<StandaloneInputModule>();
#endif
    }

        public static RectTransform Place(GameObject go, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(GameObject go)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image Panel(Transform parent, string name, Color c, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, bool round = true)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            if (round) { img.sprite = ProcTex.RoundSprite(); img.type = Image.Type.Sliced; }
            img.color = c;
            img.raycastTarget = false;
            Place(go, anchor, pivot, pos, size);
            return img;
        }

        public static Image Icon(Transform parent, string name, Sprite s, Color c, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.sprite = s; img.color = c; img.raycastTarget = false;
            Place(go, anchor, pivot, pos, size);
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color c, TextAnchor align, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 box, FontStyle style = FontStyle.Bold, bool outline = true)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = Font; t.text = text; t.fontSize = size; t.color = c; t.alignment = align; t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true; t.raycastTarget = false;
            Place(go, anchor, pivot, pos, box);
            if (outline)
            {
                Outline o = go.AddComponent<Outline>();
                o.effectColor = new Color(0, 0, 0, 0.65f);
                o.effectDistance = new Vector2(2f, -2f);
            }
            return t;
        }

        public static Button Btn(Transform parent, string label, Vector2 pos, Vector2 size, Color c, ButtonAction.Kind kind, int arg = 0, GameObject target = null, int fontSize = 34)
        {
            GameObject go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.sprite = ProcTex.RoundSprite(); img.type = Image.Type.Sliced; img.color = c;
            Button b = go.AddComponent<Button>();
            b.targetGraphic = img;
            ColorBlock cb = b.colors;
            cb.normalColor = Color.white; cb.highlightedColor = new Color(0.85f, 0.95f, 1f);
            cb.pressedColor = new Color(0.7f, 0.7f, 0.7f); cb.selectedColor = Color.white; cb.fadeDuration = 0.08f;
            b.colors = cb;
            Place(go, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            Text t = Label(go.transform, label, fontSize, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            t.raycastTarget = false;
            ButtonAction ba = go.AddComponent<ButtonAction>();
            ba.kind = kind; ba.arg = arg; ba.target = target;
            return b;
        }
    }
}
