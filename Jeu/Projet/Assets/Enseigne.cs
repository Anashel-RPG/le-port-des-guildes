using UnityEngine;
namespace Port {
 // Dernier passage sur la caméra du joueur. Le titre ne se reflète pas dans l'eau.
 [RequireComponent(typeof(Camera)),DisallowMultipleComponent]
 public sealed class Enseigne:MonoBehaviour {
    Material feuille;
    public bool Disponible=>feuille&&feuille.shader.isSupported&&feuille.GetTexture("_Gravure");
    void Awake(){
        var shader=Resources.Load<Shader>("Accueil");
        if(shader&&shader.isSupported){
            feuille=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
            feuille.SetTexture("_Gravure",Resources.Load<Texture2D>("Enseigne"));
        }
    }
    public void Montrer(float age,float opacite,float aspect,Vector2 souris){
        enabled=opacite>0&&Disponible;
        if(!enabled)return;
        // Les coordonnées sont communes à la pointe du curseur et à la gravure.
        float cote=Mathf.Min(.78f,.435f*aspect);
        float centre=aspect<1.13f?.5f*aspect:Mathf.Max(.256f*aspect,.602f*cote);
        if(aspect<1.13f)cote=Mathf.Min(.8f,.86f*aspect);
        float dx=(souris.x*aspect-centre)/cote,dy=(souris.y-.514f)/cote+.4014f;
        float survol=Mathf.Abs(dx)<.266f&&Mathf.Abs(dy)<.055f?1:0;
        feuille.SetVector("_Pose",new Vector4(centre,.514f,cote,aspect));
        feuille.SetVector("_Eclat",new Vector4(age,opacite,survol,0));
    }
    void OnRenderImage(RenderTexture entree,RenderTexture sortie){
        Graphics.Blit(entree,sortie,feuille);
    }
    void OnDestroy(){if(feuille)Destroy(feuille);}
 }
}
