using UnityEngine;
#if UNITY_EDITOR
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]
#endif
namespace Port {
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PortTest))]
    public sealed class ProfilAtelier : MonoBehaviour {
        [Tooltip("Color of the first gem choice, on the brooch and the shoulders.")]
        [ColorUsage(false)] public Color32 pierre = new Color32(245, 156, 44, 255);
        [Tooltip("Name of the first choice in the wardrobe. A name found in Langues.txt is translated.")]
        public string nomGemme = "Ambre";
        [Tooltip("Path length in meters that makes the character run after a click.")]
        [Range(1f,8f)] public float distanceCourse = 3f;
        internal int Couleur => (pierre.r<<16) | (pierre.g<<8) | pierre.b;
        internal string Nom => string.IsNullOrWhiteSpace(nomGemme) ? "Pierre" : nomGemme.Trim();
    }
}
