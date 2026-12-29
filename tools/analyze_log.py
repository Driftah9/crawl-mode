#!/usr/bin/env python3
"""Rebuild per-axle load and push from a crawl_mode log.
usage: python3 tools/analyze_log.py logs/FILE.txt [seconds between lines, default 5]
Load = strength^2 * sag. Wheels are logged only on change, so per-wheel values are the last known ones.
'push' and 'need' are estimates: push = acceleration + slope, need = weight * sin(pitch)."""
import re, sys, math
text = open(sys.argv[1], encoding='utf-8', errors='replace').read()
every = float(sys.argv[2]) if len(sys.argv) > 2 else 5
if 'CHANGES' not in text: sys.exit('no CHANGES section in this file')
head, changes = text.split('CHANGES', 1)
head = head.split('START', 1)[-1].split('\nEND', 1)[0]
row = re.compile(r'^(?:\s*\d+\t)?(\d+[LRM]\w*)!?\s+([BF])([\d.]+) ([LR])([\d.]+)\s+(-?[\d.]+)\s+(-?[\d.]+)\s+(-?[\d.]+)\s+([\d.]+)', re.M)
W = {}
for m in row.finditer(head):
    W[m[1]] = dict(z=float(m[3]) * (1 if m[2] == 'B' else -1), x=float(m[5]) * (-1 if m[4] == 'L' else 1), off=float(m[6]), sag=float(m[8]), st=float(m[9]))
if not W: sys.exit('no wheel table found after START')
mm = re.search(r'mass ([\d.]+) .*?gravity ([\d.]+)', text)
weight = float(mm[1]) * float(mm[2]) / 1e6 if mm else 0          # MN
axle = lambda w: int(re.match(r'\d+', w)[0])
last = -1e9
for l in changes.split('\n'):
    m = re.match(r'([\d.]+) (\d+[LRM]\w*)\s+sag (-?[\d.]+)(.*)', l)
    if m and m[2] in W:
        w = W[m[2]]; w['sag'] = float(m[3])
        o = re.search(r'offset (-?[\d.]+)', m[4]); s = re.search(r'str ([\d.]+)', m[4])
        if o: w['off'] = float(o[1])
        if s: w['st'] = float(s[1])
        continue
    m = re.match(r'([\d.]+) (loaded.*)', l)
    if not m or float(m[1]) - last < every: continue
    last = float(m[1])
    load = {k: w['st'] ** 2 * max(0, w['sag']) for k, w in W.items()}
    T = sum(load.values()) or 1
    print('%6.1f  %s' % (last, m[2]))
    p = re.search(r'pitch (-?[\d.]+)', m[2]); f = re.search(r'thrust (-?[\d.]+)', m[2])
    if weight and p and f: print('        push %s MN, need %.1f MN' % (f[1], weight * math.sin(math.radians(float(p[1])))))
    print('        load % by axle: ' + ' '.join('%d:%.0f' % (a, 100 * sum(v for k, v in load.items() if axle(k) == a) / T) for a in sorted({axle(k) for k in W}))
          + '   top ' + ', '.join('%s %.0f%%' % (k, 100 * load[k] / T) for k in sorted(load, key=load.get)[-3:][::-1]))
