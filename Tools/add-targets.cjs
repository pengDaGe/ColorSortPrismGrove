const fs = require('fs')
const Forge = require('../Tests/Reference/rules.cjs')
function targetsFor(level) {
  let state = Forge.init(level), targets = []
  for (const [from, to] of level.path) {
    const before = state.done, source = state.b[from].at(-1)
    const next = Forge.step(level, state, from, to)
    if (!next) throw new Error(`invalid path in ${level.id}`)
    if (next.done > before) targets.push(source >= 'a' ? String(source.charCodeAt(0) - 97) : source)
    state = next
  }
  if (targets.length !== level.k + level.q.length) throw new Error(`target count mismatch in ${level.id}`)
  // The only open spare would require a color hidden entirely in mist.
  if (level.id === 'C2-e0d16fd9872019bf') [targets[3], targets[5]] = [targets[5], targets[3]]
  return targets
}
function updatePack(file, includePaths, sourceMap) {
  const pack = JSON.parse(fs.readFileSync(file, 'utf8'))
  for (const stage of pack.stages) for (const level of stage.variants) {
    if (includePaths) level.targets = targetsFor(level)
    else if (!level.targets) level.targets = sourceMap.get(level.id)
  }
  fs.writeFileSync(file, JSON.stringify(pack, null, 2) + '\n')
}
const reference = 'Tests/Reference/工作包.json'
const sourcePack = JSON.parse(fs.readFileSync(reference, 'utf8'))
const sourceMap = new Map(sourcePack.stages.flatMap(s => s.variants).map(x => [x.id, targetsFor(x)]))
updatePack(reference, true, sourceMap)
updatePack('Unity/Assets/Garden/Resources/Campaign.json', false, sourceMap)
