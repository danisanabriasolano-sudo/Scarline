using UnityEngine;

namespace Scarline.City
{
    /// <summary>Marca la jerarquía paralela CityWorld_Real generada desde Fase 1.</summary>
    public sealed class ScarlineRealContentLayerTag : MonoBehaviour
    {
        [SerializeField] bool built;

        public bool IsBuilt => built;

        public void MarkBuilt() => built = true;
    }
}