const Campaign=require('./session.cjs'),levels=require('./主线.json'),work=require('./工作包.json'),assert=require('node:assert/strict')
let session=new Campaign(levels,'jade-26.1'),sum=0
for(let stage of work.stages){
 let x=stage.variants.find(v=>v.id===session.level.id)
 assert.ok(x)
 for(let [i,j] of x.path)assert.ok(session.move(i,j))
 session=new Campaign(levels,'jade-26.1',session.snapshot())
 assert.ok(session.won)
 sum+=session.claim(stage.n)
 assert.throws(()=>session.claim(stage.n))
}
assert.ok(session.finished);assert.equal(sum,39000)
console.log('发行包顺序通关 1000 关，存档恢复与重复领奖拦截通过，初始 240，累计奖励 39000，余额',session.player.coins)
