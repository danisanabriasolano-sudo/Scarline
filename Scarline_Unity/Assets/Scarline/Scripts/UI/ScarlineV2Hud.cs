using Scarline.Core;
using Scarline.Police;
using UnityEngine;

namespace Scarline.UI
{
    /// <summary>HUD V2: velocidad + WANTED desde PolicePursuitDirector.</summary>
    public class ScarlineV2Hud : MonoBehaviour
    {
        public Speedometer speedometer;
        GUIStyle wantedStyle;

        void Awake()
        {
            speedometer ??= GetComponent<Speedometer>();
        }

        void OnGUI()
        {
            var director = FindFirstObjectByType<PolicePursuitDirector>();
            if (!director || director.WantedLevel <= 0) return;

            wantedStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.UpperRight
            };
            wantedStyle.normal.textColor = new Color(1f, 0.85f, 0.35f);

            var stars = new string('★', director.WantedLevel);
            GUI.Label(new Rect(Screen.width - 220f, 12f, 200f, Screen.height * 0.08f), $"WANTED {stars}", wantedStyle);
        }
    }
}