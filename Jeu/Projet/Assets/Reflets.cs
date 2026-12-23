using UnityEngine;

namespace Port {
 // Reflet des façades et de la passante sur le film d'eau, dans le rendu standard de Unity.
 public sealed class Reflets:MonoBehaviour {
    Camera source,miroir;
    RenderTexture cible,large;
    static readonly int EchelleReflet=Shader.PropertyToID("_EchelleReflet");
    static readonly int Verre=Shader.PropertyToID("_Verre");
    static readonly int VerreMarin=Shader.PropertyToID("_VerreMarin");
    static readonly int Reflet=Shader.PropertyToID("_Reflet");
    static readonly int RefletMarin=Shader.PropertyToID("_RefletMarin");
    readonly Bounds dalles=new Bounds(new Vector3(-.275f,0,0),new Vector3(10,.31f,24.2f));
#if PORT_ESSAI
    internal int vuesMer,vuesPluie,vuesRecadrees;
    internal long pixelsMiroirs,pixelsEconomises;
#endif
    Material pierre,mer;
    Renderer surface;
    float force,niveau;
    readonly Plane[] plans=new Plane[6];
    readonly Bounds bassin=new Bounds(new Vector3(13,-.815f,8),new Vector3(17,.4f,45));
    public void Lier(Material mat,Renderer eau){
        pierre=mat;
        surface=eau;
        mer=eau.sharedMaterial;
        niveau=eau.transform.TransformPoint(new Vector3(0,.5f,0)).y;
        source=GetComponent<Camera>();
    }
    public void Intensite(float pluie)=>force=pluie;
    void OnPreCull(){
        if(!pierre||!mer)return;
        pierre.SetFloat(Verre,0);
        mer.SetFloat(VerreMarin,0);
        if(source.orthographic||source.transform.position.y<.12f)return;
        GeometryUtility.CalculateFrustumPlanes(source,plans);
        if(force<.68f&&GeometryUtility.TestPlanesAABB(plans,bassin)){
            Miroir(mer,ref large,niveau,"Reflet de la jetée",52,.108f);
#if PORT_ESSAI
            vuesMer++;
#endif
            mer.SetTexture(RefletMarin,large);
            mer.SetFloat(VerreMarin,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.68f,force)));
        }
        if(force<.035f||!GeometryUtility.TestPlanesAABB(plans,dalles))return;
        Miroir(pierre,ref cible,0,"Reflets dans les flaques",Vector3.Distance(source.transform.position,dalles.center)+dalles.extents.magnitude,.075f);
#if PORT_ESSAI
        vuesPluie++;
#endif
        pierre.SetTexture(Reflet,cible);
        pierre.SetFloat(Verre,1);
    }
    void Preparer(ref RenderTexture rt,int largeur,int hauteur,string nom){
        if(!rt||rt.width!=largeur||rt.height!=hauteur){
            Liberer(rt);
            rt=new RenderTexture(largeur,hauteur,24,RenderTextureFormat.ARGB32){
                name=nom,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        }
        if(!rt.IsCreated())rt.Create();
    }
    // Les deux coins inférieurs de la zone exclue doivent être au-dessus
    // de toutes les surfaces jusqu'à la limite de lecture du reflet. Les
    // distorsions maximales sont incorporées dans la marge verticale.
    bool AuDessus(float v,float profondeur,float sommet){
        return source.ViewportToWorldPoint(new Vector3(0,v,profondeur)).y>sommet
            && source.ViewportToWorldPoint(new Vector3(1,v,profondeur)).y>sommet;
    }
    void Miroir(Material recepteur,ref RenderTexture rt,float plan,string nom,float limite,float marge){
        if(!miroir){
            var support=new GameObject("Miroir du quai"){hideFlags=HideFlags.HideAndDontSave};
            miroir=support.AddComponent<Camera>();
            miroir.enabled=false;
        }
        int largeur=Mathf.Clamp(source.pixelWidth/2,192,960);
        int hauteur=Mathf.Clamp(source.pixelHeight/2,108,540);
        int lignes=(hauteur*2+2)/3;
        float fraction=(float)lignes/hauteur;
        // Une marge à l'entrée évite les réallocations quand l'angle oscille à la limite.
        float sommet=plan+.155f+(rt&&rt.height==lignes?0:.215f);
        bool recadrer=source.transform.position.y>sommet&&source.transform.up.y>.01f
            &&AuDessus(fraction-marge,limite,sommet);
        // Les shaders de la mer et du sol lisent la bande directement.
        Preparer(ref rt,largeur,recadrer?lignes:hauteur,nom);
        recepteur.SetFloat(EchelleReflet,recadrer?1f/fraction:1);
#if PORT_ESSAI
        pixelsMiroirs+=(long)largeur*(recadrer?lignes:hauteur);
        if(recadrer){ vuesRecadrees++;pixelsEconomises+=(long)largeur*(hauteur-lignes); }
#endif
        miroir.CopyFrom(source);
        miroir.depthTextureMode=DepthTextureMode.None;
        miroir.enabled=false;miroir.allowMSAA=false;
        miroir.targetTexture=rt;
        miroir.rect=new Rect(0,0,1,1);
        var symetrie=Matrix4x4.Scale(new Vector3(1,-1,1));
        symetrie.m13=2*plan;
        var tr=source.transform;
        miroir.transform.SetPositionAndRotation(symetrie.MultiplyPoint3x4(tr.position),
            Quaternion.LookRotation(symetrie.MultiplyVector(tr.forward),-symetrie.MultiplyVector(tr.up)));
        Matrix4x4 m=source.worldToCameraMatrix*symetrie;
        miroir.worldToCameraMatrix=m;
        // La coupe suit le niveau de chaque surface réfléchissante.
        var n=m.MultiplyVector(Vector3.up).normalized;
        float d=-Vector3.Dot(n,m.MultiplyPoint3x4(Vector3.up*(plan+.03f)));
        var projection=source.CalculateObliqueMatrix(new Vector4(n.x,n.y,n.z,d));
        if(recadrer){
            // Garder exactement le pas et le centre de chaque pixel source.
            projection.SetRow(1,(projection.GetRow(1)+(1-fraction)*projection.GetRow(3))/fraction);
        }
        miroir.projectionMatrix=projection;
        miroir.cullingMatrix=projection*m;
        bool avant=GL.invertCulling;
        bool masque=surface.forceRenderingOff;
        try {
            surface.forceRenderingOff=true;
            GL.invertCulling=!avant;
            miroir.Render();
        } finally {
            GL.invertCulling=avant;
            surface.forceRenderingOff=masque;
            miroir.targetTexture=null;
            miroir.ResetCullingMatrix();
        }
    }
    void Liberer(RenderTexture rt){
        if(rt){
            rt.Release();
            Destroy(rt);
        }
    }
    void OnDisable(){
        Liberer(cible);
        Liberer(large);
        cible=large=null;
        if(miroir)Destroy(miroir.gameObject);
        if(pierre)pierre.SetFloat(Verre,0);
        if(mer)mer.SetFloat(VerreMarin,0);
    }
 }
}
