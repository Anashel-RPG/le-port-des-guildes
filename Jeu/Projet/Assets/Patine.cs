using UnityEngine;

namespace Port {
 // Le tampon de profondeur de la vue principale fournit les petites ombres entre
 // les objets. Les caméras de réflexion restent indépendantes de ce traitement.
 [RequireComponent(typeof(Camera)),DisallowMultipleComponent]
 public sealed class Patine:MonoBehaviour {
    Camera vue;
    Material glacis;
    public bool Ombres=true,Optique=true;
    public float FoyerTenue;
    public void Temoin(bool brut){
        Ombres=!brut;
        Shader.SetGlobalFloat("_Temoin",brut?1f:0f);
    }
    public bool Actif=>glacis&&glacis.shader.isSupported;
    public int Passages { get;private set; }
    void OnEnable(){
        vue=GetComponent<Camera>();
        var source=Resources.Load<Shader>("Contact");
        if(!source||!source.isSupported||!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGHalf))return;
        vue.depthTextureMode|=DepthTextureMode.Depth;
        glacis=new Material(source){hideFlags=HideFlags.HideAndDontSave};
    }
    void OnDisable(){
        Temoin(false);
        if(glacis)Destroy(glacis);
        glacis=null;
    }
    void OnRenderImage(RenderTexture entree,RenderTexture sortie){
        if(!Actif||vue.orthographic||!Ombres){
            Graphics.Blit(entree,sortie);
            return;
        }
        var cadre=vue.transform;
        float hauteur=Mathf.Tan(vue.fieldOfView*.5f*Mathf.Deg2Rad)*2;
        float cote=hauteur*vue.aspect;
        float taille=Mathf.Min(1,Mathf.Min(1012f/entree.height,1800f/entree.width));
        int l=Mathf.Max(1,Mathf.RoundToInt(entree.width*taille)),h=Mathf.Max(1,Mathf.RoundToInt(entree.height*taille));
        var masque=RenderTexture.GetTemporary(l,h,0,RenderTextureFormat.RGHalf,RenderTextureReadWrite.Linear);
        masque.filterMode=FilterMode.Point;
        masque.wrapMode=TextureWrapMode.Clamp;
        RenderTexture net=null;
        try{
            glacis.SetVector("_Cone",new Vector4(cote,hauteur,1f/l,1f/h));
            Graphics.Blit(entree,masque,glacis,0);
            glacis.SetTexture("_Proximite",masque);
            // La zone de netteté se resserre quand la caméra se tourne vers les
            // boutiques. Pas de flou en vue de construction ou en regardant le sol.
            float ouverture=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,.915f,-cadre.forward.x))*
                             Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,.078f,Mathf.Abs(cadre.forward.y)))*
                             Mathf.SmoothStep(0,1,Mathf.InverseLerp(-1.06f,-2.82f,cadre.position.x));
            float foyer=Mathf.Clamp((cadre.position.x+5.94f)*Mathf.Lerp(.64f,1,ouverture),.4f,3.36f);
            ouverture*=Mathf.InverseLerp(.86f,2.77f,foyer);
            if(FoyerTenue>0){
                foyer=FoyerTenue;
                // La garde-robe en pied et son quai restent nets. Seul le gros plan ouvre le diaphragme.
                ouverture=Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.68f,1.34f,foyer));
            }
            if(Optique&&ouverture>.01f){
                glacis.SetFloat("_Portrait",FoyerTenue>0?1:0);
                net=RenderTexture.GetTemporary(entree.width,entree.height,0,entree.format);
                net.filterMode=FilterMode.Bilinear;
                net.wrapMode=TextureWrapMode.Clamp;
                glacis.SetVector("_Loupe",new Vector4(foyer,ouverture,1f/entree.width,1f/entree.height));
                Graphics.Blit(entree,net,glacis,1);
                Graphics.Blit(net,sortie,glacis,2);
            }else Graphics.Blit(entree,sortie,glacis,1);
            Passages++;
        } finally {
            glacis.SetTexture("_Proximite",null);
            if(net)RenderTexture.ReleaseTemporary(net);
            RenderTexture.ReleaseTemporary(masque);
        }
    }
 }
}
