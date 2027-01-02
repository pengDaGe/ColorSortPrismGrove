'use strict';
const Forge=(()=>{
const version='cascade/2.0'
const defaults={coins:240,win:35,peakExtra:20,props:{
 undo:{unlock:2,stock:3,price:45,limit:4},hint:{unlock:3,stock:2,price:60,limit:3},
 extra:{unlock:5,stock:1,price:180,limit:1},reveal:{unlock:7,stock:2,price:40,limit:3}},
 dda:{promote:3,demote:2},rhythm:{start:18,end:57,period:5,peak:10,rest:6}}
const names={undo:'撤回',hint:'提示',extra:'加列',reveal:'透视'}
const cp=x=>JSON.parse(JSON.stringify(x)),int=(n,a,b)=>Number.isInteger(n)&&n>=a&&n<=b
function ok(v,t){if(!v)throw Error(t)}
function hash(s,init=2166136261){let a=init;for(let c of s)a=Math.imul(a^c.charCodeAt(0),16777619);return a>>>0}
function random(s){let v=hash(s);return n=>{let t=v=(v+0x6d2b79f5)>>>0;t=Math.imul(t^t>>>15,t|1);t^=t+Math.imul(t^t>>>7,t|61);return Math.floor(((t^t>>>14)>>>0)/4294967296*n)}}
function shuffle(a,r){for(let i=a.length-1;i>0;i--){let j=r(i+1);[a[i],a[j]]=[a[j],a[i]]}return a}
const color=c=>c>='a'?String(c.charCodeAt(0)-97):c,mask=c=>String.fromCharCode(97+Number(c)),top=s=>s.at(-1)
const full=s=>s&&s[0].repeat(s.length)===s
function config(c){
 for(let x of ['coins','win','peakExtra'])ok(int(c[x],0,100000),'经济参数必须是 0 至 100000 的整数')
 for(let t of Object.keys(names)){let p=c.props[t];ok(p&&int(p.price,0,99999)&&int(p.stock,0,99)&&int(p.unlock,1,10000)&&int(p.limit,0,t==='extra'?1:99),'请检查道具价格、库存、解锁关和单局上限（加列至多一次）')}
 for(let k of ['promote','demote'])ok(int(c.dda[k],1,20),'升降档阈值应为 1–20')
 const r=c.rhythm;ok(int(r.start,5,90)&&int(r.end,r.start,90)&&int(r.peak,0,30)&&int(r.rest,0,30)&&int(r.period,3,20),'曲线参数不正确，请检查起止分与周期')
 return c
}
function validate(x){
 const {h,k,b,q,t,targets}=x
 ok(int(h,3,6)&&int(k,3,8)&&Array.isArray(b)&&int(b.length,k+1,k+3)&&Array.isArray(t)&&t.length===b.length,'棋盘需 3–8 色、容量 3–6，另留 1–3 列')
 ok(Array.isArray(q)&&int(q.length,0,8)&&q.length%2===0,'补给必须为 0–4 批，每批 2 列')
 if(targets!=null)ok(Array.isArray(targets)&&targets.length===k+q.length&&targets.every(c=>Number.isInteger(+c)&&+c>=0&&+c<k),'targets 必须覆盖所有收集顺序')
 const inventory=Array(k).fill(0)
 for(const [i,s] of [...b,...q].entries()){
  ok(typeof s==='string'&&(s.length===h||!s&&i<b.length),'初始列需装满或留空，补给列必须满')
  ok(!s||/^[0-7a-h]*[0-7]$/.test(s),'列顶不可隐藏，必须使用有效色号')
  ok(!s||!full([...s].map(color).join('')),'不允许开局或补给直接形成满色列')
  for(let a of s){let n=+color(a);ok(n<k,'色号超出色数');inventory[n]++}
  if(i<b.length)ok(['','L','I','O'].includes(t[i])&&!(t[i]==='O'&&!s),'障碍无效，单向列不能是空列')
 }
 ok(b.filter(Boolean).length===k,'开局满列数量须等于色数')
 ok(inventory.every(v=>v>0&&v%h===0),'每种颜色的初始与补给总数必须为容量的正整数倍')
 return true
}
function layout(x){return {h:x.h,k:x.k,b:x.b.slice(),q:x.q.slice(),t:x.t.slice(),...(x.targets?{targets:x.targets.slice()}:{})}}
function init(x){return {b:x.b.slice(),t:x.t.slice(),caps:x.b.map((_,i)=>x.targets?.[i]||'.'),i:0,done:0,moves:0}}
function identity(x){
 // Canonicalize color names and column order. Refill order is significant.
 function encode(s,map){let z='';for(let ch of s){let c=color(ch);if(!map.includes(c))map+=c;let v=map.indexOf(c);z+=ch===c?String(v):mask(v)}return [z,map]}
 let [q,m]=encode(x.q.join(''),'')
 function walk(a,map){if(!a.length)return ''
 let best=null,sub=[],seen=new Set
 for(let i=0;i<a.length;i++){let [s,f]=a[i],k=f+':'+s;if(seen.has(k))continue;seen.add(k)
 let [val,u]=encode(s,map);val=f+':'+val
 if(best===null||val<best){best=val;sub=[]}if(val===best)sub.push([i,u])}
 let suffix=null;for(let [i,u] of sub){let rest=a.slice();rest.splice(i,1);let c=walk(rest,u);if(suffix===null||c<suffix)suffix=c}return best+';'+suffix}
 let s=[x.h,x.k,q,walk(x.b.map((v,i)=>[v,x.t[i]]),m)].join('/')
 return 'C2-'+[hash(s),hash(s,33554467)].map(x=>x.toString(16).padStart(8,'0')).join('')
}
function legal(x,s,a,j,take=0){
 if(!int(a,0,s.b.length-1)||!int(j,0,s.b.length-1)||j===a||s.t[j]||['I','L'].includes(s.t[a]))return 0
 const from=s.b[a],to=s.b[j],cap=s.caps[j]||'.',join=top(to)||cap
 const limit=Math.min(from.length,x.h-to.length)
 if(!limit||cap==='-'||!int(take,0,limit))return 0
 if(take)return join==='.'||from.at(-take)===join?take:0
 if(join==='.')return limit
 let n=0
 while(n<limit&&from.at(-n-1)===join)n++
 if(n)return n
 for(let k=2;k<=limit;k++)if(from.at(-k)===join)return k
 return 0
}
function step(x,s,a,j,take=0){
 const n=legal(x,s,a,j,take);if(!n)return null
 let b=s.b.slice(),t=s.t.slice(),caps=s.caps.slice(),{i,done}=s,moves=s.moves+1
 b[j]+=b[a].slice(-n);b[a]=b[a].slice(0,-n)
 if(b[a]&&top(b[a])>='a')b[a]=b[a].slice(0,-1)+color(top(b[a]))
 if(!b[a]&&t[a]==='O')t[a]=''
 if(caps[j]&&caps[j]!=='.'&&b[j]===caps[j].repeat(x.h)){
  caps[j]=x.targets[x.b.length+done]||(i<x.q.length?'.':'-')
  done++;b[j]=i<x.q.length?x.q[i++]:''
 }
 for(let p=0;p<t.length;p++)if(t[p]==='I'&&moves>=2||t[p]==='L'&&done>=1)t[p]=''
 return {b,t,caps,done,moves,i}
}
const won=(x,s)=>s.done===x.k+x.q.length&&s.i===x.q.length&&s.b.every(c=>!c)
function key(s){return s.i+'/'+s.done+'/'+Math.min(2,s.moves)+'/'+s.b.map((v,i)=>(s.caps[i]||'.')+(s.t[i]||'.')+v).sort().join('/')}
function mix(z){let n=0;for(let i=1;i<z.length;i++)n+=Number(z[i]!==z[i-1]);return n}
function solve(x,limit=2800,start=init(x)){
 let q=[],seen=new Set(),nodes=0
 function add(s,g,prev,action){
  let id=key(s);if(seen.has(id))return;seen.add(id)
  let p=g-45*s.done
  s.b.forEach((v,i)=>{if(v)p+=6+12*mix(v)+(v[0]===s.caps[i]?0:13)+(s.t[i]==='O'?10:0)})
  let v={s,g,prev,action,p}
  let i=q.length;q.push(v);while(i){let j=(i-1)>>1;if(q[j].p<=v.p)break;q[i]=q[j];i=j}q[i]=v
 }
 function pop(){let first=q[0],v=q.pop();if(q.length){let i=0;while(2*i+1<q.length){let j=2*i+1;if(j+1<q.length&&q[j+1].p<q[j].p)j++;if(q[j].p>=v.p)break;q[i]=q[j];i=j}q[i]=v}return first}
 add(start,0,null,null)
 while(q.length){
  let u=pop(),s=u.s
  if(won(x,s)){let path=[];while(u.prev){path.push(u.action);u=u.prev}return {path:path.reverse(),nodes,status:'ok'}}
  if(++nodes>limit)return {status:'budget'}
  for(let i=0;i<s.b.length;i++)for(let j=0;j<s.b.length;j++){
   for(let n=Math.min(s.b[i].length,x.h-s.b[j].length);n>0;n--){
    let next=step(x,s,i,j,n)
    if(next)add(next,u.g+1,u,[i,j,n])
   }
  }
 }
 return {status:'exhausted'}
}
function replay(x){
 validate(x);let s=init(x)
 ok(Array.isArray(x.path)&&x.path.length>0&&x.path.length<=500,'缺少解法或路径太长')
 for(let [a,b,n] of x.path){ok(legal(x,s,a,b,n)===n&&n>0,'非法解法，第 '+(s.moves+1)+' 步');s=step(x,s,a,b,n)}
 ok(won(x,s),'未达成全部收集目标');return true
}
function describe(x,path,nodes){
 let all=x.b.concat(x.q),hidden=(all.join('').match(/[a-h]/g)||[]).length,mixed=all.reduce((n,s)=>n+mix([...s].map(color).join('')),0)
 let blocks=x.t.filter(Boolean).length
 let raw=1.25*path.length+0.65*mixed+1.6*hidden+3*blocks+1.5*Math.log2(1+nodes/path.length)+1.5*x.q.length+2*(2-x.b.length+x.k)
 return {id:identity(x),...layout(x),path,nodes,hidden,mixed,blocks,score:Math.max(1,Math.min(99,Math.round(raw*10)/10))}
}
function analyze(x,budget=3500){
 validate(x);let res=solve(x,budget);if(!res.path)return res
 let y=describe(x,res.path,res.nodes);replay(y);return {status:'ok',level:y}
}
function make(r,o={}){
 let k=o.k||3+r(4),h=o.h||3+r(3),spare=o.spare||2,kind=o.kind||'mix',batch=o.batch??0
 let colors=Array.from({length:k},(_,j)=>String(j))
 function piles(cols){let arr=cols.flatMap(c=>Array(h).fill(c))
 for(let t=0;t<50;t++){shuffle(arr,r);let b=cols.map((c,i)=>arr.slice(i*h,(i+1)*h).join(''));if(!b.some(full))return b}throw Error('采样失败')}
 let b=piles(colors).concat(Array(spare).fill('')),q=[],t=b.map(()=>'')
 for(let i=0;i<batch;i++)q.push(...piles(shuffle(colors.slice(),r).slice(0,2)))
 if(kind==='mix')kind=['none','hide','ice','lock','out','hybrid'][r(6)]
 if(['hide','hybrid'].includes(kind)){
  let spots=shuffle(Array.from({length:k*(h-1)},(_,j)=>j),r)
  for(let n of spots.slice(0,1+r(Math.min(4,k)))){let i=Math.floor(n/(h-1)),j=n%(h-1);b[i]=b[i].slice(0,j)+mask(b[i][j])+b[i].slice(j+1)}
 }
 if(kind==='hybrid')kind=['ice','lock','out'][r(3)]
 if(kind==='lock')t[k]='L';if(kind==='ice')t[k]='I';if(kind==='out')t[r(k)]='O'
 const targets=colors.slice()
 for(const c of colors)for(let count=q.join('').split(c).length-1;count>=h;count-=h)targets.push(c)
 return {k,h,b,q,t,targets}
}
function target(n,total,c){
 let r=c.rhythm,z=r.start+(r.end-r.start)*(n-1)/Math.max(1,total-1)
 if(n%r.period===0)z+=r.peak
 else if(n>1&&n%r.period===1)z-=r.rest
 return Math.min(96,Math.max(7,Math.round(z)))
}
function gen(o,progress=()=>{}){
 let {count,seed,cfg}=o;config(cfg)
 ok(int(count,1,2000)&&typeof seed==='string'&&seed.trim().length>0,'关数需为 1–2000，种子不能为空')
 const seen=new Set(),stages=[],stat={tested:0,duplicate:0,exhausted:0,budget:0}
 for(let n=1;n<=count;n++){
  let r=random(seed+':'+n),aim=target(n,count,cfg)
  let kind=o.kind==='auto'?(n<5?'none':n<10?'hide':n<15?'ice':n<20?'out':n<25?'lock':['hide','ice','out','lock','hybrid','none'][n%6]):o.kind
  let batch=o.batch<0?(n<12?0:n<35?1:Math.min(3,Math.max(0,Math.floor((aim-20)/15)))):o.batch
  let pool=[],local=new Set
  for(let attempt=0;attempt<60&&pool.length<12;attempt++){
   let k=o.k||Math.max(3,Math.min(7,Math.round((aim-4*batch)/12)+1+r(3)-1))
   let h=o.h||Math.max(3,Math.min(5,(aim<27?3:4)+r(3)-1))
   let board=make(r,{k,h,kind,batch,spare:o.spare||2}),id=identity(board)
   stat.tested++
   if(local.has(id)||seen.has(id)){stat.duplicate++;continue}
   local.add(id)
   let v=analyze(board,o.budget||1600)
   if(!v.level){stat[v.status]++;continue}
   pool.push(v.level)
  }
  ok(pool.length>=3,'第 '+n+' 关候选不足。请增加色数、容量、空列或搜索预算，或改用自动参数。')
  let want=[aim-9,aim,aim+9],best,loss=Infinity
  pool.sort((a,b)=>a.score-b.score)
  for(let i=0;i<pool.length;i++)for(let j=i+1;j<pool.length;j++)for(let l=j+1;l<pool.length;l++){
   let a=[pool[i],pool[j],pool[l]],cost=a.reduce((s,b,x)=>s+Math.abs(b.score-want[x]),0)+Math.max(0,9-a[2].score+a[0].score)*1.25
   let prior=stages[n-2]?.variants[1].score
   if(n%cfg.rhythm.period===0&&a[1].score<=prior)cost+=400
   if(n>1&&n%cfg.rhythm.period===1&&a[1].score>=prior)cost+=400
   if(a[0].score===a[1].score||a[1].score===a[2].score)cost+=300
   if(cost<loss){loss=cost;best=a}
  }
  for(let a of best)seen.add(a.id)
  stages.push({n,aim,variants:best});progress(n,stat)
 }
 return {version,seed,cfg,stages,stat}
}
function validatePack(p){
 ok(p.version===version&&Array.isArray(p.stages)&&int(p.stages.length,1,2000),'需载入 V2 含解法的工作包')
 config(p.cfg);let seen=new Set()
 if(p.stats)for(const [name,val] of Object.entries(p.stats))ok(/^[a-zA-Z0-9_-]{1,50}\/C2-[a-f0-9]{16}$/.test(name)&&Array.isArray(val)&&int(val[0],1,1e8)&&int(val[1],0,val[0]),'样本数据无效')
 p.stages.forEach((s,i)=>{
  ok(s.n===i+1&&int(s.aim,1,100)&&s.variants.length===3,'关号或分档异常')
  let score=-1
  for(let v of s.variants){
   replay(v);ok(int(v.nodes,1,50000),'节点数不合法')
   let y=describe(v,v.path,v.nodes)
   ok(y.id===v.id&&!seen.has(v.id)&&v.score===y.score&&v.score>=score,'指纹、分数或排序不一致')
   seen.add(v.id);score=v.score
   Object.assign(v,y)
  }
 })
 return true
}
function profile(c){return {coins:c.coins,stock:Object.fromEntries(Object.keys(names).map(k=>[k,c.props[k].stock])),rank:1,streak:0,fails:0,next:1}}
function select(p,stage){return Math.min(2,Math.max(0,p.rank-Number(p.fails>0)))}
function settle(c,p,n,result){
 ok(n===p.next&&['fail','clean','assist'].includes(result),'只能结算当前未通关位置')
 let z=cp(p)
 if(result==='fail'){
  z.streak=0;z.fails++
  if(z.fails>=c.dda.demote){z.rank=Math.max(0,z.rank-1);z.fails=0}
 }else{
  z.fails=0;z.next++;z.coins+=c.win+(n%c.rhythm.period===0?c.peakExtra:0)
  z.streak=result==='clean'?z.streak+1:0
  if(z.streak>=c.dda.promote){z.rank=Math.min(2,z.rank+1);z.streak=0}
 }
 return z
}
function session(x,p){return {s:init(x),wallet:cp(p),history:[],used:{undo:0,hint:0,extra:0,reveal:0},assisted:false}}
function play(x,u,a,b,take=0){let v=step(x,u.s,a,b,take);if(!v)return false;u.history.push(u.s);u.s=v;return true}
function quote(c,u,n,k){
 let t=c.props[k],w=u.wallet
 if(n<t.unlock)return '第 '+t.unlock+' 关开放'
 if(u.used[k]>=t.limit)return '本局用尽'
 if(k==='undo'&&!u.history.length)return '暂无可撤回步骤'
 if(k==='reveal'&&!u.s.b.some(s=>/[a-h]/.test(s)))return '当前没有暗块'
 if(!w.stock[k]&&w.coins<t.price)return '金币不足'
 return ''
}
function use(c,u,n,x,k){
 ok(!won(x,u.s),'本局已完成')
 let why=quote(c,u,n,k);ok(!why,why)
 let msg=''
 if(k==='undo'){u.s=u.history.pop();msg='已还原上一步及收集、补给进度'}
 if(k==='hint'){
  let r=solve(x,7000,u.s)
  ok(r.path?.length,r.status==='budget'?'提示搜索达到上限，未扣费':'该局面没有找到出路，未扣费')
  let [a,b,num]=r.path[0];msg='提示：第 '+(a+1)+' 列 → 第 '+(b+1)+' 列，共 '+num+' 块'
 }
 if(k==='extra'){u.s=cp(u.s);u.s.b.push('');u.s.t.push('');u.s.caps.push('.');u.history=[];msg='已在右侧新增空列，撤回历史从这里重记'}
 if(k==='reveal'){
  let i=u.s.b.findIndex(s=>/[a-h]/.test(s)),s=u.s.b[i],j=s.search(/[a-h](?!.*[a-h])/)
  u.s=cp(u.s);u.s.b[i]=s.slice(0,j)+color(s[j])+s.slice(j+1);u.history=[];msg='已翻开第 '+(i+1)+' 列最靠上的暗块'
 }
 if(u.wallet.stock[k])u.wallet.stock[k]--;else u.wallet.coins-=c.props[k].price
 u.used[k]++;u.assisted=true;return msg
}
function features(p){return p.stages.flatMap(s=>s.variants.map((v,i)=>({stage:s.n,rank:i,id:v.id,score:v.score,steps:v.path.length})))}
function csv(p){return 'stage,rank,level_id,score,steps,colors,capacity,targets,waves,hidden,obstacles\n'+p.stages.flatMap(s=>s.variants.map((v,i)=>[s.n,i,v.id,v.score,v.path.length,v.k,v.h,v.k+v.q.length,v.q.length/2,v.hidden,v.t.filter(Boolean).join('+')||'none'].join(','))).join('\n')}
function template(p){return 'batch_id,level_id,players,first_wins\n'+features(p).map(v=>'week01,'+v.id+',,').join('\n')}
function learn(p,text){
 let a=text.trim().replace(/^\uFEFF/,'').split(/\r?\n/),head=a.shift()
 ok(head==='batch_id,level_id,players,first_wins','数据列头不正确')
 let ids=new Set(features(p).map(x=>x.id)),records=cp(p.stats||{}),added=0
 for(let row of a){if(!row.trim())continue;let [b,id,n,w,...extra]=row.split(',').map(x=>x.trim())
  if(n===''&&w==='')continue
  ok(/^[a-z0-9_-]{1,50}$/i.test(b)&&ids.has(id)&&/^\d+$/.test(n)&&/^\d+$/.test(w)&&int(+n,1,1e8)&&+w<=+n&&!extra.length,'编号不存在或样本人数无效')
  let key=b+'/'+id;ok(!Object.hasOwn(records,key),'重复批次与题目：'+key)
  records[key]=[+n,+w];added++
 }
 ok(added>0,'没有填写实际数据');return records
}
function routing(p){
 let agg=new Map()
 for(let [k,[n,w]] of Object.entries(p.stats||{})){
  let id=k.split('/')[1],a=agg.get(id)||[0,0];agg.set(id,[a[0]+n,a[1]+w])
 }
 return p.stages.map(s=>{
  let weights=s.variants.map(v=>{let [n,w]=agg.get(v.id)||[0,0];return {id:v.id,n,adjusted:+((40*v.score+100*(n-w))/(40+n)).toFixed(3)}})
  return weights.sort((a,b)=>a.adjusted-b.adjusted)
 })
}
function runtime(p){
 let routes=routing(p)
 return {version,cfg:p.cfg,stages:p.stages.map((s,i)=>({n:s.n,aim:s.aim,variants:routes[i].map(a=>({id:a.id,score:a.adjusted,...layout(s.variants.find(x=>x.id===a.id))}))}))}
}
return {version,defaults,config,layout,cp,names,validate,init,identity,legal,step,won,solve,replay,describe,analyze,gen,validatePack,profile,select,settle,session,play,quote,use,target,features,csv,template,learn,routing,runtime,color,mask}
})();
if(typeof module!=='undefined')module.exports=Forge
