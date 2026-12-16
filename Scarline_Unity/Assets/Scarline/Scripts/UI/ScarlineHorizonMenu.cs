using Scarline;
using UnityEngine;

namespace Scarline.UI
{
    public sealed class ScarlineHorizonMenu : MonoBehaviour
    {
        ScarlineHorizonClimate climate;
        GUIStyle titleStyle;
        GUIStyle bodyStyle;
        GUIStyle buttonStyle;
        bool showMenu = true;

        void Awake()
        {
            climate = FindFirstObjectByType<ScarlineHorizonClimate>();
            ScarlineDrivingGate.Reset();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                showMenu = true;
                ScarlineDrivingGate.Reset();
            }
        }

        void OnGUI()
        {
            if (!showMenu) return;

            titleStyle ??= Make(38, FontStyle.Bold);
            bodyStyle ??= Make(18, FontStyle.Normal);
            buttonStyle ??= new GUIStyle(GUI.skin.button)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            GUI.color = new Color(0.05f, 0.06f, 0.1f, 0.82f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            var w = Mathf.Min(520f, Screen.width - 48f);
            var x = (Screen.width - w) * 0.5f;
            GUI.Label(new Rect(x, Screen.height * 0.22f, w, 56f), "SCARLINE HORIZON", titleStyle);
            GUI.Label(new Rect(x, Screen.height * 0.32f, w, 120f),
                "Conducción infinita en navegador.\nWASD · ESPACIO FRENO · SHIFT NITRO · R RESET\nQ / E cambian el clima.",
                bodyStyle);

            if (climate)
            {
                GUI.Label(new Rect(x, Screen.height * 0.46f, w, 32f),
                    $"Clima: {climate.CurrentName}", bodyStyle);
            }

            var btn = new Rect((Screen.width - 220f) * 0.5f, Screen.height * 0.56f, 220f, 52f);
            if (GUI.Button(btn, "JUGAR", buttonStyle))
                BeginDrive();

            if (Event.current.type == EventType.KeyDown &&
                (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter))
                BeginDrive();
        }

        void BeginDrive()
        {
            ScarlineDrivingGate.AllowDriving();
            showMenu = false;
        }

        static GUIStyle Make(int size, FontStyle style)
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = style, alignment = TextAnchor.MiddleCenter };
            s.normal.textColor = Color.white;
            return s;
        }
    }
}