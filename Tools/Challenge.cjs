const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const words=(fill,stroke,width,y)=>`<text x="200" y="${y}" text-anchor="middle" font-family="Arial Rounded MT Bold,Arial Black,sans-serif" font-size="52" font-weight="900" stroke-linejoin="round" stroke="${stroke}" stroke-width="${width}" fill="${fill}">Challenge!</text>`
const title=`<svg xmlns="http://www.w3.org/2000/svg" width="1200" height="216" viewBox="0 0 400 72">
<defs><linearGradient id="gold" x2="0" y2="1"><stop stop-color="#ffef71"/><stop offset="1" stop-color="#ed540d"/></linearGradient></defs>
${words('#a24a10','#a24a10',13,54)}${words('#fff','url(#gold)',11,49)}${words('#ffdf91','none',0,52)}${words('#fff','none',0,49)}</svg>`
sharp(Buffer.from(title)).png().toFile(out+'ChallengeTitle.png')
sharp(__dirname+'/../Design/Challenge.png').resize(768,432,{fit:'contain',background:'#00000000'}).png().toFile(out+'Challenge.png')
