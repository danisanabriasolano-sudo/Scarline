using UnityEngine;

namespace Scarline.UI
{
    public sealed class Speedometer : MonoBehaviour
    {
        public Rigidbody targetBody;

        GUIStyle labelStyle;
        GUIStyle hintStyle;

        void OnGUI()
        {
            if (!targetBody) return;

            labelStyle ??= MakeStyle(25, FontStyle.Bold);
            hintStyle ??= MakeStyle(16, FontStyle.Normal);

            var hudTop = Screen.height * 0.85f;
            var hudHeight = Screen.height * 0.15f;
            var padding = 14f;

            var kmh = Mathf.RoundToInt(targetBody.linearVelocity.magnitude * 3.6f);
            GUI.Label(new Rect(padding, hudTop + 8f, 320f, hudHeight * 0.42f), $"{kmh} KM/H", labelStyle);
            GUI.Label(new Rect(padding, hudTop + hudHeight * 0.48f, Screen.width * 0.75f, hudHeight * 0.4f),
                "WASD / FLECHAS · ESPACIO FRENO · SHIFT NITRO · Q/E CLIMA", hintStyle);
        }

        static GUIStyle MakeStyle(int size, FontStyle style)
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = style };
            s.normal.textColor = Color.white;
            s.normal.background = null;
            s.hover.background = null;
            s.active.background = null;
            s.focused.background = null;
            return s;
        }
    }
}