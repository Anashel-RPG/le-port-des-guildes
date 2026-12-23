using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
namespace Port {
 internal sealed partial class Forme {
    // Un piment entier sur une courbe continue, avec calice et pointe recourbée.
    public void PimentCourbe(V p,V dir,float phase,int couleur,int mat){
        float h=.142f+.023f*Sin(phase);
        V cote=V.Cross(V.up,dir);
        V Courbe(float t)=>p-h*t*V.up+dir*(.084f*t-.058f*t*t*t)+cote*.022f*t*Sin(phase*4);
        V Corps(float t,float a){
            float r=.021f*Pow(Max(.0001f,1-t),.73f)*(.49f+.75f*SmoothStep(0,1,Min(1,9*t)));
            float cannelure=1+.11f*Cos(3*a+phase)+.062f*Cos(4*a+phase*3);
            return Courbe(t)+r*cannelure*(dir*Sin(a)+cote*Cos(a));
        }
        int fond=pts.Count;
        const int n=12,m=9;
        for(int j=0;j<=m;j++){
            float t=j/(float)m;
            for(int k=0;k<n;k++){
                float a=k*2*PI/n;
                V tangente=(Corps(t,a+.09f)-Corps(t,a-.09f)).normalized;
                V axe=(Corps(t+.009f,a)-Corps(t-.009f,a)).normalized;
                V normale=V.Cross(tangente,axe).normalized;
                if(V.Dot(normale,Corps(t,a)-Courbe(t))<0)normale=-normale;
                Add(Corps(t,a),normale,T(couleur,.81f+.115f*Cos(2*a)+.11f*t),mat,.73f+.27f*Min(1,5*t));
            }
        }
        for(int j=0;j<m;j++)for(int k=0;k<n;k++){
            int a=fond+j*n+k,b=fond+j*n+(k+1)%n;
            I(a,b,a+n);I(b,b+n,a+n);
        }
        Ball(p,P(.015f,.011f,.015f),0x627728,Feuille,7);
    }
    // Pendant la construction, garder le relief de la première couche de fruits.
    // On pose chaque fruit à sa hauteur de contact après l'avoir tourné.
    const int pasLit=128;
    float[] dessus;
    V planche;
    public void Cageot(V table){
        if(dessus==null)dessus=new float[pasLit*pasLit];
        System.Array.Clear(dessus,0,dessus.Length);
        planche=origin+axes*table;
    }
    float Caler(int debut,int triangles,bool etage){
        float bas=pts[debut].y;
        for(int i=debut+1;i<pts.Count;i++)bas=Min(bas,pts[i].y);
        float decal=planche.y-bas;
        // Projection verticale sur un carré de 80 cm, échantillonné tous les 6,25 mm.
        V Grille(int j){
            V p=pts[ids[j]]-planche;
            return P(p.x*160+64,p.y,p.z*160+64);
        }
        for(int j=triangles;j<ids.Count;j+=3){
            V a=Grille(j),b=Grille(j+1),c=Grille(j+2);
            V u=b-a,v=c-a;
            float aire=u.x*v.z-u.z*v.x;
            if(Abs(aire)<1e-6f)continue;
            int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(pasLit-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
            int z0=Max(0,CeilToInt(Min(a.z,Min(b.z,c.z)))),z1=Min(pasLit-1,FloorToInt(Max(a.z,Max(b.z,c.z))));
            for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++){
                float s=((x-a.x)*v.z-(z-a.z)*v.x)/aire;
                float t=((z-a.z)*u.x-(x-a.x)*u.z)/aire;
                if(s<0||t<0||s+t>1)continue;
                int index=z*pasLit+x;
                float h=a.y+s*u.y+t*v.y;
                if(etage)decal=Max(decal,dessus[index]-h);
                else dessus[index]=Max(dessus[index],h+decal);
            }
        }
#if PORT_ESSAI
        if(etage&&bas+decal-planche.y<.025f)throw new System.Exception("Fruit sans appui dans la pile");
        if(etage)fruitsHauts++;else fruitsBas++;
#endif
        for(int i=debut;i<pts.Count;i++)pts[i]+=V.up*decal;
        return decal;
    }
#if PORT_ESSAI
    internal int fruitsBas,fruitsHauts;
#endif
    // Un unique maillage pour les cageots. La courbe de chaque fruit donne aussi ses normales.
    public void Fruit(V p,int type,int couleur,float s,float phase,bool detail,bool etage=false){
        bool tomate=type==23,poire=type==24;
        float largeur=(tomate?.088f:poire?.076f:type==26?.072f:.081f)*s;
        float hauteur=(tomate?.077f:poire?.103f:.08f)*s;
        float lobes=Cos(phase)>.12f?6:5;
        Q tour=R((tomate?29:6)+13*Cos(phase*3),12*Sin(phase),23*Sin(phase));
        V Profil(float a,float b){
            float h=Sin(b),w=Cos(b);
            float r=w;
            if(tomate){
                float cote=Cos(lobes*a+phase);
                r*=1+.05f*h+.057f*cote*(1+.6f*h)+.032f*Sin(a*2+phase*.5f);
                h-=(.301f-.173f*cote*w)*Exp(-w*w*11)*Max(0,h);
                h+=.069f*Exp(-w*w*17)*Max(0,-h);
            }else if(poire){
                r*=.956f-.36f*h+.044f*Cos(3*a+phase);
                h+=.131f*Max(0,h)*Max(0,h);
            }else r*=1+.023f*Sin(3*a-1.3f*b+phase);
            return P(r*Sin(a)*largeur,h*hauteur,r*Cos(a)*largeur);
        }
        int n=tomate?detail?30:16:detail?18:10;
        int m=tomate?detail?15:9:detail?10:8;
        int fond=pts.Count;
        for(int j=0;j<=m;j++){
            float b=PI*(j/(float)m-.5f);
            for(int k=0;k<n;k++){
                float a=k*2*PI/n;
                V q=Profil(a,b),normal;
                if(j==0||j==m)normal=V.up*(j==0?-1:1);
                else{
                    V da=Profil(a+.024f,b)-Profil(a-.024f,b);
                    V db=Profil(a,b+.024f)-Profil(a,b-.024f);
                    normal=V.Cross(da*100,db*100).normalized;
                }
                float h=Sin(b),d=Cos(lobes*a+phase);
                float nuance=.913f+.104f*h+.053f*d+.035f*Sin(3*a+phase);
                float lobe=tomate?.058f*d*Max(0,h):0;
                float ombre=1-(tomate?.426f:.241f)*SmoothStep(0,1,(h-.768f)*4.31f);
                int ton=T(couleur,nuance+lobe);
                if(tomate)ton+=256*RoundToInt((11+7*Cos(a*3-phase))*(.5f+.5f*h));
                Add(p+tour*q,tour*normal,ton,type,ombre*(.62f+.38f*SmoothStep(0,1,(h+.64f)*.893f)));
            }
        }
        int surface=ids.Count;
        for(int j=0;j<m;j++)for(int k=0;k<n;k++){
            int a=fond+j*n+k,b=fond+j*n+(k+1)%n;
            if(j!=0)I(a,b,a+n);
            if(j+1!=m)I(b,b+n,a+n);
        }
        p+=V.up*Caler(fond,surface,etage);
        V tige=p+tour*P(0,hauteur*(tomate?.734f:poire?1.11f:.951f),0);
        V haut=tige+tour*P(.008f*Sin(phase),poire?.037f:tomate?.031f:.019f,.006f);
        Rod(tige-tour*V.up*.009f,haut,.0063f,.0041f,tomate?0x50721e:0x503420,tomate?Feuille:Bois,6);
        if(!tomate&&Cos(phase)<-.27f)return;
        int feuilles=tomate?6:1;
        for(int i=0;i<feuilles;i++){
            float a=phase+i*2*PI/feuilles;
            V d=tour*P(Sin(a),0,Cos(a)),u=tour*V.up;
            V bord=tour*P(Cos(a),0,-Sin(a))*(tomate?.011f:.015f);
            V baseF=tomate?tige:haut-u*.013f;
            V pointe=baseF+d*(tomate?.048f+.009f*Sin(i+phase):.059f)+u*(tomate?.019f+.013f*Cos(i*3+phase):.012f);
            V centre=V.Lerp(baseF,pointe,.43f)+u*.011f;
            int ton=T(tomate?0x6f9427:0x569031,1+.15f*Cos(i+phase));
            V dos=centre+u*.0038f;
            Tri(baseF,centre-bord,dos,T(ton,.69f),Feuille,(u+d*.23f).normalized);
            Tri(centre-bord,pointe,dos,ton,Feuille,(u+d*.35f).normalized);
            Tri(dos,pointe,centre+bord,T(ton,1.19f),Feuille,(u+bord*26).normalized);
            Tri(baseF,dos,centre+bord,ton,Feuille,(u+bord*23).normalized);
        }
    }
 }
}
