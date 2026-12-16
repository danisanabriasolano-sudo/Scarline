using Scarline;
using UnityEngine;

namespace Scarline.UI
{
    public sealed class ScarlineHorizonHud : MonoBehaviour
    {
        ScarlineHorizonClimate climate;
        GUIStyle tagStyle;

        void Awake() => climate = FindFirstObjectByType<ScarlineHorizonClimate>();

        void OnGUI()
        {
            if (!ScarlineDrivingGate.DrivingAllowed) return;

            tagStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                alignment = TextAnchor.UpperRight,
                fontStyle = FontStyle.Italic
            };
            tagStyle.normal.textColor = new Color(1f, 1f, 1f, 0.85f);

            var name = climate ? climate.CurrentName : "Horizon";
            GUI.Label(new Rect(Screen.width - 280f, 12f, 260f, 28f), $"{name}  ·  Q/E clima", tagStyle);
        }
    }
}