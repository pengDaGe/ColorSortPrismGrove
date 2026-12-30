// Minimal reference adapter. Write snapshot() after each successful event.
'use strict'
const F=require('./rules.cjs')
class Campaign {
 constructor(pack,revision,snapshot){
  if(pack.version!==F.version||!pack.stages?.length||typeof revision!=='string'||!revision)throw Error('需提供有效的主线包和内容版本')
  this.pack=pack;this.cfg=F.config(pack.cfg);this.revision=revision
  if(snapshot){
   if(snapshot.revision!==revision)throw Error('存档内容版本不符，应先迁移')
   this.player=F.cp(snapshot.player)
   if(!this.finished){
    this.begin()
    if(snapshot.id!==this.level.id)throw Error('题目与存档不符')
    this.round=F.cp(snapshot.round)
   }
  }else{this.player=F.profile(this.cfg);this.begin()}
 }
 get finished(){return this.player.next>this.pack.stages.length}
 begin(){
  if(this.finished){this.round=null;this.level=null;return}
  this.rank=F.select(this.player)
  this.level=this.pack.stages[this.player.next-1].variants[this.rank]
  F.validate(this.level)
  this.round=F.session(this.level,this.player)
 }
 get won(){return !!this.round&&F.won(this.level,this.round.s)}
 move(from,to){if(this.finished||this.won)return false;return F.play(this.level,this.round,from,to)}
 tool(key){if(this.finished||!Object.hasOwn(F.names,key))throw Error('道具不可用');return F.use(this.cfg,this.round,this.player.next,this.level,key)}
 restart(){if(this.finished||this.won)throw Error('不可重开');this.player=F.settle(this.cfg,this.round.wallet,this.player.next,'fail');this.begin()}
 claim(expectedStage){
  if(!this.won||expectedStage!==this.player.next)throw Error('未通关或重复结算')
  let w=this.round.wallet
  this.player=F.settle(this.cfg,w,expectedStage,this.round.assisted?'assist':'clean')
  this.begin()
  return this.player.coins-w.coins
 }
 snapshot(){return F.cp({revision:this.revision,player:this.player,id:this.level?.id,round:this.round})}
}
module.exports=Campaign
