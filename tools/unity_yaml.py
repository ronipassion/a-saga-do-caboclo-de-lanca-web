import re, os, yaml

def parse_unity_yaml(path):
    text=open(path,encoding='utf-8',errors='replace').read()
    docs=[]
    # split on --- !u!<class> &<id> [stripped]
    parts=re.split(r'^--- !u!(\d+) &(-?\d+)( stripped)?\s*$', text, flags=re.M)
    # parts: [pre, class, id, stripped, body, class, id, stripped, body...]
    for i in range(1,len(parts)-3,4):
        cls=int(parts[i]); fid=int(parts[i+1]); body=parts[i+3]
        try:
            data=yaml.load(body,Loader=getattr(yaml,"CSafeLoader",yaml.SafeLoader))
        except Exception as e:
            data={"_parse_error":str(e),"_raw":body[:2000]}
        docs.append({"class":cls,"fileID":fid,"data":data})
    return docs

def guid_map(assets_root):
    m={}
    for root,dirs,files in os.walk(assets_root):
        for f in files:
            if f.endswith('.meta'):
                p=os.path.join(root,f)
                try:
                    t=open(p,encoding='utf-8',errors='ignore').read(2000)
                except: continue
                mm=re.search(r'^guid:\s*([0-9a-f]{32})',t,re.M)
                if mm:
                    asset=p[:-5]
                    m[mm.group(1)]=os.path.relpath(asset,assets_root)
    return m
