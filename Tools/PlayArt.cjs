const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const r=(x,y,w,h,r,c)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${c}"/>`
const g=(id,a,b,c)=>`<linearGradient id="${id}" x2="0" y2="1"><stop stop-color="#${a}"/><stop offset=".48" stop-color="#${b}"/><stop offset="1" stop-color="#${c}"/></linearGradient>`
const defs=g('gold','fff1a5','ffbd45','ba6320')+g('pearl','ffffff','fffdf2','ffe6a9')+g('blue','58dcff','22a4ff','0a62cb')+g('jade','5fe9cd','25c0a4','087369')+g('slot','77a499','a7c8b9','d2e3cf')
function draw(name,w,h,body){
 sharp(Buffer.from(`<svg xmlns="http://www.w3.org/2000/svg" width="${w*4}" height="${h*4}" viewBox="0 0 ${w} ${h}"><defs>${defs}</defs>${body}</svg>`)).png().toFile(out+name+'.png')
}
draw('PlayPause',50,50,r(0,3,50,47,24,'#175c99')+r(0,0,50,47,24,'white')+r(3,3,44,41,21,'url(#blue)')+r(16,13,7,21,3,'white')+r(28,13,7,21,3,'white'))
draw('PlayTray',80,80,r(0,4,80,76,18,'#20573f44')+r(0,1,80,76,18,'url(#gold)')+r(1,0,78,74,17,'white')+r(3,2,74,70,15,'url(#pearl)'))
draw('PlaySlot',50,50,r(0,1,50,49,13,'white')+r(0,0,50,48,13,'#678e85')+r(1.5,3,47,45,12,'url(#slot)')+'<path d="M6 27L25 42 44 21 42 40 31 45H14Q6 44 6 36Z" fill="#fff" opacity=".23"/>')
draw('PlayRail',382,18,r(0,3,382,15,8,'#55360950')+r(0,0,382,16,8,'url(#gold)')+r(3,2,376,10,5,'url(#jade)')+r(10,2,362,2,1,'#dbfff2')+r(3,3,9,9,4,'url(#gold)')+r(370,3,9,9,4,'url(#gold)'))
draw('PlayCap',58,34,r(0,1,58,33,13,'url(#gold)')+r(1,0,56,30,12,'white')+r(3,2,52,28,11,'url(#pearl)'))
draw('PlayDock',384,108,r(0,0,384,108,28,'#053a3999')+r(1,0,382,106,27,'#fff1ab')+r(2,2,380,104,26,'#138579')+r(4,4,376,100,24,'#0b544e'))
draw('PlaySkip',56,36,r(0,3,56,33,16,'#0d675b')+r(0,0,56,33,16,'url(#jade)'))
