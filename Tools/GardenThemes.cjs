const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const skies=[
 ['ffdb82','fff2bc','ff9f68'],['c4dafa','ffffff','8d9fcb'],
 ['ffc940','fff7c9','ff9e1e'],['fa71af','ffdae5','cd59ab'],
 ['30ded4','b5ffff','1791a0'],['e74d49','ffba42','a02f78'],
 ['5729da','3fffc8','9c46ff'],['110e54','4358c4','13134c']
]
skies.forEach(([top,mid,base],i)=>{
 let light=''
 if(i===6)for(let j=0;j<4;j++)light+='<path d="M-10 '+(36+j*8)+' Q35 120 80 36 T200 0" stroke="#89ffda" fill="none" opacity=".22" stroke-width="6"/>'
 if(i===7||i===6)for(let j=0;j<50;j++)light+='<circle cx="'+(j*37%160)+'" cy="'+(j*j*13%122)+'" r="'+(.28+j%3*.18)+'" fill="#fff"/>'
 if(i===5||i===2)light+='<circle cx="116" cy="89" r="52" fill="url(#sun)"/>'
 if(i===1||i===4)for(let j=0;j<13;j++)light+='<ellipse cx="'+(j*61%160)+'" cy="'+(j*41%345)+'" rx="55" ry="15" fill="url(#fog)"/>'
 let svg=`<svg xmlns="http://www.w3.org/2000/svg" width="320" height="684" viewBox="0 0 160 342">
 <defs><linearGradient id="sky" x2="0" y2="1"><stop stop-color="#${top}"/><stop offset=".5" stop-color="#${mid}" stop-opacity=".35"/><stop offset="1" stop-color="#${base}"/></linearGradient>
 <radialGradient id="sun"><stop stop-color="#fff7b7"/><stop offset="1" stop-color="#fff2b0" stop-opacity="0"/></radialGradient><radialGradient id="fog"><stop stop-color="white"/><stop offset="1" stop-color="white" stop-opacity="0"/></radialGradient></defs>
 <rect width="160" height="342" fill="url(#sky)"/>${light}</svg>`
 sharp(Buffer.from(svg)).png().toFile(out+'Sky'+i+'.png')
})
async function panels(kind){
 const file=__dirname+'/../Design/'+kind+'Themes.png'
 const {width,height}=await sharp(file).metadata()
 const w=width/4
 for(let i=0;i<4;i++)await sharp(file).extract({left:w*i+2,top:0,width:w-4,height}).png().toFile(out+kind+'Garden'+(i+1)+'.png')
}
panels('Home')
panels('Play')
