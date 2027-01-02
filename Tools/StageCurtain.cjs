const sharp=require('sharp')
const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="164" height="2048" viewBox="0 0 82 1024">
<defs>
<linearGradient id="jade" x2="0" y2="1"><stop stop-color="#9dfce6"/><stop offset=".14" stop-color="#1cbea9"/><stop offset=".5" stop-color="#047687"/><stop offset=".86" stop-color="#24bea9"/><stop offset="1" stop-color="#b5fff0"/></linearGradient>
<linearGradient id="gold"><stop stop-color="#e98827"/><stop offset=".45" stop-color="#fffac0"/><stop offset=".95" stop-color="#ffad37"/></linearGradient>
<g id="end"><path d="M0 77V37L41 1 82 37V77" fill="url(#jade)"/><path d="M0 39L41 3 82 39" stroke="url(#gold)" stroke-width="5" fill="none"/><path d="M0 40L41 87 82 40 41 155Z" fill="#fff" opacity=".29"/><path d="M41 5L82 40 41 85Z" fill="#fff" opacity=".44"/><path d="M41 17L60 42 41 69 22 42Z" fill="url(#gold)"/><path d="M41 23L55 42 41 61 27 42Z" fill="#00a298"/><path d="M41 23L55 42H27Z" fill="#9fffdc"/></g>
</defs>
<path d="M0 38L41 3 82 38V986L41 1021 0 986Z" fill="url(#jade)"/>
<path d="M0 55L82 286 0 489 82 670 0 964Z" fill="white" opacity=".08"/>
<path d="M82 82L0 350 82 547 0 738 82 944Z" fill="#063d72" opacity=".10"/>
<use href="#end" xmlns:xlink="http://www.w3.org/1999/xlink" xlink:href="#end"/><use transform="translate(0 1024) scale(1 -1)" xmlns:xlink="http://www.w3.org/1999/xlink" xlink:href="#end"/>
<path d="M2 39V985" stroke="#dafff2" opacity=".5" stroke-width="2"/>
</svg>`
sharp(Buffer.from(svg)).png().toFile(__dirname+'/../Unity/Assets/Garden/Resources/Glass/StageCurtain.png')
