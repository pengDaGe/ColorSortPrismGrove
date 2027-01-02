const fs=require('fs'),solve=require('./solve-drag.cjs')
const campaign=require('../Unity/Assets/Garden/Resources/Campaign.json')
const paths=[],swaps=[]
for(const stage of campaign.stages)for(const level of stage.variants){
  const path=solve(level,15000)
  if(path==='LIMIT')throw Error('Search budget exceeded: '+level.id)
  paths.push(level.id+'\t'+path)
  if(path!=='EXHAUSTED')continue
  // Proposals only. Never mutate the campaign or count these as release passes.
  const t=level.targets
  outer:for(let j=level.b.length-1;j>0;j--)for(let i=0;i<j;i++){
    if(t[i]===t[j])continue
    const targets=t.slice()
    targets[i]=t[j];targets[j]=t[i]
    const alt=solve({...level,targets},3000)
    if(!/^\d/.test(alt))continue
    swaps.push([level.id,i,j,alt].join('\t'))
    break outer
  }
}
fs.writeFileSync('Tests/paths.tsv',paths.join('\n')+'\n')
fs.writeFileSync('Tests/proposed-swaps.tsv',swaps.join('\n')+'\n')
console.log('Boards',paths.length,'exhausted',paths.filter(p=>p.endsWith('EXHAUSTED')).length,'candidate swaps',swaps.length)
