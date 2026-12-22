import struct, zlib

def write_png(path, w, h, rgba):
    # rgba bytes length w*h*4
    def chunk(t, d):
        c = struct.pack('>I', len(d)) + t + d
        return c + struct.pack('>I', zlib.crc32(t + d) & 0xffffffff)
    raw = bytearray()
    stride = w*4
    for y in range(h):
        raw.append(0); raw += rgba[y*stride:(y+1)*stride]
    png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 6, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(bytes(raw), 9)) + chunk(b'IEND', b'')
    open(path, 'wb').write(png)

def read_png(path):
    data=open(path,'rb').read(); assert data[:8]==b'\x89PNG\r\n\x1a\n'
    i=8; idat=b''; w=h=0
    while i<len(data):
        ln=struct.unpack('>I',data[i:i+4])[0]; t=data[i+4:i+8]; d=data[i+8:i+8+ln]; i+=12+ln
        if t==b'IHDR': w,h,bd,ct,_,_,_=struct.unpack('>IIBBBBB',d); assert bd==8 and ct==6, (bd,ct)
        elif t==b'IDAT': idat+=d
    raw=zlib.decompress(idat); stride=w*4; out=bytearray(); prev=bytearray(stride); p=0
    for y in range(h):
        f=raw[p]; p+=1; row=bytearray(raw[p:p+stride]); p+=stride
        if f==1:
            for x in range(4,stride): row[x]=(row[x]+row[x-4])&255
        elif f==2:
            for x in range(stride): row[x]=(row[x]+prev[x])&255
        elif f==3:
            for x in range(stride): row[x]=(row[x]+(((row[x-4] if x>=4 else 0)+prev[x])>>1))&255
        elif f==4:
            for x in range(stride):
                a=row[x-4] if x>=4 else 0; b=prev[x]; c=prev[x-4] if x>=4 else 0
                pa=abs(b-c); pb=abs(a-c); pc=abs(a+b-2*c)
                pr=a if (pa<=pb and pa<=pc) else (b if pb<=pc else c)
                row[x]=(row[x]+pr)&255
        out+=row; prev=row
    return w,h,bytes(out)

def crop_rgba(rgba, w, h, x, y, cw, ch):
    out=bytearray()
    for yy in range(y, y+ch):
        out += rgba[(yy*w+x)*4:(yy*w+x+cw)*4]
    return bytes(out)

def scale_nearest(rgba, w, h, s):
    out=bytearray()
    for y in range(h):
        row=bytearray()
        for x in range(w):
            px=rgba[(y*w+x)*4:(y*w+x+1)*4]
            row += px*s
        for _ in range(s): out += row
    return bytes(out)
