import sys, os, shutil
sys.path.insert(0, os.path.dirname(__file__))
import studio, deploy, preview, host, appliance, aws
from html.parser import HTMLParser
VOID = {"meta","link","img","input","br","hr","source","area","base","col","embed","param","track","wbr"}
class Check(HTMLParser):
    def __init__(s): super().__init__(convert_charrefs=True); s.stack=[]; s.err=[]
    def handle_starttag(s,t,a):
        if t not in VOID: s.stack.append((t,s.getpos()))
    def handle_startendtag(s,t,a):
        if t not in VOID and t not in ("path","circle","rect","ellipse","use"): s.err.append(("selfclose",t,s.getpos()))
    def handle_endtag(s,t):
        if t in VOID: return
        if not s.stack: s.err.append(("extra",t,s.getpos())); return
        if s.stack[-1][0]!=t: s.err.append(("mismatch",t,s.stack[-1],s.getpos())); 
        # pop to matching
        for i in range(len(s.stack)-1,-1,-1):
            if s.stack[i][0]==t: del s.stack[i:]; break
repo='../web-studio'; cv='/home/claude/canvas/project'
os.makedirs(repo, exist_ok=True)
for mod,name in [(studio,'Studio'),(deploy,'Deploy'),(preview,'Preview'),(host,'Host'),(appliance,'Appliance'),(aws,'Aws')]:
    for fonts,path in [('repo',f'{repo}/{name}.dc.html'),('blob',f'{cv}/hb{name}.dc.html')]:
        h=mod.build(fonts)
        if fonts=='repo': h=h.replace('web app builder','web app builder').replace('web app','web app')
        c=Check(); c.feed(h)
        if c.err or c.stack: print(name,'ERR',c.err[:5],c.stack[:5])
        open(path,'w',encoding='utf-8').write(h)
    print(name, len(h))
os.makedirs(repo+'/fonts',exist_ok=True)
for f in os.listdir('../redesign/fonts'):
    shutil.copy('../redesign/fonts/'+f, repo+'/fonts/'+f)
