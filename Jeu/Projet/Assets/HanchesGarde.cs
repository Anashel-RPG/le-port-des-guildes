using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Maelle {
    // Le ceinturon suit le bassin. Les deux pontets prennent la charge des
    // plaques de cuisse et libèrent la charnière centrale pendant la course.
    const int AcierTaille=52,FiletTaille=54;
    static void CeinturonGarde(Forme f){
        f.Loft(0x39222a,Peausserie,48,(-.08f,.236f,.156f,0),(-.052f,.239f,.158f,0),
            (.026f,.204f,.145f,0),(.061f,.176f,.126f,0),(.091f,.162f,.119f,0));
        V Tour(float a,float v,float e){
            float h=Sin(a),p=Cos(a);
            float creux=.047f*Pow(Max(0,p),5);
            return P(h*(.226f-.023f*v+e),.004f+.066f*v-creux,p*(.162f-.016f*v+e));
        }
        void Sangle(float bas,float haut,int c,int m,float dr){
            f.Modeler(64,3,(x,y)=>Tour(2*PI*x,Lerp(bas,haut,y),dr+.002f*Sin(y*PI))*1000,
               (x,y)=>T(c,.79f+.21f*Sin(y*2.4f)),m,true);
        }
        Sangle(0,1,0x79422c,Peausserie,.001f);
        Sangle(.03f,.09f,0xb87239,Peausserie,.003f);
        Sangle(.87f,.96f,0xb77b46,Peausserie,.003f);
        for(int i=0;i<24;i++){
            float a=(i+.5f)*PI/12;
            if(Abs(Sin(a))<.47f&&Cos(a)>0)continue;
            f.Ball(Tour(a,.5f,.005f),.006f*V.one,0xd89136,Or,7);
        }
        for(int s=-1;s<=1;s+=2){
            // Les doubles boucles dorées sont inclinées selon la pente du baudrier.
            V centre=Tour(s*.806f,.53f,.014f);
            f.origin=centre; f.axes=R(0,35*s,12*s);
            f.Bloc(V.zero,P(.062f,.082f,.013f),.004f,0x482225,Peausserie);
            for(int j=-1;j<=1;j+=2){
                f.Bloc(P(j*.032f,0,.009f),P(.009f,.082f,.012f),.003f,0xe4ac59,FiletTaille);
                f.Bloc(P(0,j*.036f,.009f),P(.066f,.010f,.012f),.003f,0xf1bf6f,FiletTaille);
            }
            f.Bloc(P(0,0,.014f),P(.039f,.079f,.008f),.003f,0x75422a,Peausserie);
            f.Rod(P(-.03f*s,0,.021f),P(.008f*s,0,.019f),.004f,.0028f,Fil,FiletTaille,8);
            f.Repere(V.zero);
        }
    }

    // Panneau embouti. La doublure, le chanfrein et le filet doré partagent le
    // même contour, quelle que soit la courbure de la plaque. Unités en mm.
    static void PlaqueTaille(Forme f,System.Func<float,float,V> p, int acier){
        const int n=18;
        f.Modeler(n,10,p,(u,v)=>T(acier,.71f+.29f*SmoothStep(0,1,v*2.8f)),AcierTaille);
        V Avance(float u,float v,float ep){
            V q=p(u,v);
            V axe=V.Cross(p(u+.001f,v)-p(u-.001f,v),p(u,v+.001f)-p(u,v-.001f)).normalized;
            return q+ep*axe;
        }
        f.Modeler(10,5,(u,v)=>Avance(1-u,v,-7),(u,v)=>0x482a29,Peausserie);
        for(int k=0;k<4;k++){
            V Bord(float t,float a,float ep){
                float u=k==0?t:k==1?1-a:k==2?1-t:a;
                float v=k==0?a:k==1?t:k==2?1-a:1-t;
                return Avance(u,v,ep);
            }
            f.Modeler(n,1,(u,v)=>Bord(u,0,-7+7*v),(u,v)=>0x8b562c,FiletTaille);
            f.Modeler(n,4,(u,v)=>Bord(u,v*(k==0?.087f:.052f),.6f+3.3f*Sin(v*PI)),
                (u,v)=>Fondre(0x96552a,0xfed17a,Sin(PI*v)),FiletTaille);
            if(k==0)f.Modeler(n,1,(u,v)=>Bord(u,.113f+.016f*v,.77f),(u,v)=>0xc7914e,FiletTaille);
        }
        foreach(float u in new[]{.095f,.905f})
            f.Ball(.001f*Avance(u,.801f,1),V.one*.0057f,Fil,Or,8);
    }

    void ArmerHanches(){
        MonterCapeGarde();
        for(int i=0;i<2;i++){
            int sens=i*2-1;
            var f=new Forme();
            // Trois lames sur chaque hanche, la plus haute passe par-dessus.
            for(int j=2;j>=0;j--){
                V Coque(float u,float v){
                    float a=sens*1.077f+(u-.5f)*(1.17f-.056f*j);
                    float h=(1-v)*95+j*70;
                    float pente=17*Cos(a)-19*Pow(Abs(2*u-1),1.65f);
                    float bombe=7*Sin(PI*u)+8*(1-v)+j*4.5f;
                    float x=(239+h*.114f+bombe)*Sin(a);
                    float z=(167+bombe+3*j)*Cos(a);
                    return P(x-183*sens,-h+pente-4,z-65);
                }
                PlaqueTaille(f,Coque,j==1?0x3e4050:0x464c5c);
            }
            pans[i]=f.Finish("Tassettes "+(i+1),ceinture,mat,P(.183f*sens,.003f,.065f));
        }
        var avantTaille=new Forme();
        // Arête centrale dans le prolongement de la carène du plastron.
        V Pointe(float u,float v){
            float a=2*u-1;
            float b=Abs(a);
            return P((72+33*v)*a,-242+249*v+46*b-12*v*b,
                20+20*(1-b)-27*a*a+16*Sin(PI*v)-11*v);
        }
        PlaqueTaille(avantTaille,Pointe,0x4a5061);
        avantTaille.Modeler(4,10,(u,v)=>{
            V p=Pointe(.5f+(u-.5f)*(.048f+.029f*v),v);
            p.z+=1.3f+3*Sin(u*PI);
            return p;
        },(u,v)=>0xe1ab56,FiletTaille);
        rabat=avantTaille.Finish("Braconnière",ceinture,mat,P(0,-.041f,.148f));
    }

    void AnimerHanches(float avance,float a,float t){
        for(int i=0;i<2;i++){
            float signe=i*2-1;
            float cuissard=DeltaAngle(0,cuisse[i].localEulerAngles.x);
            float levee=Clamp(cuissard*.79f,-65,24);
            pans[i].localRotation=R(levee-2, -3*signe*mix*Cos(a),
                                      signe*(2+mix*6+.089f*Abs(levee)));
        }
        rabat.localRotation=R(-Max(3,avance*.91f+mix*8)+.58f*Sin(2*t),-4*mix*Cos(a),2.3f*mix*Sin(a));
    }
 }
}
