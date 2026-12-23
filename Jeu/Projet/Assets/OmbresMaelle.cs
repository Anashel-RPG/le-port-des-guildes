using UnityEngine;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
namespace Port {
 // Chaque pièce rigide a son propre espace. La bouche, les sangles et les coutures
 // gardent leur relief quand Maëlle pivote. Les ombres mobiles restent dans Unity.
 internal sealed class OmbresMaelle {
    public readonly Material tissu;
    readonly BinaryWriter sortie;
    readonly byte[] valeurs;
    int debut;
    public int pieces {get;private set;}
    public int appliquees {get;private set;}
    public OmbresMaelle(Material secours,BinaryWriter export=null,bool garde=false){
        sortie=export;
        if(sortie!=null){tissu=secours;sortie.Write(0x314c414d);return;}
        var source=Resources.Load<Shader>("Habit");
        tissu=source&&source.isSupported?new Material(source):secours;
        var asset=Resources.Load<TextAsset>(garde?"ReplisGarde":"Replis");
        if(asset!=null)valeurs=asset.bytes;
        debut=Entier(0)==0x314f414d?4:-1;
    }
    int Entier(int n)=>valeurs!=null&&n>=0&&n<=valeurs.Length-4?
        System.BitConverter.ToInt32(valeurs,n):-1;
    public void Relief(string nom,List<V> positions,List<V> normales,List<int> faces,List<Vector2> uv){
        int n=positions.Count;
        int cle=pieces++;
        unchecked{
            foreach(char c in nom)cle=cle*31+c;
            // Le même ordre de sommets et de triangles est requis sur Mac et Windows.
            foreach(int i in faces)cle=cle*31+i;
        }
        if(sortie!=null){
            sortie.Write(cle); sortie.Write(n); sortie.Write(faces.Count);
            for(int i=0;i<n;i++){
                V v=positions[i],a=normales[i];
                sortie.Write(v.x);sortie.Write(v.y);sortie.Write(v.z);
                sortie.Write(a.x);sortie.Write(a.y);sortie.Write(a.z);
            }
            foreach(int i in faces)sortie.Write(i);
            Debug.Log($"Relief {pieces} {nom} {n} sommets");
            return;
        }
        if(debut<0)return;
        if(Entier(debut)!=cle || Entier(debut+4)!=n || debut+8+n>valeurs.Length){
            Debug.LogWarning("Refaire les ombres de Maëlle à partir de "+nom);
            debut=-1;return;
        }
        debut+=8;
        for(int i=0;i<n;i++){
            Vector2 u=uv[i];u.y*=valeurs[debut++]/255f;uv[i]=u;
        }
        appliquees++;
    }
 }
 internal sealed partial class Forme {
    public Transform Finish(string nom,Transform parent,OmbresMaelle mat,V at=default,bool shadow=true){
        if(coupes!=null)while(coupes.Count<pts.Count)coupes.Add(Vector2.zero);
        mat.Relief(nom,pts,norm,ids,uv);
        return Finish(nom,parent,mat.tissu,at,shadow);
    }
 }
 internal sealed partial class Maelle {
    public bool ReliefPret=>mat.appliquees>0&&mat.pieces==mat.appliquees;
    public int Pieces=>mat.pieces;
    public bool HabitPret=>mat.tissu.shader.name=="Port/Habit";
#if UNITY_EDITOR
    public void EtudierOmbres(bool actives)=>mat.tissu.SetFloat("_ReliefLocal",actives?1f:0f);
#endif
    public void Teindre(Color c)=>mat.tissu.SetColor("_Teinte",c);
 }
#if UNITY_EDITOR
 public sealed partial class PortTest {
    public static void Geometrie(string chemin,bool garde=false){
        var support=new GameObject("Étude de Maëlle");
        try{
            using(var fichier=new BinaryWriter(File.Create(chemin)))
                new Maelle(support.transform,null,fichier,garde);
        }finally{Object.DestroyImmediate(support);}
    }
 }
#endif
}

