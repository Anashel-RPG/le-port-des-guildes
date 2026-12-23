using UnityEngine;
#if UNITY_EDITOR
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]
#endif
namespace Port {
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PortTest))]
    public sealed class ProfilAtelier : MonoBehaviour {
        [Tooltip("Teinte du premier choix de gemme, sur la broche et les épaules.")]
        [ColorUsage(false)] public Color32 pierre = new Color32(245, 156, 44, 255);
        [Tooltip("Libellé du premier choix dans la garde-robe.")]
        public string nomGemme = "Ambre";
        [Tooltip("Longueur du trajet en mètres qui déclenche la course lors du clic.")]
        [Range(1f,8f)] public float distanceCourse = 3f;
        internal int Couleur => (pierre.r<<16) | (pierre.g<<8) | pierre.b;
        internal string Nom => string.IsNullOrWhiteSpace(nomGemme) ? "Pierre" : nomGemme.Trim();
    }
}
