// Original stained-glass motifs. Production uses only the rendered textures.
const sharp=require("sharp"),fs=require("fs")
const folder="Unity/Assets/Garden/Resources/Glass"
const gradient=(id,a,b)=>'<linearGradient id="'+id+'" x2="0" y2="1"><stop stop-color="#'+a+'"/><stop offset="1" stop-color="#'+b+'"/></linearGradient>'
const path=(d,f,more='')=>'<path d="'+d+'" fill="'+f+'" '+more+'/>'
const stroke=(d,c,w)=>path(d,'none','stroke="'+c+'" stroke-width="'+w+'" stroke-linejoin="round" stroke-linecap="round"')
const circle=(x,y,r,c)=>'<circle cx="'+x+'" cy="'+y+'" r="'+r+'" fill="'+c+'"/>'
const rect=(x,y,w,h,r,f)=>'<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="'+r+'" fill="'+f+'"/>'
const g=(t,s)=>'<g transform="'+t+'">'+s+'</g>'
function flower(x,y,r,c){
 let petals=''
 for(let i=0;i<5;i++)petals+=g('rotate('+i*72+')',circle(0,-.55,.43,c))
 return g('translate('+x+' '+y+') scale('+r+')',petals+circle(0,0,.36,'#ffc854')+circle(-.08,-.1,.12,'#fff4bf'))
}
function branch(x,y,len,angle,col){
 let s=stroke('M0 0 Q-36 -70 0 -150',col,4)
 for(let i=0;i<8;i++){
  let d=i%2===0?1:-1
  s+=g('translate('+(-14*Math.sin(i/8*Math.PI))+' '+(-10-i*18)+') scale('+d+' 1) rotate('+(-20+i*3)+')',path('M0 0 Q32 -43 59 -23 Q40 10 0 0',col)+stroke('M2 -2 L37 -18','#fff2bd44',2))
 }
 return g('translate('+x+' '+y+') rotate('+angle+') scale('+len/150+')',s)
}
function garden(){
 let s='<defs>'+gradient('sky','65cfc6','fff2bd')+gradient('ground','fef6cf','e1edcb')+gradient('wood','edb574','af6036')+'</defs>'
 s+=rect(0,0,420,900,0,'url(#sky)')+circle(210,210,117,'#fff5bc44')+circle(210,210,85,'#fffbd277')
 for(let i=0;i<2;i++){
 let t=path('M-5 198 Q20 165 52 180 Q110 125 143 189 Q191 189 194 207 L-5 220Z','#fff9dcad')
 t+=path('M0 380V246 Q68 189 116 249 Q172 203 261 263 V387Z','#82c69e')
 t+=path('M0 254Q65 241 113 300 Q176 269 280 314V410H0Z','#449b85')
 s+=i?g('translate(420 12) scale(-1 1)',t):t
 }
 s+=rect(-10,335,440,580,0,'url(#ground)')
 for(let i of [0,1]){
 let t=stroke('M15 718 V327 Q17 114 210 40 M0 165L210 40 M0 134 H209 M79 216V0 M185 168L50 0','#237a7355',7)
 t+=stroke('M17 718 V327 Q19 114 210 40 M0 136 H209 M81 216V0','#f8fff6a6',2)
 t+=branch(-14,253,154,7,'#2c8868')+branch(-24,241,137,38,'#459964')+branch(0,12,124,117,'#19786b')+branch(-14,8,180,78,'#32865b')
 t+=flower(39,52,15,'#ffe294')+flower(54,30,11,'#fff1cc')+flower(17,93,10,'#ffac85')
 t+=branch(0,732,143,5,'#539674')+branch(-20,730,117,47,'#84ad65')+flower(24,675,12,'#f78e6a')
 s+=i?g('translate(420 0) scale(-1 1)',t):t
 }
 s+=rect(0,720,420,190,0,'#19655c')+rect(0,718,420,24,3,'url(#wood)')+rect(0,718,420,4,2,'#ffe2a6')
 for(let i=0;i<7;i++)s+=branch(i*77,930,120,i*11-35,'#10554f')
 return s
}
const glyphs=[
 circle(50,50,22,'white'),
 path('M50 20L77 50 50 80 23 50Z','white'),
 path('M50 21L78 73H22Z','white'),
 path('M50 19L59 40 82 42 65 58 70 80 50 68 30 80 35 58 18 42 41 40Z','white'),
 rect(27,27,46,46,7,'white'),
 path('M50 77Q14 54 24 34Q33 18 50 34Q67 18 76 34Q86 54 50 77','white'),
 path('M40 22H60V40H78V60H60V78H40V60H22V40H40Z','white'),
 path('M60 21A30 30 0 1 0 79 62Q34 71 60 21','white'),
 stroke('M32 37C32 15 72 17 69 38Q68 48 51 55V59','white',10)+circle(51,74,6,'white')
]
const inks=['0b8875','df623c','4d73ca','df9620','945cc4','c65088','589334','445163','637e8d']
function tile(i){
 let s='<defs><linearGradient id="glass" x2=".3" y2="1"><stop stop-color="#fff" stop-opacity=".65"/><stop offset=".3" stop-color="#fff" stop-opacity=".06"/><stop offset=".7" stop-color="#102442" stop-opacity=".17"/><stop offset="1" stop-color="#fff" stop-opacity=".4"/></linearGradient></defs>'
 s+=rect(1,3,98,96,25,'#'+inks[i])+rect(1,3,98,96,25,'#06133861')+rect(2,1,96,92,24,'#'+inks[i])+rect(3,2,94,90,23,'url(#glass)')
 s+=path('M6 35L20 11Q34 2 78 9L93 21L62 34L12 59Z','#ffffff3c')+path('M5 31L20 51L6 74Z M95 22L77 57L94 78Z','#ffffff39')
 s+=path('M8 77L36 73L85 53L93 74L80 86H22Z','#ffffff23')+stroke('M10 31Q10 10 31 10H62','#ffffffcc',4)
 s+=stroke('M33 86H71Q88 84 89 68','#ffffff8c',3)+circle(82,15,4,'#fff9')
 s+=g('translate(13 16) scale(.74)','<g opacity=".35" style="filter:brightness(0)">'+glyphs[i]+'</g>')+g('translate(13 12) scale(.74)',glyphs[i])
 return s
}
function vista(i){
 const pair=[['61caca','fff2ad'],['97a2ed','ffe3c8'],['ff9583','ffe5b7'],['479dd4','e4faec'],['325288','d6acde']][i]
 let s='<defs>'+gradient('h',...pair)+'<clipPath id="arch"><path d="M9 292V142A141 133 0 0 1 291 142V292Z"/></clipPath></defs>'
 s+='<g clip-path="url(#arch)">'+rect(0,0,300,300,0,'url(#h)')+circle(125+i*12,91,46,'#fff7c662')+circle(125+i*12,91,31,'#fff9d5')
 for(let j=0;j<3;j++)s+=g('translate('+((i%2)*-45)+' '+(j*33)+')',path('M-20 156Q34 83 108 147Q160 183 241 111Q298 83 365 162V300H-20Z',['#65869da6','#408e80','#266a60'][j]))
 s+=path('M112 300Q227 223 171 205Q154 199 184 179Q110 201 148 224Q166 236 28 300Z','#ffe7a9')
 for(let side of [0,1]){
 let f=branch(34,302,157,5,'#174b50')+branch(6,291,134,33,'#33805d')
 for(let j=0;j<5;j++)f+=flower(17+(j*31+i*14)%75,174+26*j,12+(i+j)%3*4,['#fff7e2','#ff9379','#ffd656','#dfb0ff'][(j+side+i)%4])
 s+=side?g('translate(300 0) scale(-1 1)',f):f
 }
 s+=stroke('M9 150H291 M9 208H291 M70 40V292 M230 40V292 M150 9V150 M43 52L150 150L257 52','#153c5088',3)+'</g>'
 return s+stroke('M9 292V142A141 133 0 0 1 291 142V292Z','#185858',10)+stroke('M10 292V142A140 132 0 0 1 290 142V292Z','#ffcf7b',4)
}
const icons={undo:'M37 39L17 24 37 9M20 24H57C95 24 95 79 57 79H32',hint:'M38 68Q38 58 27 46A27 27 0 1 1 73 46Q62 58 62 68ZM41 81H59M47 91H53',extra:'M16 17V71Q16 84 30 84H70Q84 84 84 71V17M50 22V65M29 43H71',reveal:'M8 50Q50 -5 92 50Q50 105 8 50ZM65 50A15 15 0 1 1 35 50A15 15 0 1 1 65 50',pause:'M35 23V77M65 23V77',reset:'M28 28A33 33 0 1 1 19 60M26 9L24 34 49 32',down:'M50 10V86M20 56L50 86 80 56'}
;(async()=>{
 fs.mkdirSync(folder,{recursive:true})
 async function draw(name,svg,w=100,h=100,scale=2){
  const source='<svg width="'+w*scale+'" height="'+h*scale+'" viewBox="0 0 '+w+' '+h+'" xmlns="http://www.w3.org/2000/svg">'+svg+'</svg>'
  const img=sharp(Buffer.from(source))
  if(name==='Brand')img.removeAlpha()
  await img.png().toFile(folder+'/'+name+'.png')
 }
 await sharp(__dirname+'/HintHand.svg').png().toFile(folder+'/HintHand.png')
 await sharp(__dirname+'/../Design/Coin.png').trim().resize(256,256,{fit:'contain',background:'#00000000'}).png().toFile(folder+'/coin.png')
 await draw('Garden',garden(),420,900,3)
 await draw('Panel',rect(0,0,100,100,26,'white'))
 await draw('Spark',path('M50 1Q55 44 99 50Q56 55 50 99Q43 55 1 50Q44 43 50 1','white'),100,100,1)
 for(let i=0;i<5;i++)await draw('Vista'+i,vista(i),300,300,2)
 for(let i=0;i<9;i++)await draw('Tile'+i,tile(i))
 for(let [name,d] of Object.entries(icons))await draw(name,stroke(d,'white',name==='pause'?16:8))
 await draw('Brand',rect(0,0,100,100,0,'#13554c')+circle(50,50,44,'#f6ca76')+circle(50,50,41,'#fff3da')+g('translate(17 17) scale(.66)',flower(50,50,53,'#ec714f')+path('M50 15L73 50L50 85L27 50Z','#fff5be')+path('M50 15V85L27 50Z','#17aa96')),100,100,11)
})().catch(e=>{console.error(e);process.exit(1)})
