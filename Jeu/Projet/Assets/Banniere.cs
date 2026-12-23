using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    Material velours;
    void AnimerDevantures(float t,float pluie){
        if(velours)velours.SetFloat("_Vent",t*1.79f+.47f*pluie);
    }

    // La lisière et les cordons font partie du tissu animé. Leur profondeur
    // reste exprimée dans le repère local de la bannière.
    void Tenture(V centre,V echelle,float angle){
        if(!velours)velours=new Material(Resources.Load<Shader>("Banniere"));
        // La tringle transversale de Primeurs est déjà dans le FBX.
        // Laisser dégagés les deux fers de retour et la sablière à 3,04 m.
        if(Abs(angle-90f)<.01f){
            echelle=P(.9f,1.11f,.34f);
        }
        var tissu=new Forme();
        const int nx=68,ny=62;
        V Fil(int i,int j){
            float u=i/(float)nx-.5f;
            return P(u,-(1.725f-.68f*Abs(u))*j/ny,0);
        }
        for(int i=0;i<nx;i++){
            for(int j=0;j<ny;j++)
                tissu.Face(Fil(i,j),Fil(i+1,j),Fil(i+1,j+1),Fil(i,j+1),Blanc,Toile,V.back);
            V a=Fil(i,ny),b=Fil(i+1,ny);
            tissu.Rod(a,b,.006f,.006f,0xcb7c31,Or,6,false);
            V haut=(a+b)*.5f;
            float torsion=Sin(19.3f*i);
            V noeud=haut+P(.0015f*torsion,-.022f,.002f*Sin(i*9.1f));
            V bas=haut+P(.0022f*Sin(i*7.12f),-.099f-.009f*Cos(i*2.29f),.006f*torsion);
            tissu.Rod(haut,noeud,.0066f,.006f,0xe39836,Or,7,false);
            tissu.Rod(V.Lerp(haut,noeud,.6f),noeud,.0071f,.0071f,0xffcf63,Or,7,false);
            for(int s=-1;s<=1;s+=2){
                V fin=bas+P(.0032f*s,s*.003f*torsion,.0016f*s);
                V depart=noeud+V.right*(.0029f*s);
                V mi=V.Lerp(depart,fin,.5f);
                int laine=s<0?0xf5b752:0xc68635;
                tissu.Rod(depart,mi,.0035f,.0033f,laine,Or,5,false);
                tissu.Rod(mi,fin,.0033f,.0028f,laine,Or,5);
            }
        }
        Transform drap=tissu.Finish("Guilde • drap à franges",port,velours,centre);
        drap.localRotation=R(0,-angle);
        drap.localScale=echelle;
        drap.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(P(0,-.91f,0),P(1.43f,2.08f,1.18f));
    }
    void Banniere(Forme ferrure,float z,float h,float largeur,float angle){
        // Le montant de Devanture est à 1,892 m du centre de la travée.
        // Le bras rejoint la douille, dans l'axe du montant.
        float montant=z-2.04f+1.892f;
        V axe=R(0,-angle)*V.right;
        V douille=P(-5.015f,h+.123f,montant);
        V centre=douille+axe*(largeur*.5f+.173f)-V.up*.123f;
        // La pointe, frange comprise, descend de 1,84 hauteur de coupe.
        float coupe=Min(largeur,(h-2.807f)/1.84f);
        Tenture(centre,P(largeur,coupe,largeur*.79f),angle);
        ferrure.Repere(V.zero);
        const int fer=0x363042,bronze=0xa36529,laiton=0xf1b855;
        V tige=centre+V.up*.123f;
        // Face du montant à -6,65 + 0,553 + 0,098.
        V ancre=P(-5.999f,tige.y,montant);
        ferrure.Bloc(ancre+P(.024f,-.333f,0),P(.052f,.884f,.164f),.011f,fer,Or);
        V appui=ancre+V.right*.045f;
        ferrure.Bar(appui,douille,.119f,fer,Or);
        ferrure.Bar(appui-V.up*.651f,douille-P(.093f,.033f,0),.083f,fer,Or);
        for(int j=0;j<3;j++){
            ferrure.Ball(ancre+P(.053f,-.146f-.29f*j,0),P(.022f,.033f,.033f),bronze,Or,10);
            for(int s=-1;s<=1;s+=2)
                ferrure.Ball(ancre+P(.147f+.298f*j,0,.059f*s),P(.024f,.024f,.014f),fer,Or,9);
        }
        ferrure.Band(douille,.081f,.147f,fer,Or,12);
        ferrure.Band(douille+V.up*.076f,.056f,.018f,laiton,Or,10);
        ferrure.Repere(tige,-angle);
        float demi=largeur*.5f;
        ferrure.Rod(V.left*(demi+.173f),V.right*(demi+.15f),.057f,.057f,fer,Or,16);
        for(int s=-1;s<=1;s+=2){
            V bout=V.right*(demi+.061f)*s;
            V sens=V.right*s;
            ferrure.Rod(bout-.06f*sens,bout+.051f*sens,.075f,.075f,bronze,Or,10);
            for(int j=-1;j<=1;j+=2){
                V p=bout+.055f*j*sens;
                ferrure.Rod(p-.012f*sens,p+.012f*sens,.085f,.085f,laiton,Or,14);
            }
            for(int j=0;j<8;j++){
                V d=R(j*45)*V.up;
                V p=bout+.075f*d;
                ferrure.Bar(p-.041f*sens,p+.018f*(V.Cross(d,sens)+d),.015f,laiton,Or);
                ferrure.Bar(p+.041f*sens,p+.018f*(V.Cross(d,sens)+d),.015f,Miel,Or);
            }
            if(s<0)continue;
            ferrure.Rod(bout+.075f*sens,bout+.097f*sens,.062f,.068f,fer,Or,12);
            ferrure.Ball(bout+.143f*sens,P(.083f,.069f,.069f),Miel,Or,14);
        }
        // Brides doublées et rivets sur les deux faces de la traverse.
        for(int i=-3;i<=3;i++){
            V q=V.right*(i*.145f*largeur);
            ferrure.Rod(q-V.right*.047f,q+V.right*.047f,.069f,.069f,0xa51e30,Toile,16);
            for(int s=-1;s<=1;s+=2){
                V bord=q+V.right*(s*.045f);
                ferrure.Rod(bord-.004f*V.right,bord+.004f*V.right,.071f,.071f,bronze,Or,14);
                V haut=q+V.forward*(.059f*s),bas=q+P(0,-.175f,.009f*s);
                ferrure.Bar(haut,bas,.094f,0xa51e30,Toile,.022f);
                for(int j=-1;j<=1;j+=2){
                    V decalage=P(.041f*j,0,.012f*s);
                    ferrure.Rod(haut+decalage,bas+decalage,.003f,.003f,0xe89445,Toile,5,false);
                }
                V rivet=bas+P(0,.03f,.019f*s);
                ferrure.Rod(q-V.up*.145f,rivet,.013f,.013f,bronze,Or,8,false);
                ferrure.Ball(rivet,P(.032f,.032f,.014f),bronze,Or,12);
                ferrure.Ball(rivet+V.forward*(.009f*s),P(.023f,.023f,.015f),laiton,Or,12);
            }
        }
        ferrure.Repere(V.zero);
    }
 }
}

