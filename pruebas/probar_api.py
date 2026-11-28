import argparse
import getpass
import json
import os
import urllib.request
import urllib.error
from datetime import datetime

parser = argparse.ArgumentParser(description='Pruebas en una base de desarrollo. Crea registros ficticios; conserva dos órdenes cerradas.')
parser.add_argument('--url', default='http://localhost:5199')
args = parser.parse_args()
admin_clave = os.environ.get('PRUEBA_ADMIN') or getpass.getpass('Clave de admin: ')
tecnico_clave = os.environ.get('PRUEBA_TECNICO') or getpass.getpass('Clave de los técnicos de demostración: ')
contador = 0

def pedir(metodo, ruta, esperado, token=None, dato=None):
    global contador
    headers = {'Content-Type': 'application/json'}
    if token:
        headers['Authorization'] = 'Bearer ' + token
    request = urllib.request.Request(args.url.rstrip('/') + ruta, data=None if dato is None else json.dumps(dato).encode(), headers=headers, method=metodo)
    try:
        with urllib.request.urlopen(request, timeout=30) as response:
            status, body = response.status, response.read()
    except urllib.error.HTTPError as error:
        status, body = error.code, error.read()
    assert status == esperado, f'{metodo} {ruta}: esperado {esperado}, obtenido {status}: {body[:300]}'
    contador += 1
    print(f'OK {contador}: {metodo} {ruta} => {status}', flush=True)
    return json.loads(body) if body else None

pedir('GET', '/api/salud', 200)
pedir('GET', '/api/ordenes', 401)
pedir('POST', '/api/auth/login', 401, dato={'usuario':'admin','clave':'incorrecta'})
a = pedir('POST','/api/auth/login',200,dato={'usuario':'admin','clave':admin_clave})['token']
t = pedir('POST','/api/auth/login',200,dato={'usuario':'tecnico1','clave':tecnico_clave})['token']
t2 = pedir('POST','/api/auth/login',200,dato={'usuario':'tecnico2','clave':tecnico_clave})['token']
propias = pedir('GET','/api/ordenes',200,t)
ajenas = pedir('GET','/api/ordenes',200,t2)
assert propias and ajenas and not ({x['id'] for x in propias} & {x['id'] for x in ajenas})
pedir('GET',f"/api/ordenes/{ajenas[0]['id']}",404,t)
filtradas = pedir('GET','/api/ordenes?tecnicoId=999&usuario_id=999',200,t)
assert {x['id'] for x in filtradas} == {x['id'] for x in propias}
pedir('GET','/api/clientes',403,t)
pedir('POST','/api/ordenes',403,t,{'equipoId':1,'tecnicoId':1,'falla':'Prueba sin permiso'})
pedir('GET','/api/ordenes',401,a[:-8]+'INVALIDO')
tecnicos = pedir('GET','/api/usuarios/tecnicos',200,a)
assert all('claveHash' not in x for x in tecnicos)
tecnico_id = propias[0]['tecnicoId']
pedir('POST','/api/clientes',400,a,{'nombre':'A','telefono':'12'})
cliente = pedir('POST','/api/clientes',201,a,{'nombre':'Prueba temporal','telefono':'8441112233'})
cid = cliente['id']
pedir('PUT',f'/api/clientes/{cid}',200,a,{'nombre':'Prueba editada','telefono':'8441112244'})
equipo = pedir('POST','/api/equipos',201,a,{'clienteId':cid,'tipo':'Laptop','marca':'Prueba','modelo':'A1','serie':'TEST'})
eid = equipo['id']
pedir('PUT',f'/api/equipos/{eid}',200,a,{'clienteId':cid,'tipo':'Laptop','marca':'Prueba','modelo':'A2','serie':'TEST'})
pedir('DELETE',f'/api/clientes/{cid}',409,a)
base = {'equipoId':eid,'tecnicoId':tecnico_id,'falla':'No enciende al conectar corriente.'}
orden = pedir('POST','/api/ordenes',201,a,base)
oid = orden['id']
pedir('DELETE',f'/api/equipos/{eid}',409,a)
base['version'] = orden['version']; base['falla'] = 'No enciende aun con otro cargador.'
orden = pedir('PUT',f'/api/ordenes/{oid}',200,a,base)
pedir('PUT',f'/api/ordenes/{oid}',409,a,base)
avance = {'estado':2,'diagnostico':'','solucion':'','motivoCancelacion':'','version':orden['version']}
pedir('PUT',f'/api/ordenes/{oid}/avance',409,t,avance)
avance['estado'] = 1
orden = pedir('PUT',f'/api/ordenes/{oid}/avance',200,t,avance)
pedir('DELETE',f'/api/ordenes/{oid}?version={orden["version"]}',409,a)
avance['version'] = orden['version']; avance['estado'] = 2
pedir('PUT',f'/api/ordenes/{oid}/avance',409,t,avance)
avance['diagnostico'] = 'Conector de corriente dañado.'; avance['solucion'] = 'Se reemplazó el conector y se probó.'
orden = pedir('PUT',f'/api/ordenes/{oid}/avance',200,t,avance)
avance['version'] = orden['version']; avance['estado'] = 1
pedir('PUT',f'/api/ordenes/{oid}/avance',409,t,avance)
segunda = pedir('POST','/api/ordenes',201,a,base)
avance = {'estado':3,'diagnostico':'','solucion':'','motivoCancelacion':'Motivo válido para cancelar.','version':segunda['version']}
pedir('PUT',f'/api/ordenes/{segunda["id"]}/avance',403,t,avance)
avance['motivoCancelacion'] = 'corto'
pedir('PUT',f'/api/ordenes/{segunda["id"]}/avance',409,a,avance)
avance['motivoCancelacion'] = 'El cliente no autorizó la reparación.'
pedir('PUT',f'/api/ordenes/{segunda["id"]}/avance',200,a,avance)
tercera = pedir('POST','/api/ordenes',201,a,base)
pedir('DELETE',f'/api/ordenes/{tercera["id"]}?version=0',409,a)
pedir('DELETE',f'/api/ordenes/{tercera["id"]}?version={tercera["version"]}',204,a)
pedir('GET',f'/api/ordenes/{tercera["id"]}',404,a)
limpio = pedir('POST','/api/clientes',201,a,{'nombre':'Cliente para borrar','telefono':'8441112255'})
equipo_limpio = pedir('POST','/api/equipos',201,a,{'clienteId':limpio['id'],'tipo':'Celular','marca':'Prueba','modelo':'B','serie':''})
pedir('DELETE',f'/api/equipos/{equipo_limpio["id"]}',204,a)
pedir('DELETE',f'/api/clientes/{limpio["id"]}',204,a)
print(f'Pruebas terminadas: {contador} respuestas HTTP verificadas, más aislamiento y ausencia de hashes.')
