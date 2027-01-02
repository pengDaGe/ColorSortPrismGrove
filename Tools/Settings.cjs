const sharp=require('sharp')
const out=__dirname+'/../Unity/Assets/Garden/Resources/Glass/'
function draw(name,w,h,art){
 const svg=`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} ${h}" width="${4*w}" height="${4*h}"><defs><linearGradient id="face" x2="0" y2="1"><stop stop-color="#fff"/><stop offset="1" stop-color="#fff3d2"/></linearGradient><linearGradient id="gold" x2="0" y2="1"><stop stop-color="#fff6a7"/><stop offset="1" stop-color="#ed9a32"/></linearGradient></defs>${art}</svg>`
 sharp(Buffer.from(svg)).png().toFile(out+name+'.png')
}
const rect=(x,y,w,h,r,c)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${c}"/>`
draw('SettingsFrame',334,416,rect(0,6,334,410,37,'#042d3770')+rect(0,0,334,410,37,'url(#gold)')+rect(3,2,328,403,34,'white')+rect(7,6,320,395,31,'url(#face)'))
draw('SwitchTrack',74,34,rect(0,0,74,34,17,'#bdd5d1')+rect(1,3,72,31,16,'white'))
draw('SwitchKnob',32,32,rect(1,2,30,30,15,'#113e4f55')+rect(1,0,30,30,15,'url(#face)'))
const icons={
 Music:'M13 29V10L33 5V24 M13 16L33 11 M13 29A5 4 0 1 1 3 29A5 4 0 1 1 13 29 M33 24A5 4 0 1 1 23 24A5 4 0 1 1 33 24',
 Audio:'M5 16H12L21 8V32L12 24H5Z M27 14Q33 20 27 26 M32 9Q42 20 32 31',
 Haptic:'M13 6H27V34H13Z M18 29H22 M8 13L5 17 8 21 5 26 M32 13L35 17 32 21 35 26',
 Motion:'M8 20H3 M12 12H7 M12 28H7 M21 6Q22 18 35 20Q22 22 21 34Q19 22 10 20Q19 18 21 6Z',
 Privacy:'M20 4L34 10V19Q34 29 20 36Q6 29 6 19V10Z M14 19L19 24 27 15'
}
for(const [key,d] of Object.entries(icons))draw('Setting'+key,40,40,`<path d="${d}" stroke="white" stroke-width="3.3" stroke-linejoin="round" stroke-linecap="round" fill="none"/>`)
