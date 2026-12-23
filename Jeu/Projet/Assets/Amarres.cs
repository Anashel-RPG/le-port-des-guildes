using UnityEngine;
using V=UnityEngine.Vector3;
using static Port.Forme;
namespace Port {
 internal sealed partial class Rade {
    Material fut;
    GameObject tonneauModele;
    void Fut(V p,float hauteur,float cap){
        if(!fut){
            tonneauModele=Resources.Load<GameObject>("Tonneau");
            fut=new Material(Resources.Load<Shader>("Tonnellerie"));
            fut.SetTexture("_Chene",Resources.Load<Texture2D>("Douelles"));
            fut.SetTexture("_Gravure",Resources.Load<Texture2D>("Gravure"));
            fut.SetTexture("_Fer",Resources.Load<Texture2D>("Cerclage"));
        }
        var modele=Object.Instantiate(tonneauModele,port);
        modele.name="Fût des amarres";
        modele.transform.localScale=V.one*hauteur;
        modele.transform.localPosition=p;
        modele.transform.localRotation=R(0,cap,0);
        var mr=modele.GetComponentInChildren<MeshRenderer>();
        mr.sharedMaterial=fut;
        var mesh=mr.GetComponent<MeshFilter>().sharedMesh;
        if(!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Tangent)||
            Mathf.Abs(mr.bounds.size.y-hauteur)>.02f||Mathf.Abs(mr.bounds.min.y-p.y)>.01f)
            throw new System.InvalidOperationException("Échelle, appui ou tangentes du tonneau");
    }
 }
}
