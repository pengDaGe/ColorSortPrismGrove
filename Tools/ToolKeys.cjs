const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
const rect=(x,y,w,h,r,c)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${c}"/>`
function svg(name,w,h,art){
 return sharp(Buffer.from(`<svg width="${w*4}" height="${h*4}" viewBox="0 0 ${w} ${h}" xmlns="http://www.w3.org/2000/svg">${art}</svg>`)).png().toFile(out+name+'.png')
}
function key(name,edge,base,top,bottom){
 const gradient=`<linearGradient id="face" x2="0" y2="1"><stop stop-color="${top}"/><stop offset="1" stop-color="${bottom}"/></linearGradient>`
 svg(name,66,80,gradient+rect(0,4,66,76,17,edge)+rect(0,1,66,75,17,base)+rect(0,0,66,73,17,'#fff')+rect(2,2,62,69,15,'url(#face)')+rect(8,3,50,4,2,'#ffffffaa'))
}
key('ToolKey','#23897c','#80d7bb','#ffffff','#d6f6e9')
key('ToolRestart','#bc632e','#f5a441','#fffdf4','#ffdda0')
key('ToolMuted','#276458','#7ca79b','#dfebe3','#b7d0c4')
async function split(){
 const file=__dirname+'/../Design/ToolIcons.png'
 const {width,height}=await sharp(file).metadata()
 for(const [i,name] of ['Undo','Hint','Extra','Reveal'].entries()){
  const size=Math.floor(width/2),h=Math.floor(height/2)
  const icon=await sharp(file).extract({left:i%2*size,top:Math.floor(i/2)*h,width:size,height:h}).png().toBuffer()
  await sharp(icon).trim({threshold:30}).resize(192,192,{fit:'contain',background:'#00000000'}).png().toFile(out+'Tool'+name+'.png')
 }
}
split()
sharp(__dirname+'/../Design/RestartGem.png').resize(192,192).png().toFile(out+'RestartGem.png')
