const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const words=(fill,stroke,width,y)=>`<text x="180" y="${y}" text-anchor="middle" font-family="Arial Rounded MT Bold, Arial Black, sans-serif" font-size="53" font-weight="900" stroke-linejoin="round" stroke="${stroke}" stroke-width="${width}" fill="${fill}">Try again!</text>`
const title=`<svg xmlns="http://www.w3.org/2000/svg" width="1080" height="240" viewBox="0 0 360 80">
<defs><linearGradient id="blue" x2="0" y2="1"><stop stop-color="#9cafff"/><stop offset="1" stop-color="#6253cf"/></linearGradient></defs>
${words('#322c80','#322c80',14,62)}${words('#fff','url(#blue)',13,57)}${words('#bbecff','none',0,60)}${words('#fff','none',0,57)}</svg>`
sharp(Buffer.from(title)).png().toFile(out+'RetryTitle.png')
if(require('fs').existsSync(__dirname+'/../Design/Retry.png'))
 sharp(__dirname+'/../Design/Retry.png').trim().resize(1080,650,{fit:'contain',background:'#00000000'}).png().toFile(out+'Retry.png')
