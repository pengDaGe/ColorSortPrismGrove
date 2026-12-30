from pathlib import Path
import sys,json,csv,collections,statistics
p=Path(sys.argv[1] if len(sys.argv)>1 else '../项目接入/工作包.json')
pack=json.loads(p.read_text())
def check(v):
 h=v['h'];b=[list(q) for q in v['b']];t=v['t'][:];reserve=collections.deque(v['q']);done=0
 def color(c):return str(ord(c)-97) if c.isalpha() else c
 def inv():return collections.Counter(color(x) for a in list(b)+list(reserve) for x in a)
 stock=inv();assert all(c%h==0 for c in stock.values()) and len(stock)==v['k']
 for tick,(i,j,n) in enumerate(v['path'],1):
  assert i!=j and 0<=i<len(b) and 0<=j<len(b) and t[i] in ('','O') and not t[j]
  origin=b[i];dest=b[j]
  assert origin and origin[-1].isdigit() and (not dest or origin[-1]==dest[-1])
  k=0
  while origin and len(dest)<h and (not dest or origin[-1]==dest[-1]):
   dest.append(origin.pop());k+=1
  assert k==n and k>0
  if origin:origin[-1]=color(origin[-1])
  if not origin:t[i]=''
  if len(dest)==h and len(set(dest))==1:
   done+=1;stock[dest[0]]-=h;b[j]=list(reserve.popleft()) if reserve else []
  for a,c in enumerate(t):
   if c=='L' and done or c=='I' and tick>=2:t[a]=''
  assert stock==inv()
 assert done==v['k']+len(v['q']) and not any(b) and not reserve
 return len(v['path'])
s=pack['stages'];vs=[v for o in s for v in o['variants']];assert len(set(v['id']for v in vs))==len(vs)
print('独立动作回放和逐步颜色守恒通过',len(s),'关号',len(vs),'棋盘',sum(map(check,vs)),'步')
print('补给批数分布',dict(collections.Counter(len(v['q'])//2 for v in vs)))
print('暗块、冰、锁、单向列棋盘数',sum(v['hidden']>0 for v in vs),*[sum(k in v['t'] for v in vs) for k in ['I','L','O']])
print('目标收集总组数',sum(v['k']+len(v['q']) for v in vs))
print('三档严格递增关号数',sum(a['score']<b['score']<c['score'] for a,b,c in (q['variants'] for q in s)))
z=[v['variants'][1]['score'] for v in s];r=pack['cfg']['rhythm']['period']
print('标准档挑战升高次数',sum(z[i]>z[i-1]for i in range(r-1,len(z),r)),'回落次数',sum(z[i]<z[i-1]for i in range(r,len(z),r)))
print('标准档前100、末100均分',round(statistics.mean(z[:100]),2),round(statistics.mean(z[-100:]),2))
