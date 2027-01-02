// Export the exact grip size found by the same solver used in the workbench.
const {solve}=require('./core.js')
module.exports=function(level,limit){
 const result=solve(level,limit)
 if(result.path)return result.path.map(step=>step.join(',')).join(' ')
 return result.status==='budget'?'LIMIT':'EXHAUSTED'
}
