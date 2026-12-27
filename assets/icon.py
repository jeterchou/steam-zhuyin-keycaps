"""Generate the original keycap mark as a multi-resolution Windows icon."""
import struct, math
from pathlib import Path

def draw(n):
    def inside(x,y,t,b):
        return math.hypot(max(abs(x-32)-19,0),max(abs(y-(t+b)/2)-(b-t)/2+9,0)) <= 9
    def shade(x,y):
        if not inside(x,y,3,61): return (0,0,0,0)
        if not inside(x,y,3,54): return (139,73,14,255)
        if not inside(x,y,6,51) or math.hypot(x-49,y-15)<3.6: return (219,244,62,255)
        # ㄅ, drawn as a continuous stroke.
        line=[(24,15),(20,26),(43,26),(41,40),(34,40)]
        for (a,b),(c,d) in zip(line,line[1:]):
            u,v=c-a,d-b
            t=min(1,max(0,((x-a)*u+(y-b)*v)/(u*u+v*v)))
            if math.hypot(x-a-u*t,y-b-v*t)<3.25:return (246,255,246,255)
        return (77,43,12,255)
    buf=bytearray()
    for j in reversed(range(n)):
        for i in range(n):
            p=[shade((i+a)*64/n,(j+b)*64/n) for a in (.25,.75) for b in (.25,.75)]
            opaque=[v for v in p if v[3]]
            buf.extend([sum(c)//len(opaque) for c in zip(*opaque)][:3]+[255*len(opaque)//4] if opaque else [0]*4)
    return struct.pack('<IIIHHIIIIII',40,n,n*2,1,32,0,len(buf),0,0,0,0)+buf+bytes(4*((n+31)//32)*n)
sizes=[16,24,32,48,64,128]
header=struct.pack('<HHH',0,1,len(sizes))
body=b''
for size in sizes:
    chunk=draw(size)
    header+=struct.pack('<BBBBHHII',size,size,0,0,1,32,len(chunk),6+16*len(sizes)+len(body))
    body+=chunk
Path(__file__).with_name('keycap.ico').write_bytes(header+body)
