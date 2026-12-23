using UnityEngine;
using V=UnityEngine.Vector3;
namespace Port {
 internal sealed class Grain {
    const int N=1450;
    static readonly V direction=new V(.076f,-1,.024f);
    readonly V[] p=new V[N],v=new V[N*4];
    readonly V[] pas=new V[6],trainees=new V[5];
    readonly Mesh m;
    readonly GameObject parent;
    readonly Transform cameraPluie;
    readonly System.Random rng=new System.Random(343);
    float Unit()=>(float)rng.NextDouble();
    public Grain(Camera c){
        cameraPluie=c.transform;parent=Forme.Node("Averse",null,V.zero).gameObject;
        for(int i=0;i<trainees.Length;i++)trainees[i]=direction*(.087f+.033f*i);
        int[] ix=new int[N*6];var uv=new Vector2[N*4];
        for(int j=0;j<N;j++){
            p[j]=new V(Unit()*16-8,Unit()*10,Unit()*18-8);
            int x=j*4;
            ix[j*6]=x;ix[j*6+1]=x+1;ix[j*6+2]=x+2;ix[j*6+3]=x;ix[j*6+4]=x+2;ix[j*6+5]=x+3;
            uv[x]=Vector2.zero;uv[x+1]=Vector2.right;uv[x+2]=Vector2.one;uv[x+3]=Vector2.up;
        }
        m=new Mesh();m.MarkDynamic();m.vertices=v;m.uv=uv;m.triangles=ix;m.bounds=new Bounds(V.zero,V.one*56);
        parent.AddComponent<MeshFilter>().sharedMesh=m;
        var r=parent.AddComponent<MeshRenderer>();
        r.sharedMaterial=new Material(Resources.Load<Shader>("Goutte"));r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        parent.SetActive(false);
    }
    public void Animer(float dt,float pluie,bool haut){
        bool present=pluie>.01f&&!haut;
        if(parent.activeSelf!=present)parent.SetActive(present);
        if(!present)return;
        V dx=cameraPluie.right*.006f,oeil=cameraPluie.position;
        V chute=direction*dt;
        for(int i=0;i<pas.Length;i++)pas[i]=chute*(8+i);
        for(int j=0;j<N;j++){
            V a=p[j]+pas[j%6];
            if(a.y<-.6f)a=new V(Unit()*16-8,9.15f+Unit(),Unit()*19-8);
            p[j]=a;
            int k=4*j;
            V b=(a-oeil).sqrMagnitude<.64f?a:a+trainees[j%5];
            v[k]=a-dx;v[k+1]=a+dx;v[k+2]=b+dx;v[k+3]=b-dx;
        }
        // Les limites fixes du volume de pluie sont posées à la construction.
        m.SetVertices(v,0,v.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
    }
 }
}
