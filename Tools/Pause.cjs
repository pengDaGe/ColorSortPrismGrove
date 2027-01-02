const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const r=(x,y,w,h,a,c)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${a}" fill="${c}"/>`
function draw(name,w,h,art){
 const svg=`<svg width="${3*w}" height="${3*h}" viewBox="0 0 ${w} ${h}" xmlns="http://www.w3.org/2000/svg"><defs><linearGradient id="cream" x2="0" y2="1"><stop stop-color="#fffffa"/><stop offset="1" stop-color="#fff1cc"/></linearGradient><linearGradient id="rim" x2="0" y2="1"><stop stop-color="#ffe291"/><stop offset=".6" stop-color="#ffc75b"/><stop offset="1" stop-color="#d38c2e"/></linearGradient></defs>${art}</svg>`
 sharp(Buffer.from(svg)).png().toFile(out+name+'.png')
}
draw('PausePanel',334,395,r(1,7,332,388,36,'#082f3d66')+r(0,0,334,389,36,'url(#rim)')+r(3,2,328,381,33,'white')+r(7,7,320,372,29,'url(#cream)')+r(54,333,226,1,0,'#efd39a'))
draw('PauseKey',72,58,r(0,3,72,55,20,'#449b91')+r(0,0,72,54,19,'#fff')+r(2,2,68,50,17,'#c5efe1')+r(3,3,66,36,16,'#dff9ef'))
draw('PauseHome',40,40,'<path d="M3 19L20 4 37 19M8 17V35H16V24H24V35H32V17" fill="none" stroke="white" stroke-width="4" stroke-linejoin="round" stroke-linecap="round"/>')
draw('PauseGear',40,40,Array.from({length:8},(_,i)=>`<g transform="rotate(${i*45} 20 20)">${r(17,2,6,9,1,'white')}</g>`).join('')+'<circle cx="20" cy="20" r="11" fill="none" stroke="white" stroke-width="6"/>')
draw('PauseClose',44,44,r(0,2,44,42,21,'#a34439')+r(0,0,44,42,21,'white')+r(3,3,38,36,18,'#f56456')+'<path d="M15 14L29 28M29 14L15 28" stroke="white" stroke-width="4.5" stroke-linecap="round"/>')
draw('PausePlay',32,32,'<path d="M6 5Q6 1 10 3L29 14Q32 16 29 18L10 29Q6 31 6 27Z" fill="white"/>')
if(require('fs').existsSync(__dirname+'/../Design/Pause.png'))sharp(__dirname+'/../Design/Pause.png').trim().resize(900,390,{fit:'contain',background:'#00000000'}).png().toFile(out+'PauseBird.png')
