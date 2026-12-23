using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;

namespace Port {
 internal sealed partial class Forme {
    // Sur chaque pétale, le bord se relève et le milieu se creuse.
    public void Rosette(V coeur,V n,float r,int teinte,int compte,float depart,bool fine){
        n.Normalize();
        V u=V.Cross(n,Abs(n.y)>.91f?V.forward:V.up).normalized;
        V v=V.Cross(n,u);
        int tours=fine?4:3,large=fine?6:4;
        for(int k=0;k<compte;k++){
            float angle=depart+k*(PI*2/compte);
            V d=u*Cos(angle)+v*Sin(angle),tr=V.Cross(n,d);
            float longueur=r*(.976f+.082f*Sin(angle*3.1f+depart));
            int fond=pts.Count;
            for(int h=0;h<=tours;h++){
                float t=h/(float)tours;
                for(int j=0;j<=large;j++){
                    float w=2f*j/large-1f;
                    float dist=.075f+t*(.91f-.131f*Pow(Abs(w),3));
                    float pan=(.111f+.309f*Sin(2.642f*t))*(5.48f/compte);
                    float pli=.046f*w*w+.107f*t+.126f*t*t+.059f*t*Sin(4*angle);
                    V p=coeur+(dist*d+w*pan*tr+pli*n)*longueur;
                    V normal=(n-.33f*tr*w-.171f*t*d).normalized;
                    int nuance=T(teinte,.861f+.191f*t+.045f*w+.034f*Sin(angle));
                    Add(p,normal,nuance,0,.742f+.258f*Min(1,t*2));
                }
            }
            for(int h=0;h<tours;h++)for(int j=0;j<large;j++){
                int a=fond+h*(large+1)+j,b=a+large+1;
                I(a,b,b+1);I(a,b+1,a+1);
            }
        }
        V pollen=coeur+n*(.135f*r);
        Ball(pollen,V.one*(.236f*r),0xffac24,0,fine?10:6);
        if(fine)for(int j=0;j<10;j++){
            V d=u*Cos(j*PI*.2f)+v*Sin(j*PI*.2f);
            Ball(pollen+r*(.172f*d+.131f*n),V.one*(.059f*r),0xffdb62,0,5);
        }
    }
 }
 internal sealed partial class Rade {
    void Brin(Forme f,V basePlante,V pointe,float l,int couleur){
        V axe=pointe-basePlante;
        V normale=(V.up-axe.normalized*.28f).normalized;
        V aile=V.Cross(V.up,axe).normalized;
        V milieu=basePlante+axe*.477f+l*.943f*V.up;
        V epaule=V.Lerp(milieu,pointe,.498f)+V.up*l*.18f;
        for(int s=-1;s<=1;s+=2){
            V w=aile*l*s;
            V creux=milieu+w-V.up*l*.31f,v=epaule+.661f*w-V.up*l*.231f;
            int t=T(couleur,s==1?1.132f:.855f);
            V n=(normale+aile*(.46f*s)).normalized;
            f.Tri(basePlante,milieu,creux,T(t,.865f),Feuille,n);
            f.Face(milieu,epaule,v,creux,t,Feuille,n);
            f.Tri(epaule,v,pointe,T(t,1.16f),Feuille,n);
        }
    }
    void Jardinet(Forme f,V pied,float s,float phase){
        // Le haut du seuil s'arrête à x = ±0,4815. Les fleurs des joints
        // latéraux s'ouvrent sur la marche inférieure, devant les jambages.
        if(pied.y>.2f)pied.x=.383f;
        if(pied.y>.10f&&pied.y<.2f){
            pied.z=Max(pied.z,.798f+.113f*s);
        }
        int[] verts={0x748d2f,0x6c9231,0x91ad35,0x4c7625,0x415f23};
        for(int i=0;i<19;i++){
            float a=phase+i*2.39996f;
            V d=P(Sin(a),0,Cos(a));
            float h=.065f+.034f*Sin(i*.88f);
            V bout=pied+(d*(.163f-h*.847f)+V.up*h)*s;
            Brin(f,pied+d*(.018f*s),bout,(.008f+.013f*Abs(Sin(a)))*s,verts[i%5]);
        }
        for(int j=0;j<5;j++){
            float a=phase+2.39f*j;
            V d=P(Sin(a),0,Cos(a));
            V q=pied+s*(V.up*(.118f+.044f*Cos(2.09f*j))+.066f*d);
            V centre=V.Lerp(pied,q,.619f)-s*.021f*d;
            f.Rod(pied,centre,.0028f*s,.0023f*s,0x557827,Feuille,4,false);
            f.Rod(centre,q,.0023f*s,.0015f*s,0x799633,Feuille,4,false);
            f.Rosette(q,(V.forward+.42f*V.up+.519f*d).normalized,(.012f+.004f*Sin(j))*s,0xfffae7,5,a,false);
        }
    }
    void PanierFleuri(Forme f,V terre){
        V[] coudes=new V[6],tetes=new V[6];
        int tiges=0;
        void Pied(float x,float y,float z,int couleur,float rayon,float angle){
            V haut=terre+P(x,y,z),milieu=terre+P(.376f*x,.629f*y,.582f*z);
            coudes[tiges]=milieu;
            tetes[tiges++]=haut;
            f.Rod(terre,milieu,.0058f,.0043f,0x416a24,Feuille,6,false);
            f.Rod(milieu,haut,.0043f,.0032f,0x68903b,Feuille,6,false);
            V n=P(.745f,.82f+.28f*Cos(angle),.491f+.49f*Sin(angle));
            f.Rosette(haut,n,rayon,couleur,angle>3.7f?6:5,angle,true);
            Brin(f,milieu,haut+P(.027f,-.082f,.108f),.039f,0x83a934);
            Brin(f,milieu,haut+P(.073f,-.106f,-.097f),.048f,0x5b8b29);
        }
        Pied(-.126f,.372f,.038f,0xfff3db,.061f,4.5f);
        Pied(-.122f,.321f,.151f,0xffc627,.058f,.027f);
        Pied(-.117f,.427f,.225f,0xee5241,.057f,2.86f);
        Pied(-.105f,.303f,.287f,0xfc4f3d,.061f,2.289f);
        Pied(-.097f,.329f,.399f,0xb864e5,.061f,1.739f);
        Pied(-.086f,.351f,-.082f,0xf87d2e,.053f,.887f);
        for(int j=0;j<37;j++){
            float a=j*2.39996f;
            V debut=terre+P(.069f*Cos(a),.19f+.126f*Sin(a*3),.139f+.154f*Sin(a));
            // Pétiole sur la tige la plus proche, sans déplacer la pointe de la feuille.
            V attache=terre;
            float distance=float.PositiveInfinity;
            for(int i=0;i<tiges;i++){
                V bas=debut.y<coudes[i].y?terre:coudes[i];
                V haut=debut.y<coudes[i].y?coudes[i]:tetes[i];
                V q=V.Lerp(bas,haut,InverseLerp(bas.y,haut.y,debut.y-.028f));
                float d=(q-debut).sqrMagnitude;
                if(d<distance){distance=d;attache=q;}
            }
            f.Rod(attache,debut,.0036f,.0023f,0x547823,Feuille,4,false);
            Brin(f,debut,debut+P(.109f*Cos(a),.054f*Sin(a*3),.118f*Sin(a)),.042f,j%2==1?0x92ac36:0x4b751f);
        }
    }
 }
}
