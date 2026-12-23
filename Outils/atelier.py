"""Checks of the local project. Python 3.10 or later, standard library."""
from pathlib import Path
import argparse
import datetime
import json
import os
import shutil
import subprocess
import sys
import tempfile
import time

ROOT=Path(__file__).resolve().parents[1]
PROJECT=ROOT/'Jeu/Projet'
UNITY_VERSION='6000.7.1f1'

def binary(given, candidates, name):
    files=[Path(given).expanduser()] if given else candidates
    for f in files:
        if f.is_file():
            return f.resolve()
    raise ValueError('Give the path of the executable with --'+name)

def unity_path(opt):
    hub=Path(os.getenv('ProgramFiles','C:/Program Files'))/'Unity/Hub/Editor'
    return binary(opt.unity,[Path('/Applications/Unity/Hub/Editor')/UNITY_VERSION/'Unity.app/Contents/MacOS/Unity',hub/UNITY_VERSION/'Editor/Unity.exe'],'unity')

def blender_path(opt):
    win=Path(os.getenv('ProgramFiles','C:/Program Files'))/'Blender Foundation'
    files=[Path('/Applications/Blender.app/Contents/MacOS/Blender'),win/'Blender 5.2/blender.exe']
    return binary(opt.blender,files,'blender')

def project_check():
    for path in ['Assets/Depart/Quai.unity','Assets/MonJeu/Atelier.unity','Assets/MonJeu/ProfilAtelier.cs','Assets/Resources/Replis.bytes','Assets/Resources/ReplisGarde.bytes','Packages/packages-lock.json','ProjectSettings/InputManager.asset']:
        if not (PROJECT/path).is_file():raise ValueError('Missing file '+path)
    text=(PROJECT/'ProjectSettings/ProjectVersion.txt').read_text(encoding='utf-8')
    if 'm_EditorVersion: '+UNITY_VERSION not in text.splitlines():raise ValueError('Check the Unity version')
    for asset in (PROJECT/'Assets').rglob('*'):
        if not asset.name.startswith('.') and asset.suffix!='.meta' and not Path(str(asset)+'.meta').is_file():
            raise ValueError('Missing identifier for '+asset.name)
    print('Sources present · Unity '+UNITY_VERSION)

