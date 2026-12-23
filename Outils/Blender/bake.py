"""Bake short-range self-occlusion per rigid part in Blender 5.2. Run in a fresh background process."""
import argparse
import json
import math
import struct
import sys
import time
from pathlib import Path

import bpy
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
from mesh_io import parts, require, verify, sha

p=argparse.ArgumentParser(description=__doc__)
p.add_argument('volume',type=Path)
p.add_argument('sortie',type=Path)
p.add_argument('calcul',choices=['OPTIX','CUDA','METAL','CPU'])
p.add_argument('--samples',type=int,default=96,help='Samples in the AO node')
p.add_argument('--radius',type=float,default=.038,help='Maximum AO distance in the source units')
args=p.parse_args(sys.argv[sys.argv.index('--')+1:])
debut=time.monotonic()
require(bpy.app.background and not bpy.data.filepath, 'Use an empty background process')
require(math.isfinite(args.radius) and args.radius>0 and args.samples>=1,'Invalid baking parameters')
receipt=args.sortie.with_name(args.sortie.name+'.json')
require(not args.sortie.exists() and not receipt.exists(),'Choose new paths')
fingerprint=sha(args.volume)

def lire(path):
    for _,cle,points,tris in parts(path):
        sommets=[Vector(p[:3]) for p in points]
        normales=[Vector(p[3:]).normalized() for p in points]
        faces=[]
        for i,j,k in tris:
            n=(sommets[j]-sommets[i]).cross(sommets[k]-sommets[i])
            if n.length_squared<1e-21:continue
            if n.dot(normales[i]+normales[j]+normales[k])<0:j,k=k,j
            faces.append((i,j,k))
        require(faces,'Completely degenerate part')
        yield cle,sommets,normales,faces

def moteur(scene):
    scene.render.engine='CYCLES'
    scene.cycles.samples=1
    scene.render.bake.target='VERTEX_COLORS'
    scene.render.bake.use_selected_to_active=False
    scene.render.bake.use_clear=True
    if args.calcul=='CPU':
        scene.cycles.device='CPU'
        return 'CPU'
    pref=bpy.context.preferences.addons['cycles'].preferences
    pref.compute_device_type=args.calcul
    pref.refresh_devices()
    gpu=[]
    for d in pref.devices:
        d.use=d.type==args.calcul
        if d.use:gpu.append(d.name)
    if not gpu:raise RuntimeError('Calcul demandé indisponible')
    scene.cycles.device='GPU'
    return ', '.join(gpu)

def relief():
    # Separate the local pieces by more than their bounding diameter and the AO distance.
    sommets=[];normales=[];faces=[];table=[]
    groupes=list(lire(args.volume))
    pas=2*max(max(abs(t) for t in v) for _,pts,_,_ in groupes for v in pts)+2*args.radius
    largeur=max(1,math.ceil(math.sqrt(len(groupes))))
    for i,(cle,pts,ns,tris) in enumerate(groupes):
        base=len(sommets)
        decalage=Vector(((i%largeur)*pas,(i//largeur)*pas,0))
        sommets.extend(tuple(p+decalage) for p in pts)
        normales.extend(tuple(n) for n in ns)
        faces.extend((base+a,base+b,base+c) for a,b,c in tris)
        table.append((cle,base,len(pts)))
    if not table:raise ValueError('Aucune pièce')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    materiel=moteur(scene)
    mesh=bpy.data.meshes.new('Surfaces indépendantes')
    mesh.from_pydata(sommets,[],faces)
    mesh.update()
    mesh.polygons.foreach_set('use_smooth',[True]*len(faces))
    mesh.normals_split_custom_set_from_vertices(normales)
    obj=bpy.data.objects.new('AO',mesh)
    scene.collection.objects.link(obj)
    obj.select_set(True)
    bpy.context.view_layer.objects.active=obj
    tons=mesh.color_attributes.new(name='Replis',type='FLOAT_COLOR',domain='POINT')
    mesh.color_attributes.active_color=tons
    mat=bpy.data.materials.new(name='Occlusion de proximité')
    if not mat.use_nodes:mat.use_nodes=True
    mesh.materials.append(mat)
    graph=mat.node_tree
    graph.nodes.clear()
    ombre=graph.nodes.new('ShaderNodeAmbientOcclusion')
    ombre.samples=args.samples
    ombre.inputs['Distance'].default_value=args.radius
    lumiere=graph.nodes.new('ShaderNodeEmission')
    rendu=graph.nodes.new('ShaderNodeOutputMaterial')
    graph.links.new(ombre.outputs['AO'],lumiere.inputs['Color'])
    graph.links.new(lumiere.outputs[0],rendu.inputs['Surface'])
    print('ATELIER Blender',bpy.app.version_string,args.calcul,materiel,len(table),'pièces',len(sommets),'sommets',len(faces),'faces',flush=True)
    etat=bpy.ops.object.bake(type='EMIT')
    if 'FINISHED' not in etat:raise RuntimeError('Cuisson interrompue')
    a=[0.]*(len(sommets)*4)
    mesh.color_attributes['Replis'].data.foreach_get('color',a)
    valeurs=[min(1.,max(0.,v)) for v in a[::4]]
    moyenne=sum(valeurs)/len(valeurs)
    if max(valeurs)-min(valeurs)<.02:
        print('WARNING: low AO range. Inspect the distance, scale, and surface shape.')
    require(sha(args.volume)==fingerprint,'Geometry changed during baking')
    with args.sortie.open('xb') as f:
        f.write(b'MAO1')
        for cle,base,n in table:
            f.write(struct.pack('<ii',cle,n))
            f.write(bytes(round(v*255) for v in valeurs[base:base+n]))
    print('ATELIER Occlusion terminée',round(time.monotonic()-debut,2),'s, lumière moyenne',round(moyenne,4),'taille',args.sortie.stat().st_size,flush=True)
    result=verify(args.volume,args.sortie)
    require(result['geometry_sha256']==fingerprint,'Geometry changed during validation')
    result.update(blender=bpy.app.version_string,device=args.calcul,samples=ombre.samples,radius=args.radius)
    with receipt.open('x',encoding='utf-8') as fp:
        json.dump(result,fp,indent=2)

relief()
