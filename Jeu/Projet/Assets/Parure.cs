using UnityEngine;
using static UnityEngine.Mathf;
namespace Port {
    // Les émaux suivent le galbe. Les breloques restent des pièces mobiles.
    internal sealed class Parure {
        internal static readonly string[] Rubriques={"Métal","Gemme","Rune","Breloque","Cape"};
        internal static readonly string[][] Noms={
            new[]{"Acier bleui","Argent","Obsidienne","Cuivre"},
            new[]{"Turquoise","Grenat","Améthyste","Émeraude"},
            new[]{"Étoile","Marée","Flamme","Aucune"},
            new[]{"Boussole","Clé","Ancre","Aucune"},
            new[]{"Rouge garance","Bleu paon","Safran"}
        };
        internal static readonly int[] Gemmes={0x12c9ca,0xf13354,0xb276fc,0x43d58b};
        internal const int Nombre=768;
        readonly int[] choix=new int[5];
        internal int this[int i]=>choix[i];
        internal int Code=>choix[0]+4*choix[1]+16*choix[2]+64*choix[3]+256*choix[4];
        internal bool Choisir(int piece,int aspect){
            if((uint)piece>=5||(uint)aspect>=(uint)Noms[piece].Length)return false;
            choix[piece]=aspect;return true;
        }
        internal void Lire(int n){
            if(n<0||n>=Nombre)n=0;
            for(int i=0;i<5;i++){choix[i]=n%4;n/=4;}
        }
    }
    public sealed partial class PortTest {
        readonly Parure parure=new Parure();
        string CleParure=> "AtelierLocal.v1."+gameObject.scene.path+".Vanguard";
        float approcheBijou,zoomBijou,hauteurBijou=1.22f,objectifBijou=1.22f;
        bool aSauver;
        float butOrbite;
        bool cadrerPiece;
#if PORT_ESSAI
        int combinaisonEssai,coiffeEssai;
#endif
        string CleCoiffure=> "AtelierLocal.v1."+gameObject.scene.path+".Coiffure";
        int coupe,nuance;
        bool salon;
        int CodeCoiffure=>coupe+Maelle.Coupes.Length*nuance;
        void LireCoiffure(int code){
            if((uint)code>=Maelle.Coupes.Length*Maelle.Nuances.Length)code=0;
            coupe=code%Maelle.Coupes.Length;
            nuance=code/Maelle.Coupes.Length;
            maelle.Coiffer(coupe,nuance);
        }
        void Coiffure(int action){
            if(etat.Mode!=Vue.Tenue)return;
            if(action==50){
                salon=!salon;
                if(!salon){PleinPied();ViserPiece(205);return;}
                action=51;
            }
            if(!salon)return;
            if(action==51||action==52){
                approcheBijou=0;cibleTenue=1;ViserPiece(action==51?195:2);return;
            }
            if(action==53){PleinPied();return;}
            int precedent=CodeCoiffure;
            if(action==54)coupe=nuance=0;
            else if(action>=55&&action<55+Maelle.Coupes.Length)coupe=action-55;
            else if(action>=60&&action<60+Maelle.Nuances.Length)nuance=action-60;
            else return;
            maelle.Coiffer(coupe,nuance);
            aSauver|=CodeCoiffure!=precedent;
        }
        void ChargerParure(){
#if PORT_ESSAI
            parure.Lire(combinaisonEssai);
            LireCoiffure(coiffeEssai);
#else
            parure.Lire(PlayerPrefs.GetInt(CleParure,0));
            LireCoiffure(PlayerPrefs.GetInt(CleCoiffure,0));
#endif
            etat.RetablirTeinte(parure[4]);
            avantGarde.Personnaliser(parure);
        }
        void SauverParure(){
            if(!aSauver)return;
#if PORT_ESSAI
            combinaisonEssai=parure.Code;coiffeEssai=CodeCoiffure;
#else
            PlayerPrefs.SetInt(CleParure,parure.Code);
            PlayerPrefs.SetInt(CleCoiffure,CodeCoiffure);
            PlayerPrefs.Save();
#endif
            aSauver=false;
        }
        void OnApplicationQuit()=>SauverParure();
        void OnApplicationFocus(bool actif){if(!actif)SauverParure();}
        void PleinPied(){
            approcheBijou=0;cibleTenue=0;
        }
        void ApercuBijou(int piece){
            PleinPied();
            approcheBijou=piece==1||piece==2||piece==3?1:0;
            objectifBijou=piece==3?.864f:piece==1?1.294f:1.205f;
            ViserPiece(piece==4?7:piece==3?164:piece==0?211:193);
        }
        void ViserPiece(float angle){
            butOrbite=corps.eulerAngles.y+angle;
            cadrerPiece=true;
        }
        void Orfevrerie(int bouton){
            if(etat.Mode!=Vue.Tenue||!maelle.garde||salon)return;
            if(bouton==21){PleinPied();ViserPiece(211);return;}
            if(bouton==20){
                parure.Lire(0);ApercuBijou(0);
            }else{
                int piece=(bouton-30)/4;
                if(!parure.Choisir(piece,(bouton-30)%4))return;
                ApercuBijou(piece);
            }
            ChangerCouleur(parure[4]-etat.Teinte);
            maelle.Personnaliser(parure);
            aSauver=true;
        }
        void RaccourcisBijoux(){
            if(Input.GetKeyDown(KeyCode.H))Coiffure(50);
            if(salon){
                if(Input.GetKeyDown(KeyCode.N))Coiffure(52);
                if(Input.GetKeyDown(KeyCode.F))Coiffure(53);
                if(Input.GetKeyDown(KeyCode.Alpha0)||Input.GetKeyDown(KeyCode.Keypad0))Coiffure(54);
                for(int i=0;i<Maelle.Coupes.Length;i++)
                    if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))||
                       Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1+i)))Coiffure(55+i);
                int sens=(Input.GetKeyDown(KeyCode.RightArrow)?1:0)-(Input.GetKeyDown(KeyCode.LeftArrow)?1:0);
                int n=Maelle.Nuances.Length;
                if(sens!=0)Coiffure(60+(nuance+sens+n)%n);
                return;
            }
            if(!maelle.garde)return;
            for(int i=0;i<5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))||
                  Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1+i)))
                Orfevrerie(30+4*i+(parure[i]+1)%Parure.Noms[i].Length);
            if(Input.GetKeyDown(KeyCode.F))Orfevrerie(21);
            if(Input.GetKeyDown(KeyCode.Alpha0)||Input.GetKeyDown(KeyCode.Keypad0))Orfevrerie(20);
        }
    }
}
