const sharp=require('sharp')
const dir=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
function draw(name,body){
 const source=`<svg xmlns="http://www.w3.org/2000/svg" width="160" height="160" viewBox="0 0 100 100"><defs>
 <linearGradient id="leaf" x2=".65" y2="1"><stop stop-color="#e2ff65"/><stop offset=".5" stop-color="#6bc332"/><stop offset="1" stop-color="#13724b"/></linearGradient>
 <radialGradient id="honey" cx=".35" cy=".24" r=".75"><stop stop-color="#ffffcf"/><stop offset=".45" stop-color="#ffdf3a"/><stop offset="1" stop-color="#ed7906"/></radialGradient></defs>${body}</svg>`
 sharp(Buffer.from(source)).png().toFile(dir+name+'.png')
}
const leaf='<path d="M4 5Q50 2 48 47Q7 54 4 5" fill="url(#leaf)" stroke="#26743b" stroke-width="2.4"/><path d="M9 10Q19 30 44 44" fill="none" stroke="#e8ff9b" stroke-width="3"/>'
draw('Sprout',leaf+'<g transform="rotate(145 50 50)">'+leaf+'</g><g transform="rotate(242 50 50) scale(.9)">'+leaf+'</g>')
const colors=[['ffadc7','ff4984','ba185e'],['e9c8ff','ad66ff','6336a6'],['fff39b','ff9727','d14b0c'],['b5faff','36c5ff','1560cd'],['ffffff','fff7d9','eca85a'],['fffbb5','ffcf18','e18106']]
colors.forEach(([a,b,c],i)=>{
 const petals=i===5?10:6+i%3
 let s=`<defs><linearGradient id="petal" x2=".24" y2="1"><stop stop-color="#${a}"/><stop offset=".52" stop-color="#${b}"/><stop offset="1" stop-color="#${c}"/></linearGradient></defs>`
 for(let n=0;n<petals;n++)s+=`<g transform="rotate(${360*n/petals} 50 50)"><ellipse cx="50" cy="26" rx="${i===5?11:16}" ry="22" fill="url(#petal)" stroke="#${c}" stroke-width="2"/><path d="M44 17Q46 10 52 10" fill="none" stroke="#fff" opacity=".8" stroke-linecap="round" stroke-width="4"/></g>`
 s+='<circle cx="50" cy="50" r="17" fill="url(#honey)" stroke="#b95314" stroke-width="2"/>'
 if(i===5)s+='<path d="M50 26L70 50 50 74 30 50Z" fill="#00bfa4" stroke="white" stroke-width="4"/><path d="M50 30V50H34Z" fill="#bcffdb"/>'
 draw('Bloom'+i,s)
})
