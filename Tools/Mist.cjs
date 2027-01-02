const sharp=require('sharp')
const svg='<svg xmlns="http://www.w3.org/2000/svg" width="192" height="192"><defs><radialGradient id="fog"><stop stop-color="#fff"/><stop offset=".45" stop-color="#fff" stop-opacity=".68"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient></defs><circle cx="96" cy="96" r="96" fill="url(#fog)"/></svg>'
sharp(Buffer.from(svg)).png().toFile(__dirname+'/../Unity/Assets/Garden/Resources/Glass/Mist.png')
