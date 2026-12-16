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

            var kmh = Mathf.RoundToInt(targetBody.linearVelocity.magnitude * 3.6f);
            GUI.Label(new Rect(22, Screen.height - 72, 320, 42), $"{kmh} KM/H", labelStyle);
            GUI.Label(new Rect(22, Screen.height - 38, 720, 28),
                "WASD / FLECHAS · ESPACIO FRENO · SHIFT NITRO · Q/E CLIMA", hintStyle);
        }

        static GUIStyle MakeStyle(int size, FontStyle style)
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = style };
            s.normal.textColor = Color.white;
            return s;
        }
    }
}