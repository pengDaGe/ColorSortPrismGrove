const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const gradient=(id,a,b)=>`<linearGradient id="${id}" x2="0" y2="1"><stop stop-color="#${a}"/><stop offset="1" stop-color="#${b}"/></linearGradient>`
const defs=gradient('gold','fff7a5','ffad22')+gradient('blue','43ddff','0970ed')+gradient('mint','50e4ca','00705f')+gradient('cream','fffffc','fff1c9')
const rect=(x,y,w,h,r,c)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${c}"/>`
function draw(name,w,h,art){
 return sharp(Buffer.from(`<svg width="${w*3}" height="${h*3}" viewBox="0 0 ${w} ${h}" xmlns="http://www.w3.org/2000/svg"><defs>${defs}</defs>${art}</svg>`)).png().toFile(out+name+'.png')
}
function word(s,y,fill,stroke,width,size=50){
 return `<text x="180" y="${y}" text-anchor="middle" font-family="Arial Rounded MT Bold, Arial Black, sans-serif" font-weight="900" font-size="${size}" fill="${fill}" stroke="${stroke}" stroke-width="${width}" stroke-linejoin="round">${s}</text>`
}
const title='Prism Grove'
draw('GroveTitle',360,108,word(title,64,'#094080','#094080',15)+word(title,58,'white','url(#blue)',14)+word(title,61,'#afe8ff','none',0)+word(title,58,'white','none',0)+
 '<path d="M75 73H285L274 86 285 99H75L86 86Z" fill="#d98120"/>'+rect(100,69,160,34,13,'#995018')+rect(100,68,160,31,12,'url(#gold)')+rect(108,70,144,2,1,'#ffffbd')+word('C O L O R   S O R T',89,'#743707','none',0,14))
draw('HomePlay',284,86,rect(0,4,284,82,36,'#084677')+rect(0,0,284,81,36,'white')+rect(4,4,276,73,32,'#074db3')+rect(4,4,276,67,32,'url(#blue)')+rect(14,7,256,28,16,'#ffffff27')+rect(28,8,228,3,2,'#b7faff'))
draw('HomePlaque',324,99,rect(0,4,324,95,28,'#56301399')+rect(0,0,324,95,28,'#f8b13b')+rect(1,0,322,92,27,'#fffbd0')+rect(4,4,316,85,24,'url(#cream)')+rect(106,62,190,13,7,'#a5bba4')+rect(106,64,190,11,6,'#cedcc1'))
draw('HomeGear',50,50,rect(0,3,50,47,23,'#195976')+rect(0,0,50,47,23,'white')+rect(3,3,44,41,20,'url(#blue)')+
 Array.from({length:8},(_,i)=>`<g transform="rotate(${i*45} 25 23)">${rect(22,9,6,9,1.6,'white')}</g>`).join('')+'<circle cx="25" cy="23" r="8" fill="none" stroke="white" stroke-width="5"/>')
draw('HomeMoney',112,42,rect(0,2,112,40,20,'#145476aa')+rect(0,0,112,39,20,'white')+rect(2,2,108,35,18,'url(#cream)'))
