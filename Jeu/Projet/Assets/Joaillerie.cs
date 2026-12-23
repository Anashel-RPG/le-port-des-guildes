using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Maelle {
    readonly Transform[] pendants=new Transform[3];
    static readonly int Finition=Shader.PropertyToID("_FinitionGarde"),PierreFine=Shader.PropertyToID("_PierreFine");
    static readonly Vector4[] aciers={new Vector4(1,1,1,1),new Vector4(1.78f,1.67f,1.54f,.76f),
        new Vector4(.5f,.43f,.53f,1.17f),new Vector4(1.66f,1.025f,.61f,.91f)};
    static readonly int Dessin=Shader.PropertyToID("_Dessin");
    static readonly int Sceaux=Shader.PropertyToID("_Sceaux");
    static readonly int PatineAcier=Shader.PropertyToID("_PatineAcier");
    void Emailler(){
        if(!garde||!mat.tissu)return;
        mat.tissu.SetTexture(Sceaux,Resources.Load<Texture2D>("Sceaux"));
        mat.tissu.SetTexture(PatineAcier,Resources.Load<Texture2D>("Acier"));
    }
    void Suspendre(){
        if(!mat.tissu)return;
        for(int k=0;k<3;k++){
            var f=new Forme();
            const int dorure=0xf1af4d;
            void Anneau(V centre,float rx,float ry,float epais,float sens=0){
                f.BordLisse(24,i=>centre+R(0,sens)*P(rx*Cos(PI*i/12),ry*Sin(PI*i/12),0),epais,dorure,DorureGarde);
            }
            void Filigrane(V p,V q,float r)=>f.Rod(p,q,r,r,dorure,DorureGarde,8);
            V axe=P(0,0,.006f);
            f.Rod(P(0,0,-.036f),axe,.012f,.009f,0x815029,Peausserie,10);
            f.Ball(axe,V.one*.009f,dorure,Or,9);
            for(int i=0;i<3;i++)Anneau(axe-V.up*(.011f+.015f*i),.008f,.012f,.0028f,i==1?81:0);
            V c=axe-V.up*.096f;
            if(k==0){
                f.Rod(c-V.forward*.006f,c+V.forward*.004f,.048f,.048f,0x272136,52,24);
                Anneau(c+V.forward*.004f,.044f,.044f,.0054f);
                Anneau(c+V.forward*.007f,.034f,.034f,.0019f);
                for(int j=0;j<8;j++){
                    float a=j*PI/4;V z=c+V.forward*.011f;
                    V n=P(Sin(a),Cos(a),0),b=P(n.y,-n.x,0);
                    float d=j%2==0?.04f:.027f;
                    f.Tri(z+b*.009f,z+n*d,z-b*.009f,j%2==0?0xffda86:0xe9a457,DorureGarde,V.forward);
                }
                f.Ball(c+V.forward*.014f,V.one*.011f,0xf7ffff,55,9);
            }else if(k==1){
                V tete=c+V.up*.021f;
                Anneau(tete,.025f,.026f,.0053f);
                f.Ball(tete,V.one*.012f,0xfeffff,55,9);
                Filigrane(tete-V.up*.021f,c-V.up*.063f,.007f);
                for(int i=0;i<2;i++){
                    V p=c-V.up*(.035f+.017f*i);
                    Filigrane(p,p+V.right*(.019f+i*.006f),.0056f);
                }
            }else{
                Anneau(c+V.up*.035f,.011f,.012f,.0037f);
                Filigrane(c+V.up*.024f,c-V.up*.045f,.0066f);
                Filigrane(c+P(-.032f,.014f,0),c+P(.032f,.014f,0),.005f);
                f.BordLisse(24,i=>c+P(.048f*Cos(i*PI/24),-.044f*Sin(i*PI/24),0),.0053f,dorure,DorureGarde);
                for(int s=-1;s<=1;s+=2)f.Tri(c+P(s*.051f,.007f,0),c+P(s*.027f,-.009f,0),c+P(s*.054f,-.017f,0),dorure,DorureGarde,V.forward);
                f.Ball(c+P(0,.014f,.006f),V.one*.008f,0xeaffff,55,8);
            }
            // Le point de suspension suit la première lame de hanche.
            pendants[k]=f.Finish("Breloque • "+Parure.Noms[3][k],pans[0],mat.tissu,P(.019f,.005f,.101f));
            pendants[k].gameObject.SetActive(k==0);
        }
    }
    int breloque;
    internal void Personnaliser(Parure style){
        if(!garde||!mat.tissu)return;
        mat.tissu.SetVector(Finition,aciers[style[0]]);
        mat.tissu.SetColor(PierreFine,C(Parure.Gemmes[style[1]]));
        mat.tissu.SetFloat(Dessin,style[2]);
        breloque=style[3];
        for(int i=0;i<3;i++){
            pendants[i].gameObject.SetActive(breloque==i);
        }
    }
    void Balancer(float t,float pas,float marche){
        if(breloque>=3||!pendants[breloque])return;
        float angle=Sin(1.78f*t)*2.6f+marche*Sin(pas-.63f)*13;
        pendants[breloque].localRotation=R(-19-marche*8*(1+Cos(2*pas)),-22+angle*.36f,angle);
    }
 }
}
