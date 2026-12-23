using UnityEngine;

namespace Port
{
    // Cette partie rejoint PortTest dans le même assemblage Unity.
    public sealed partial class PortTest
    {
        public float HauteurDeVoile => voile;
    }

    [RequireComponent(typeof(Light))]
    public sealed class FeuDuQuai : MonoBehaviour
    {
        public PortTest port;
        [Range(0.05f, 1f)] public float seuil = 0.90f;

        // La lumière reste immobile. Le personnage peut repartir.
        void LateUpdate()
        {
            var feu = GetComponent<Light>();
            feu.enabled = port != null && port.HauteurDeVoile >= seuil;
        }

        void OnDisable()
        {
            GetComponent<Light>().enabled = false;
        }
    }
}
