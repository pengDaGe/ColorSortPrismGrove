const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const grad=(id,a,b,c)=>`<linearGradient id="${id}" x2="0" y2="1"><stop stop-color="#${a}"/><stop offset=".48" stop-color="#${b}"/><stop offset="1" stop-color="#${c}"/></linearGradient>`
const defs=grad('gold','fffbb0','ffbd39','c86312')+grad('dark','266660','114846','072f36')
function draw(name,w,h,body){
 const source=`<svg xmlns="http://www.w3.org/2000/svg" width="${w*4}" height="${h*4}" viewBox="0 0 ${w} ${h}"><defs>${defs}</defs>${body}</svg>`
 sharp(Buffer.from(source)).png().toFile(out+name+'.png')
}
const rail='<rect x=".8" y="3" width="5" height="234" rx="2" fill="#924418"/><rect x="1.5" y="3" width="3.6" height="233" fill="url(#gold)"/><path d="M2.5 7V234" stroke="#fff2a5" stroke-width=".9"/>'
const bridge='<path d="M1 10V3Q1 1 4 1H56Q59 1 59 4V10L47 6H13Z" fill="url(#gold)" stroke="#934411" stroke-width="1.4"/><path d="M22 4H38L30 12Z" fill="#ffb827" stroke="#9f5011"/>'
draw('OutRails',60,240,'<rect x="3" y="4" width="54" height="232" fill="#ffbf4933"/>'+rail+'<g transform="translate(60 0) scale(-1 1)">'+rail+'</g>'+bridge+'<g transform="translate(0 240) scale(1 -1)">'+bridge+'</g>')
draw('OutBadge',76,26,'<rect x="1" y="1" width="74" height="24" rx="12" fill="url(#gold)" stroke="#934411" stroke-width="1.5"/><rect x="4" y="3" width="68" height="19" rx="10" fill="url(#dark)"/><text x="38" y="17.2" text-anchor="middle" font-size="13" font-family="Arial Rounded MT Bold" font-weight="900" fill="#fffbd8">OUT</text><path d="M19 8L14 13 19 18M57 8L62 13 57 18" fill="none" stroke="#ffdb60" stroke-width="3.5" stroke-linecap="round"/>')
draw('OutStud',14,18,'<path d="M7 1L13 9 7 17 1 9Z" fill="url(#gold)" stroke="#843c15" stroke-width="1.4"/><path d="M7 4L10 9 7 13 4 9Z" fill="#ff7819"/><path d="M7 4L7 9H4Z" fill="#fffa9e"/>')
