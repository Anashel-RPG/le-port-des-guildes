#if PORT_ESSAI
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace Port {
 internal sealed partial class Rade {
    internal int fruitsSurBois,fruitsEmpiles;
    internal V SuivreSterne(int i)=>oiseaux[i].position;
    internal bool VerifierVol(out string preuve){
        // Le bout d'aile est à moins de 56 cm de l'origine, même déplié.
        const float aile=.61f;
        var air=new Bounds[trajets.Length];
        int erreurs=0,candidats=0,verifies=0;
        for(int g=0;g<air.Length;g++){
            var v=trajets[g];
            air[g]=new Bounds(v.centre,2*v.rayons);
            air[g].Expand(2*aile);
            if(Min(v.rayons.x,v.rayons.z)*Sin(Phase(1)/2)<=aile)erreurs++;
            for(int k=0;k<g;k++)if(air[k].Intersects(air[g]))erreurs++;
        }
        foreach(var mf in port.GetComponentsInChildren<MeshFilter>()){
            var tr=mf.transform;
            bool oiseau=false;
            foreach(var o in oiseaux)if(tr.IsChildOf(o)){oiseau=true;break;}
            if(oiseau)continue;
            var rendu=mf.GetComponent<Renderer>();
            if(!rendu||!rendu.enabled)continue;
            // Marge pour les voiles, la houle, les feuillages et les franges animées.
            var bloc=rendu.bounds;bloc.Expand(1.24f);
            bool proche=false;
            foreach(var b in air)if(b.Intersects(bloc))proche=true;
            if(!proche)continue;
            candidats++;
            var m=mf.sharedMesh;
            if(!m.isReadable){Debug.LogError("Vol, maillage non lu "+tr.name);erreurs++;continue;}
            var xyz=m.vertices;var tri=m.triangles;var matrice=tr.localToWorldMatrix;
            for(int i=0;i<xyz.Length;i++)xyz[i]=matrice.MultiplyPoint3x4(xyz[i]);
            for(int j=0;j<tri.Length;j+=3){
                var a=xyz[tri[j]];var b=xyz[tri[j+1]];var c=xyz[tri[j+2]];
                Bounds piece=new Bounds(a,V.zero);piece.Encapsulate(b);piece.Encapsulate(c);
                piece.Expand(1.24f);
                verifies++;
                for(int g=0;g<air.Length;g++)if(air[g].Intersects(piece)){
                    if(erreurs++<6)Debug.LogError("Vol "+g+" touche "+tr.name+" près de "+piece.center);
                }
            }
        }
        var positions=new V[oiseaux.Length];float mini=100;
        int dedans=0;
        for(int n=0;n<=3000;n++){
            for(int i=0;i<positions.Length;i++){
                var p=positions[i]=PositionSterne(i,n*.02f);
                if(!air[Groupe(i)].Contains(p))erreurs++;
                if(p.x>=-6.65f&&p.x<=-6.14f&&p.y>=3.13f&&p.y<=5.39f&&Abs(p.z-8.7f)<=2.17f)dedans++;
                for(int j=0;j<i;j++)mini=Min(mini,V.Distance(p,positions[j]));
            }
        }
        preuve=$"{positions.Length*3001} positions en 60 s, maison {dedans}, écart min {mini:F2} m, {candidats} maillages proches, {verifies} triangles, alertes {erreurs}";
        return erreurs==0&&dedans==0&&mini>2*aile;
    }
 }
}
#endif
