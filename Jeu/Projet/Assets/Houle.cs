using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    readonly float[] laisse=new float[1024];

    // Profil des blocs réellement posés sous la ligne d'eau, en mètres depuis le quai.
    void Ressac(float x,float z,float largeur,float profondeur){
        int debut=Max(0,FloorToInt((z-profondeur+15)*laisse.Length/34f));
        int fin=Min(laisse.Length,CeilToInt((z+profondeur+15)*laisse.Length/34f));
        for(int j=debut;j<fin;j++){
            float d=((j+.5f)*34/laisse.Length-15-z)/profondeur;
            float rive=x+largeur*Sqrt(Max(0,1-d*d));
            laisse[j]=Max(laisse[j],rive-5.05f);
        }
    }
    void Houle(GameObject eau){
        var carte=new Texture2D(laisse.Length,1,TextureFormat.RGBA32,false,true){
            name="Profil de la digue",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        var valeurs=new Color32[laisse.Length];
        for(int i=0;i<valeurs.Length;i++)valeurs[i]=new Color32((byte)RoundToInt(255*Clamp01(laisse[i])),0,0,255);
        carte.SetPixels32(valeurs);carte.Apply(false,true);
        var rendu=eau.GetComponent<Renderer>();
        rendu.sharedMaterial.SetTexture("_Digue",carte);
        rendu.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        // Les coordonnées locales conservent le volume de collision du cube d'origine.
        // La maille est resserrée le long des quais et s'élargit au large.
        const int nx=185,nz=219;
        var positions=new V[nx*nz];
        var indices=new int[(nx-1)*(nz-1)*6];
        float Axe(int i,int n,float centre,float pas){
            float t=i*2f/(n-1)-1;
            float bord=125f-Sign(t)*centre;
            return (centre+pas*t+(bord-pas)*Pow(t,7))/250;
        }
        int compteur=0;
        for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){
            int n=i+j*nx;
            positions[n]=P(Axe(i,nx,9,13.62f),.5f,Axe(j,nz,6,22.19f));
            if(i+1==nx||j+1==nz)continue;
            indices[compteur++]=n;indices[compteur++]=n+nx;indices[compteur++]=n+1;
            indices[compteur++]=n+nx;indices[compteur++]=n+nx+1;indices[compteur++]=n+1;
        }
        var houle=new Mesh{name="Mer • crêtes à la côte",vertices=positions,triangles=indices};
        houle.bounds=new Bounds(new V(0,.5f,0),new V(1,2.7f,1));
        houle.UploadMeshData(true);
        eau.GetComponent<MeshFilter>().sharedMesh=houle;
    }
 }
}
