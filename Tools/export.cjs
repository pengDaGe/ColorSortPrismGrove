const fs=require('fs'),p=require('../Tests/Reference/工作包.json')
const release=require('../Unity/Assets/Garden/Resources/Campaign.json')
const paths=new Map(p.stages.flatMap(s=>s.variants.map(v=>[v.id,v.path])))
const a=release.stages.flatMap(s=>s.variants.map(v=>v.id+'\t'+paths.get(v.id).map(t=>t.join(',')).join(' ')))
fs.writeFileSync('Tests/paths.tsv',a.join('\n'))