def construire(args,unity):
    """Build a playable copy in the background. The project settings come back as they were."""
    mac=args.pour=='mac'
    scene=args.scene.replace('\\','/')
    if not (PROJECT/scene).is_file():raise ValueError('Scene not found: '+scene)
    if any(c in args.nom for c in '/\\:*?"<>|'):raise ValueError('Choose a game name without / \\ : * ? " < > |')
    dest=ROOT/'Jeu/Sorties'/(datetime.datetime.now().strftime('%Y%m%d-%H%M%S-')+args.pour)/args.nom
    dest.mkdir(parents=True)
    game=dest/(args.nom+('.app' if mac else '.exe'))
    log=dest.parent/'unity.log'
    settings=[PROJECT/'ProjectSettings'/n for n in ('ProjectSettings.asset','EditorBuildSettings.asset')]
    before=[f.read_bytes() for f in settings]
    env=os.environ.copy()
    env.update(ATELIER_SCENE=scene,ATELIER_JEU=str(game),ATELIER_NOM=args.nom,ATELIER_CIBLE=args.pour)
    print('Building in the background. The first time, Unity also prepares the project. Allow several minutes.',flush=True)
    start=time.time()
    try:
        done=subprocess.run([str(unity),'-batchmode','-nographics','-projectPath',str(PROJECT),'-buildTarget','OSXUniversal' if mac else 'Win64','-executeMethod','Port.Livrer.Jeu','-logFile',str(log)],env=env)
    finally:
        for f,data in zip(settings,before):
            if f.read_bytes()!=data:f.write_bytes(data)
    text=log.read_text(encoding='utf-8',errors='replace') if log.is_file() else ''
    if done.returncode or 'ATELIER JEU OK' not in text or not game.exists():
        raise ValueError('The build did not finish. Read '+str(log))
    for extra in dest.glob('*_DoNotShip'):shutil.rmtree(extra)
    print('Playable copy',game)
    print('Built in',round((time.time()-start)/60,1),'minutes')
    if args.lancer:
        if mac and sys.platform=='darwin':subprocess.run(['open',str(game)],check=True)
        elif not mac and os.name=='nt':subprocess.Popen([str(game)],cwd=dest)
        else:raise ValueError('This copy is for another system. Open it there.')
        print('The game is open.')

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('action',choices=['sources','verifier','broche','ombres','variante','construire'])
    p.add_argument('--unity',help='Unity executable, version '+UNITY_VERSION)
    p.add_argument('--blender',help='Blender 5.2 executable')
    p.add_argument('--echantillons',type=int,default=96)
    p.add_argument('--scene',default='Assets/Depart/Quai.unity',help='Scene to build, from Jeu/Projet')
    p.add_argument('--pour',choices=['mac','windows'],default='mac' if sys.platform=='darwin' else 'windows')
    p.add_argument('--nom',default='The Harbor of the Guilds',help='Name of the game')
    p.add_argument('--lancer',action='store_true',help='Open the game after the build')
    args=p.parse_args()
    project_check()
    if args.action=='sources':return
    unity=unity_path(args)
    if (PROJECT/'Temp/UnityLockfile').exists():
        raise ValueError('Close the project in the editor before testing in this folder.')
    if args.action=='construire':return construire(args,unity)
    if args.action=='ombres':
        if args.echantillons<1:raise ValueError('Give a positive number')
        blender=blender_path(args)
    dest=ROOT/'Atelier/Essais'
    dest.mkdir(exist_ok=True,parents=True)
    trial=Path(tempfile.mkdtemp(prefix=datetime.datetime.now().strftime('%Y%m%d-%H%M%S-')+args.action+'-',dir=dest))
    print('Results in',trial,flush=True)
    method={'variante':'Port.AtelierPort.Variante','verifier':'Port.AtelierPort.Verifier','broche':'Port.PortTest.PhotoDeControle','ombres':'Port.ReleverMaelle.ExporterGarde'}[args.action]
    flags=['-nographics'] if args.action!='broche' else (['-force-metal'] if sys.platform=='darwin' else [])
    log=trial/'unity.log'
    cmd=[str(unity),'-batchmode',*flags,'-quit','-projectPath',str(PROJECT),'-executeMethod',method,'-logFile',str(log)]
    env=os.environ.copy()
    env['ATELIER_SORTIE']=str(trial)
    subprocess.run(cmd,check=True,env=env)
    text=log.read_text(encoding='utf-8',errors='replace')
    for term in ['Shader error','error CS','Refaire les ombres de Maëlle','NullReferenceException','MissingReferenceException']:
        if term in text:raise ValueError('Check '+log.name+' • '+term)
    if args.action=='variante':
        found=[l.split('Variant created in ')[1].strip() for l in text.splitlines() if l.startswith('Variant created in ')]
        if not found:raise ValueError('The variant was not created. Read '+str(log))
        print('Variant created •',found[0])
    elif args.action=='verifier':
        if 'ATELIER OK' not in text:raise ValueError('Incomplete check')
        for line in text.splitlines():
            if line.startswith('ATELIER '):print(line)
    elif args.action=='broche':
        result=[]
        for key in ['temoin','variante']:
            path=trial/(key+'.jpg')
            if path.stat().st_size<4096:raise ValueError('Empty image')
            result.append(json.loads((trial/(key+'.json')).read_text(encoding='utf-8')))
        for k in ['version','champVertical','largeur','hauteur','position','rotation','graine','pose']:
            if result[0][k]!=result[1][k]:raise ValueError('Framing does not match • '+k)
        print('Two screenshots with the same framing. Compare the shoulders and the runes with the brooch.')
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
            print(asset+' • match confirmed',flush=True)
        print('Results ready to compare. The game shadows are intact.')
if __name__=='__main__':
    try:main()
    except (OSError,ValueError,subprocess.CalledProcessError) as ex:
        print('Check stopped •',ex,file=sys.stderr)
        sys.exit(1)
