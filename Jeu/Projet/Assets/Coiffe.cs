using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Forme {
    // Tresse à trois brins. La couleur et le reflet progressent le long de chaque brin.
    internal void Tresser(System.Func<float,V> chemin,int tours,int ton){
        const int section=10;
        int n=tours*48,initial=pts.Count;
        coupes??=new System.Collections.Generic.List<Vector2>();
        while(coupes.Count<initial)coupes.Add(Vector2.zero);
        for(int i=0;i<=n;i++){
            float t=(i%n)/(float)n;
            V centre=chemin(t),tangente=(chemin(t+.0001f)-chemin(t-.0001f)).normalized;
            V x=V.Cross(tangente,P(0,.951f,-.31f)).normalized,y=V.Cross(x,tangente);
            float phase=t*tours*2*PI;
            for(int j=0;j<section;j++){
                float a=2*PI*j/section,cs=Cos(a),sn=Sin(a);
                V p=centre+.0115f*x*cs+.0148f*y*sn;
                Add(p,(x*cs+y*.78f*sn).normalized,T(ton,.88f+.086f*cs),8,.8f+.19f*Max(0,cs));
                coupes.Add(new Vector2(Sin(a+.09f*Sin(phase)),.5f+.493f*Sin(phase)));
                if(i==0)continue;
                int k=initial+(i-1)*section,ga=k+j,dr=k+(j+1)%section;
                I(ga,dr,dr+section);I(ga,dr+section,ga+section);
            }
        }
    }
 }
 internal sealed partial class Maelle {
    static readonly int Ramasse=Shader.PropertyToID("_Ramasse");
    static readonly int Racine=Shader.PropertyToID("_Racine"),Meche=Shader.PropertyToID("_Meche"),Soleil=Shader.PropertyToID("_RefletCheveu");
    internal static readonly string[] Coupes={"Boucles libres","Couronne tressée","Chignon haut"};
    internal static readonly string[] Nuances={"Cuivre","Châtain","Blé doré","Ébène","Argent"};
    internal static readonly int[] Reflets={0xc3491d,0x693c30,0xe8b15d,0x252334,0xbac5d4};
    static readonly int[] Racines={0x431509,0x240e0c,0x75381a,0x0c0915,0x403549};
    static readonly int[] Pointes={0xffada0,0xde9154,0xfff1b7,0x827799,0xfffcde};
    readonly Transform[] attachesCoiffure=new Transform[Coupes.Length];
    internal void Coiffer(int coupe,int couleur){
        if(!mat.tissu)return;
        if(coupe>0&&!attachesCoiffure[coupe]){
            var f=new Forme();
            if(coupe==1)Couronne(f);else Chignon(f);
            attachesCoiffure[coupe]=f.Finish(Coupes[coupe],tete,mat.tissu);
        }
        for(int i=1;i<attachesCoiffure.Length;i++)
            if(attachesCoiffure[i])attachesCoiffure[i].gameObject.SetActive(i==coupe);
        mat.tissu.SetFloat(Ramasse,coupe==2?1:0);
        Color fond=C(Racines[couleur]);fond.a=couleur==0?0:1;
        mat.tissu.SetVector(Racine,fond);
        mat.tissu.SetVector(Meche,(Color)C(Reflets[couleur]));
        mat.tissu.SetVector(Soleil,(Color)C(Pointes[couleur]));
    }
    static void Couronne(Forme f){
        // Couronne inclinée au-dessus de la frange, épinglée à la nuque.
        const int tours=7;
        V Pose(float t,float rayon,float largeur){
            float a=2*PI*t,x=Sin(a),z=Cos(a);
            float d=.184f+.005f*Sin(3*a-.8f)-.016f*z;
            V haut=P(0,.951f,-.31f);
            V lateral=P(x,.31f*z,.951f*z);
            return P(0,.103f,-.016f)+lateral*(d+rayon)+haut*(largeur+.004f*Sin(2*a));
        }
        for(int j=0;j<3;j++){
            float delta=2*PI*j/3;
            V Brin(float t){
                float u=t*2*PI*tours+delta;
                return Pose(t,.0095f*Cos(2*u),.0167f*Sin(u));
            }
            f.Tresser(Brin,tours,j==0?0xb94a23:j==1?0x922e15:0xc15a24);
        }
        // Épingles en fleur de chaque côté, avec une petite perle au cœur.
        for(int i=0;i<2;i++){
            float centre=i==0?.118f:.582f;
            for(int j=-1;j<=1;j++){
                float t=centre+.036f*j;
                V p=Pose(t,.022f,.009f*j);
                float taille=j==0?.0097f:.0053f;
                V axe=(Pose(t,.05f,0)-Pose(t,0,0)).normalized;
                V cote=V.Cross(axe,V.up).normalized,haut=V.Cross(cote,axe);
                f.Ball(p,Vector3.one*(taille*.74f),Fil,Or,8);
                for(int k=0;k<5;k++){
                    float a=1.257f*k+.5f*j;
                    V v=cote*Cos(a)+haut*Sin(a);
                    f.Ball(p+v*taille,V.one*taille*.586f,Lin,Or,7);
                }
                f.Ball(p+axe*taille*.58f,V.one*taille*.588f,0x46d5cf,Or,8);
            }
        }
        Volute(f,801,6,V.right,P(147,92,33),P(180,99,22),P(191,62,31),P(175,39,38),P(161,43,42),P(161,59,48));
    }
    static void Chignon(Forme f){
        // Les plis du chignon tournent autour d'un noyau asymétrique.
        // Le même patron définit les mèches relevées et le ruban qui les serre.
        V pivot=P(12,187,-96);
        var axe=Quaternion.Euler(-16,-7,9);
        V AuNoeud(float x,float y,float z)=>pivot+axe*P(x,y,z);
        V Torsade(float u,float t){
            float a=2*PI*u+2.22f*t+.25f*Sin(PI*t);
            float b=PI*(t-.5f),s=Sin(b),c=Max(.00001f,Cos(b));
            float pli=2*PI*(11*u+.105f*Sin(6*PI*u+2.8f*t));
            float arc=1+.053f*Sin(3*a-.85f)+.032f*Sin(5*a+3*t)
                        -.083f*Pow(.5f+.5f*Cos(pli),3f)+.01f*Sin(pli*3);
            float r=Pow(c,.76f)*arc;
            return AuNoeud(112*r*Sin(a)-7*s,73*s+5*r*Cos(2*a)+4*r*Sin(pli),81*r*Cos(a));
        }
        f.Modeler(132,29,Torsade,(u,t)=>T(0xb8421f,.78f+.16f*Sin(22*PI*u)+.15f*t),Cheveux,true);
        f.RepererRacines(132,29);
        // Deux retours de mèches se replient dans le nœud au-dessus de la nuque.
        for(int k=0;k<4;k++){
            var tr=new V[16];
            for(int j=0;j<16;j++){
                float t=j/15f,a=t*3.17f+.8f+k*1.56f;
                float r=.62f+.36f*Sin(PI*t);
                tr[j]=AuNoeud(111*r*Sin(a),-43+76*t+20*Sin(PI*t+k*1.42f),80*r*Cos(a));
            }
            f.PliCuivre(tr,V.up,k%2==0?13:6,2.1f*k,0xb54416,Cheveux,4);
        }
        for(int s=-1;s<=1;s+=2){
            V L(float x,float y,float z)=>P(s*x,y,z);
            f.PliCuivre(new[]{L(88,16,-105),L(129,46,-121),L(117,87,-154),L(82,109,-170),
                L(52,108,-184),L(8,113+9*s,-186),L(-32,127+7*s,-179),L(-58,159,-151),L(-48,184,-115)},
                V.back,20,2.5f*s,0x9c361b,Cheveux,4);
            f.PliCuivre(new[]{L(120,51,-108),L(124,103,-135),L(89,126,-156),L(59,123,-169),
                L(17,110,-188),L(-31,127+10*s,-174),L(-68,168,-151)},
                V.back,8,.81f*s,0x9c361b,Cheveux,4);
        }
        V Satin(float a,float t){
            float c=Cos(a),s=Sin(a);
            float b=1.082f-.059f*Cos(t*PI)+.015f*Sin(a*4);
            return AuNoeud(99*s*b,-45+22*t+11*c+5*s,87*c*b);
        }
        f.Modeler(88,6,(u,t)=>Satin(u*PI*2,t),(u,t)=>T(0xab2333,.82f+.24f*t+.11f*Cos(u*PI*10)),Toile,true);
        for(int bord=0;bord<2;bord++)
            f.BordLisse(88,i=>Satin(i*PI/44,bord)*.001f,.0017f,Fil,Or);
        // Nœud décentré avec deux boucles et un fermoir ovale.
        V attache=Satin(.98f,.53f);
        V q=P(.58f,.1f,-.81f),n=P(.81f,.02f,.58f);
        for(int s=-1;s<=1;s+=2){
            f.Modeler(24,8,(u,t)=>{
                float a=2*PI*u;
                float r=Sin(a)*(8+11*t);
                return attache+s*q*(7+28*t)+V.up*(r+11*t*s)+n*(Cos(a)*7+7+6*t);
            },(u,t)=>T(0xc1203a,.84f+.19f*t),Toile,true);
        }
        f.Ball((attache+n*12)*.001f,V.one*.012f,Fil,Or,14);
        f.Ball((attache+n*19)*.001f,V.one*.007f,0x51bab1,Or,12);
        // Pointe fine au sommet.
        Pencher(f,4.1f,31,P(-58,208,-42),P(-34,240,-52),P(9,265,-85),P(50,263,-132),
            P(74,239,-159),P(56,218,-154));
    }
 }
}
