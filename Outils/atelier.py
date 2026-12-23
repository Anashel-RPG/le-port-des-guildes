"""Contrôles du projet local. Python 3.10 ou ultérieur, bibliothèque standard."""
from pathlib import Path
import argparse
import datetime
import json
import os
import subprocess
import sys
import tempfile

ROOT=Path(__file__).resolve().parents[1]
PROJECT=ROOT/'Jeu/Projet'
UNITY_VERSION='6000.7.1f1'

def binary(given, candidates, name):
    files=[Path(given).expanduser()] if given else candidates
    for f in files:
        if f.is_file():
            return f.resolve()
    raise ValueError('Indiquer le chemin de l’exécutable avec --'+name)

def unity_path(opt):
    hub=Path(os.getenv('ProgramFiles','C:/Program Files'))/'Unity/Hub/Editor'
    return binary(opt.unity,[Path('/Applications/Unity/Hub/Editor')/UNITY_VERSION/'Unity.app/Contents/MacOS/Unity',hub/UNITY_VERSION/'Editor/Unity.exe'],'unity')

def blender_path(opt):
    win=Path(os.getenv('ProgramFiles','C:/Program Files'))/'Blender Foundation'
    files=[Path('/Applications/Blender.app/Contents/MacOS/Blender'),win/'Blender 5.2/blender.exe']
    return binary(opt.blender,files,'blender')

def project_check():
    for path in ['Assets/Depart/Quai.unity','Assets/MonJeu/Atelier.unity','Assets/MonJeu/ProfilAtelier.cs','Assets/Resources/Replis.bytes','Assets/Resources/ReplisGarde.bytes','Packages/packages-lock.json','ProjectSettings/InputManager.asset']:
        if not (PROJECT/path).is_file():raise ValueError('Fichier absent '+path)
    text=(PROJECT/'ProjectSettings/ProjectVersion.txt').read_text(encoding='utf-8')
    if 'm_EditorVersion: '+UNITY_VERSION not in text.splitlines():raise ValueError('Vérifier la version de Unity')
    for asset in (PROJECT/'Assets').rglob('*'):
        if not asset.name.startswith('.') and asset.suffix!='.meta' and not Path(str(asset)+'.meta').is_file():
            raise ValueError('Identifiant manquant pour '+asset.name)
    print('Sources présentes · Unity '+UNITY_VERSION)

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('action',choices=['sources','verifier','broche','ombres'])
    p.add_argument('--unity',help='Exécutable Unity, version '+UNITY_VERSION)
    p.add_argument('--blender',help='Exécutable Blender 5.2')
    p.add_argument('--echantillons',type=int,default=96)
    args=p.parse_args()
    project_check()
    if args.action=='sources':return
    unity=unity_path(args)
    if (PROJECT/'Temp/UnityLockfile').exists():
        raise ValueError('Fermer le projet dans l’éditeur avant l’essai dans ce dossier.')
    if args.action=='ombres':
        if args.echantillons<1:raise ValueError('Indiquer un nombre positif')
        blender=blender_path(args)
    dest=ROOT/'Atelier/Essais'
    dest.mkdir(exist_ok=True,parents=True)
    trial=Path(tempfile.mkdtemp(prefix=datetime.datetime.now().strftime('%Y%m%d-%H%M%S-')+args.action+'-',dir=dest))
    print('Résultats dans',trial,flush=True)
    method={'verifier':'Port.AtelierPort.Verifier','broche':'Port.PortTest.PhotoDeControle','ombres':'Port.ReleverMaelle.ExporterGarde'}[args.action]
    flags=['-nographics'] if args.action!='broche' else (['-force-metal'] if sys.platform=='darwin' else [])
    log=trial/'unity.log'
    cmd=[str(unity),'-batchmode',*flags,'-quit','-projectPath',str(PROJECT),'-executeMethod',method,'-logFile',str(log)]
    env=os.environ.copy()
    env['ATELIER_SORTIE']=str(trial)
    subprocess.run(cmd,check=True,env=env)
    text=log.read_text(encoding='utf-8',errors='replace')
    for term in ['Shader error','error CS','Refaire les ombres de Maëlle','NullReferenceException','MissingReferenceException']:
        if term in text:raise ValueError('Vérifier '+log.name+' • '+term)
    if args.action=='verifier':
        if 'ATELIER OK' not in text:raise ValueError('Contrôle incomplet')
        for line in text.splitlines():
            if line.startswith('ATELIER '):print(line)
    elif args.action=='broche':
        result=[]
        for key in ['temoin','variante']:
            path=trial/(key+'.jpg')
            if path.stat().st_size<4096:raise ValueError('Image vide')
            result.append(json.loads((trial/(key+'.json')).read_text(encoding='utf-8')))
        for k in ['version','champVertical','largeur','hauteur','position','rotation','graine','pose']:
            if result[0][k]!=result[1][k]:raise ValueError('Cadrage incompatible • '+k)
        print('Deux captures de même cadrage. Comparer les épaules et les runes avec la broche.')
    else:
        helper=ROOT/'Outils/Blender'
        for part,asset in [('Garde','ReplisGarde'),('Maelle','Replis')]:
            source=trial/(part+'.bin')
            target=trial/(asset+'.bytes')
            cmd=[str(blender),'-b','--factory-startup','--disable-autoexec','--python-exit-code','7','-P',str(helper/'bake.py'),'--',str(source),str(target),'CPU','--samples',str(args.echantillons)]
            with (trial/(part+'.log')).open('wb') as stream:
                subprocess.run(cmd,check=True,stdout=stream,stderr=subprocess.STDOUT)
            with (trial/(part+'.controle.json')).open('wb') as stream:
                subprocess.run([sys.executable,'-B',str(helper/'mesh_io.py'),str(source),str(target),'--receipt',str(target)+'.json'],check=True,stdout=stream)
            print(asset+' • correspondance confirmée',flush=True)
        print('Résultats prêts à comparer. Les ombres du jeu sont intactes.')
if __name__=='__main__':
    try:main()
    except (OSError,ValueError,subprocess.CalledProcessError) as ex:
        print('Contrôle interrompu •',ex,file=sys.stderr)
        sys.exit(1)
