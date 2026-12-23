using UnityEngine;

namespace Port
{
    // This part joins PortTest in the same Unity assembly.
    public sealed partial class PortTest
    {
        public float HauteurDeVoile => voile;
    }

    [RequireComponent(typeof(Light))]
    public sealed class FeuDuQuai : MonoBehaviour
    {
        public PortTest port;
        [Range(0.05f, 1f)] public float seuil = 0.90f;

        // The light stays still. The character is free to leave.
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
