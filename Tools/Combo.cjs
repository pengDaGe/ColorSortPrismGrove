const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/'
function draw(name,w,h,body){
 return sharp(Buffer.from(`<svg xmlns="http://www.w3.org/2000/svg" width="${w*3}" height="${h*3}" viewBox="0 0 ${w} ${h}">${body}</svg>`)).png().toFile(out+'Glass/'+name+'.png')
}
const palettes=[['5cebc1','008376','00574f'],['53dcff','107fea','154599'],['eea1ff','9f43e6','552b92'],['ffdc44','ff6a18','b53913']]
for(let n=2;n<=16;n++){
 const [top,base,edge]=palettes[Math.min(3,n-2)]
 const text=(y,c,w)=>`<text x="134" y="${y}" text-anchor="middle" font-family="Arial Rounded MT Bold, Arial Black, sans-serif" font-size="36" font-weight="900" fill="#fff" stroke="${c}" stroke-width="${w}" stroke-linejoin="round">Combo ×${n}</text>`
 draw('Combo'+n,268,60,`<linearGradient id="ink" x2="0" y2="1"><stop stop-color="#${top}"/><stop offset="1" stop-color="#${base}"/></linearGradient>`+text(45,'#'+edge,11)+text(41,'url(#ink)',10)+text(41,'white',0))
}
draw('ComboRing',120,120,'<circle cx="60" cy="60" r="55" stroke="white" stroke-width="3" fill="none"/><circle cx="60" cy="60" r="50" stroke="white" stroke-width="1" opacity=".6" fill="none"/>')
