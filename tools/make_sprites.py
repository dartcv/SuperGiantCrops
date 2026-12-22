import os, sys, math
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from artlib import *

W,H=80,96
# palettes
GREEN_PUMPKIN={'outline':(28,45,12),'dark':(44,73,20),'base':(64,104,30),'light':(88,142,41),'hi':(129,178,42),'vein':(28,45,12)}
GREEN_MELON={'outline':(0,25,25),'dark':(0,58,20),'base':(12,107,12),'light':(19,160,19),'hi':(47,219,26),'vein':(0,58,20)}
GREEN_CAULI={'outline':(0,0,8),'dark':(41,89,41),'base':(48,107,33),'light':(59,131,31),'hi':(110,167,24),'vein':(34,76,58)}
GREEN_TEAL={'outline':(0,42,60),'dark':(0,80,68),'base':(0,155,134),'light':(0,207,176),'hi':(28,255,226),'vein':(0,80,68)}
GREEN_QI={'outline':(15,45,57),'dark':(18,80,83),'base':(35,114,79),'light':(76,159,74),'hi':(127,200,90),'vein':(15,45,57)}

def base(name):
    return Canvas(W,H,open(os.path.join(HERE, 'base', name + '.rgba'),'rb').read())

def make_cauliflower():
    c=Canvas(W,H)
    # keep the clean vanilla silhouette; the larger 5x5 head and leaves already fill the frame
    c.blit(base('Cauliflower'))
    return c

def make_melon():
    c=Canvas(W,H)
    # wider crown leaves behind base
    leaf(c, 19, 35, 32, 9, -152, GREEN_MELON, curl=0.10)
    leaf(c, 62, 35, 32, 10, -27, GREEN_MELON, curl=-0.10)
    leaf(c, 46, 28, 26, 8, -78, GREEN_MELON, curl=0.05)
    c.blit(base('Melon'))
    return c

def make_pumpkin():
    c=Canvas(W,H)
    # top-right vine leaf behind pumpkin
    leaf(c, 59, 27, 26, 8, -47, GREEN_PUMPKIN, curl=0.12)
    # bottom corner leaves
    leaf(c, 14, 90, 26, 8, 200, GREEN_PUMPKIN, curl=0.08)
    leaf(c, 66, 90, 26, 8, -20, GREEN_PUMPKIN, curl=-0.08)
    c.blit(base('Pumpkin'))
    return c

def make_powdermelon():
    c=Canvas(W,H)
    c.blit(base('Powdermelon'))
    return c

def make_qifruit():
    c=Canvas(W,H)
    leaf(c, 22, 32, 28, 8, -142, GREEN_QI, curl=0.10)
    leaf(c, 58, 32, 28, 8, -38, GREEN_QI, curl=-0.10)
    c.blit(base('QiFruit'))
    return c

makers={'Cauliflower':make_cauliflower,'Melon':make_melon,'Pumpkin':make_pumpkin,'Powdermelon':make_powdermelon,'QiFruit':make_qifruit}
if __name__=='__main__':
    for name,fn in makers.items():
        c=fn()
        out_dir = os.path.join(HERE, '..', 'SuperGiantCrops', 'assets', 'sprites')
        os.makedirs(out_dir, exist_ok=True)
        write_png(os.path.join(out_dir, name + '.png'), W, H, c.rgba())
        print('wrote', os.path.join(out_dir, name + '.png'))
