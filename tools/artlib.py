import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pngutil import write_png, read_png, crop_rgba, scale_nearest

class Canvas:
    def __init__(self, w, h, rgba=None):
        self.w=w; self.h=h
        self.px=bytearray(rgba if rgba is not None else bytes(w*h*4))
    def get(self,x,y):
        if 0<=x<self.w and 0<=y<self.h:
            return tuple(self.px[(y*self.w+x)*4:(y*self.w+x)*4+4])
        return (0,0,0,0)
    def set(self,x,y,col):
        if 0<=x<self.w and 0<=y<self.h:
            if len(col)==3: col=(*col,255)
            self.px[(y*self.w+x)*4:(y*self.w+x)*4+4]=bytes(col)
    def blit(self, other, ox=0, oy=0):
        for y in range(other.h):
            for x in range(other.w):
                p=other.get(x,y)
                if p[3]>0: self.set(x+ox,y+oy,p)
    def rgba(self): return bytes(self.px)
    def save_png(self,path,scale=4,bg=None):
        rgba=self.rgba()
        if bg is not None:
            b=bytearray(rgba)
            for i in range(0,len(b),4):
                if b[i+3]==0: b[i:i+4]=bytes((*bg,255))
            rgba=bytes(b)
        write_png(path,self.w*scale,self.h*scale,scale_nearest(rgba,self.w,self.h,scale))

def nearest_resize(rgba,w,h,nw,nh):
    out=bytearray()
    for y in range(nh):
        sy=min(h-1,y*h//nh)
        for x in range(nw):
            sx=min(w-1,x*w//nw)
            out+=rgba[(sy*w+sx)*4:(sy*w+sx)*4+4]
    return bytes(out)

def leaf(canvas, cx, cy, length, width, angle_deg, pal, vein=True, curl=0.0):
    """Draw a pointed leaf centered near stem (cx,cy), extending along angle. pal: dict outline, dark, base, light, hi, vein"""
    a=math.radians(angle_deg); ca,sa=math.cos(a),math.sin(a)
    # bounding box
    R=int(length+width+2)
    pts={}
    for y in range(int(cy)-R,int(cy)+R+1):
        for x in range(int(cx)-R,int(cx)+R+1):
            dx=x-cx; dy=y-cy
            u=dx*ca+dy*sa; v=-dx*sa+dy*ca
            if u < -0.5 or u > length: continue
            t=u/length
            # width profile: teardrop, max around 45%
            prof=math.sin(math.pi*min(1,max(0,t))**0.85)
            prof=max(prof, 0.0)
            # curve leaf slightly
            vv=v - curl*math.sin(math.pi*t)*length
            half=width*prof
            if abs(vv) <= half:
                pts[(x,y)]=(u,vv,t,half)
    # outline: any pixel not in pts adjacent (4-neigh) to pts
    def inside(x,y): return (x,y) in pts
    for (x,y) in list(pts.keys()):
        for nx,ny in ((x-1,y),(x+1,y),(x,y-1),(x,y+1)):
            if not inside(nx,ny):
                canvas.set(nx,ny,pal['outline'])
    for (x,y),(u,vv,t,half) in pts.items():
        # color bands
        edge=min(half-abs(vv), 2.0)
        if half-abs(vv) < 0.8 and half>1.2:
            col=pal['dark']
        elif vv < 0:  # one side
            if vv < -half*0.45: col=pal['hi']
            elif vv < -half*0.1: col=pal['light']
            else: col=pal['base']
        else:
            if vv > half*0.45: col=pal['dark']
            elif vv > half*0.15: col=pal['base']
            else: col=pal['light']
        # vein: center line from 15% to 85% length
        if vein and abs(vv + curl*0 + 0) < 0.7 and 0.12*length < u < 0.85*length and int(u)%3!=2:
            col=pal['vein']
        canvas.set(x,y,col)

def curl(canvas, pts, pal, thick=1):
    # draw polyline pixels
    for i in range(len(pts)-1):
        x0,y0=pts[i]; x1,y1=pts[i+1]
        steps=max(abs(x1-x0),abs(y1-y0),1)
        for s in range(steps+1):
            x=round(x0+(x1-x0)*s/steps); y=round(y0+(y1-y0)*s/steps)
            canvas.set(x,y,pal['outline'])
            for dx,dy in ((1,0),(0,1)):
                canvas.set(x+dx,y+dy,pal['outline'])
    for i in range(len(pts)-1):
        x0,y0=pts[i]; x1,y1=pts[i+1]
        steps=max(abs(x1-x0),abs(y1-y0),1)
        for s in range(steps+1):
            x=round(x0+(x1-x0)*s/steps); y=round(y0+(y1-y0)*s/steps)
            canvas.set(x,y,pal['base'])
            if thick>1: canvas.set(x+1,y,pal['light'])
