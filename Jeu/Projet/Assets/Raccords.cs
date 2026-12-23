using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Forme {
    // Les anneaux successifs partagent leurs sommets, y compris dans les coudes.
    public void TubeMarche(System.Func<float,V> ligne,V axe,int pas,int faces,
                           float rayon,int teinte,int mat,bool boucle=false){
        int debut=pts.Count;
        int anneaux=boucle?pas:pas+1;
        for(int i=0;i<anneaux;i++){
            float t=(float)i/pas;
            V centre=ligne(t);
            float avant=boucle?(i+pas-1)%pas:Max(0,i-1);
            float apres=boucle?(i+1)%pas:Min(pas,i+1);
            V tangente=(ligne(apres/pas)-ligne(avant/pas)).normalized;
            V u=V.Cross(tangente,axe).normalized,v=V.Cross(tangente,u);
            for(int k=0;k<faces;k++){
                float angle=2*PI*k/faces;
                V normale=u*Cos(angle)+v*Sin(angle);
                Add(centre+normale*rayon,normale,teinte,mat);
            }
        }
        for(int i=0;i<pas;i++)for(int k=0;k<faces;k++){
            int a=debut+i*faces,b=debut+((i+1)%anneaux)*faces,j=(k+1)%faces;
            I(a+k,a+j,b+k);I(a+j,b+j,b+k);
        }
    }
    public void Marteau(V centre,float rayon,float section,int teinte){
        const int m=48,n=12;
        int index=pts.Count;
        for(int j=0;j<m;j++){
            float a=j*2*PI/m;
            V d=P(Cos(a),Sin(a),0);
            float r=rayon+.00062f*Sin(7*a);
            for(int k=0;k<n;k++){
                float t=k*2*PI/n;
                V direction=d*Cos(t)+V.forward*Sin(t);
                int c=T(teinte,.971f+.046f*Sin(3*a+5*t));
                Add(centre+d*r+section*direction,direction,c,Or,.911f+.089f*Sin(t));
            }
        }
        for(int j=0;j<m;j++)for(int k=0;k<n;k++){
            int a=index+j*n,b=index+((j+1)%m)*n,l=(k+1)%n;
            I(a+k,b+k,a+l);I(a+l,b+k,b+l);
        }
    }
 }
 internal sealed partial class Rade {
    // La face, le chanfrein et le retour partagent le même contour irrégulier.
    // Taille exprimée dans le repère local de la boutique, en mètres.
    void PierreUse(Forme f,V p,V s,float taille,int ton,float phase){
        float x=.5f*s.x,y=.5f*s.y,z=.5f*s.z;
        float b=Min(taille,.411f*Min(x,y));
        float ab=b*(1.11f+.275f*Cos(phase)),bc=b*(.94f+.32f*Sin(phase+1));
        float cd=b*(.815f+.19f*Cos(2*phase)),da=b*(1.15f-.236f*Sin(phase+2));
        float a=.15f+Cos(phase)*.51f;
        V[] bord={P(-x+ab,-y,0),P(a*x,-y,0),P(x-bc,-y,0),P(x,-y+bc,0),
                  P(x,y*a,0),P(x,y-cd,0),P(x-cd,y,0),P(-a*x,y,0),
                  P(-x+da,y,0),P(-x,y-da,0),P(-x,-a*y,0),P(-x,-y+ab,0)};
        int n=bord.Length;
        V[] face=new V[n],flanc=new V[n],arriere=new V[n];
        V milieu=p+V.forward*(z+.001f);
        for(int i=0;i<n;i++){
            float k=phase*4.7f+1.8f*i;
            V q=bord[i]+b*.117f*P(Sin(k),Cos(k),0);
            V usure=P(q.x/x,q.y/y,0)*b*(.37f+.179f*Cos(7*k));
            face[i]=p+q-usure+V.forward*(z+.094f*b*Sin(k*.73f));
            flanc[i]=p+q+V.forward*(z-b*(.44f+.24f*Cos(k)));
            arriere[i]=p+q-V.forward*z;
        }
        for(int i=0;i<n;i++){
            int j=(i+1)%n;
            V lateral=V.Cross(bord[j]-bord[i],V.forward).normalized;
            V v=(lateral*.738f+V.forward).normalized;
            int c=T(ton,1+.018f*Cos(phase+4*i));
            f.Tri(milieu,face[i],face[j],c,Calcaire,(V.forward+.031f*lateral).normalized);
            f.Face(face[j],face[i],flanc[i],flanc[j],T(c,1.014f+.082f*lateral.y),Calcaire,v);
            f.Face(flanc[i],arriere[i],arriere[j],flanc[j],T(c,.96f),Calcaire,lateral);
            f.Tri(p-V.forward*z,arriere[j],arriere[i],c,Calcaire,V.back);
        }
    }
    // Des débris et quelques feuilles prennent racine dans le lit du joint.
    void JointVivant(Forme f,V p,float phase,float largeur){
        for(int k=0;k<17;k++){
            float a=phase+7.36f*k,t=.5f+.5f*Sin(a*2);
            float r=.008f+.011f*t;
            V q=p+P(largeur*Sin(a*5.12f),.002f*Sin(a),.007f*Cos(a));
            f.Ball(q,P(r,.003f+.004f*t,.013f),k%4==0?0x889239:0x61702b,Feuille,5);
            if(k%3==0)Brin(f,q,q+P(.034f*Sin(a),.023f*t,.027f+.015f*t),.011f,k%2==0?0x637926:0x88952f);
        }
    }
    void Montant(Forme f,int sens){
        float x=sens*1.57f;
        // Le pied de pierre monte à 25,4 cm. Le tenon et la selle rejoignent le chevron.
        f.Bloc(P(x,1.366f,.48f),P(.102f,2.248f,.118f),.009f,0xaa6739,27);
        f.Bloc(P(x,2.469f,.48f),P(.118f,.064f,.153f),.007f,0x8a4928,28);
        f.Bloc(P(x,.992f,.484f),P(.117f,.184f,.134f),.008f,0xc58851,28);
        for(int i=-1;i<=1;i+=2)
            f.Bloc(P(x,.992f+.093f*i,.484f),P(.109f,.009f,.126f),.003f,0x67341f,28);
        // Les trois spires suivent les plats et les coins de la section chanfreinée.
        // Le haut du cordage reste sous la jambe de force.
        for(int k=0;k<3;k++)for(int r=0;r<3;r++){
            V Tour(float t){
                float a=2*PI*t,phase=9*a+r*(2*PI/3)+k*2.43f;
                float dx=Cos(a),dz=Sin(a);
                float rayon=Min(.0617f/Max(.0001f,Abs(dx)),.0697f/Max(.0001f,Abs(dz)));
                rayon=Min(rayon,.1169f/(Abs(dx)+Abs(dz)));
                float b=.0051f*Cos(phase);
                float h=1.732f+.024f*k+.0051f*Sin(phase)+.002f*Cos(a);
                return P(x+(rayon+b)*dx,h,.48f+(rayon+b)*dz);
            }
            f.TubeMarche(Tour,V.up,72,6,.0077f,r==0?0xf7d385:r==1?0xc98c4d:0xe7b768,Toile,true);
        }
    }
 }
}
