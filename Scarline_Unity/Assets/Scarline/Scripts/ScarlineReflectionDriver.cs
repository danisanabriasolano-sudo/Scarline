using UnityEngine;

namespace Scarline
{
    /// <summary>Fuerza captura de reflection probes al arrancar (brillo tipo consola en metal/vidrio).</summary>
    public class ScarlineReflectionDriver : MonoBehaviour
    {
        public ReflectionProbe[] probes;

        void Awake() => RenderAllProbes();

        void Start() => RenderAllProbes();

        void Update()
        {
            if (Time.frameCount % 900 != 0) return;
            RenderAllProbes();
        }

        public void RenderAllProbes()
        {
            if (probes == null || probes.Length == 0)
                probes = GetComponentsInChildren<ReflectionProbe>(true);

            foreach (var probe in probes)
            {
                if (!probe) continue;
                probe.RenderProbe();
            }
        }
    }
}