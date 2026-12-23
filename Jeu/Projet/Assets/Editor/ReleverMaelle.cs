using UnityEngine;
using System;
using System.IO;
namespace Port {
    public static class ReleverMaelle {
        public static void Exporter()=>Relever(false);
        public static void ExporterGarde(){Relever(true);Relever(false);}
        static void Relever(bool garde){
            if(!Application.isBatchMode)throw new InvalidOperationException();
            string sortie=Environment.GetEnvironmentVariable("ATELIER_SORTIE")??Path.GetFullPath(Path.Combine(Application.dataPath,"../../Sorties"));
            Directory.CreateDirectory(sortie);
            string cible=Path.Combine(sortie,garde?"Garde.bin":"Maelle.bin");
            if(File.Exists(cible))throw new IOException("Choisir un nouveau dossier de sortie");
            PortTest.Geometrie(cible,garde);
            Debug.Log("Export des pièces de Maëlle terminé");
        }
    }
}

