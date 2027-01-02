const fs = require('fs')
const Forge = require('../Tests/Reference/rules.cjs')
// Explicit drag-rule fixes, indexed by original column (zero-based).
const dragSwaps = {
  'C2-ab78f3a6e3b11d10': [
    0,
    4
  ],
  'C2-87c251443c62bbc6': [
    0,
    6
  ],
  'C2-ec1e4ec0fc9deff2': [
    0,
    5
  ],
  'C2-24f889ea06612468': [
    0,
    4
  ],
  'C2-286396ebab25b385': [
    0,
    5
  ],
  'C2-348a5f43bdad82bd': [
    0,
    5
  ],
  'C2-77f45f83cebb1a01': [
    2,
    8
  ],
  'C2-cad2d7ce647a322c': [
    1,
    5
  ]
}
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
  if (dragSwaps[level.id]) {
    const [a,b] = dragSwaps[level.id]
    const old = targets[a]
    targets[a] = targets[b]
    targets[b] = old
  }
  return targets
}
function updatePack(file, includePaths, sourceMap) {
  const pack = JSON.parse(fs.readFileSync(file, 'utf8'))
  for (const stage of pack.stages) for (const level of stage.variants) {
    if (includePaths) level.targets = targetsFor(level)
    else if (!level.targets || dragSwaps[level.id]) level.targets = sourceMap.get(level.id)
  }
  fs.writeFileSync(file, JSON.stringify(pack, null, 2) + '\n')
}
const reference = 'Tests/Reference/工作包.json'
const sourcePack = JSON.parse(fs.readFileSync(reference, 'utf8'))
const sourceMap = new Map(sourcePack.stages.flatMap(s => s.variants).map(x => [x.id, targetsFor(x)]))
updatePack(reference, true, sourceMap)
updatePack('Unity/Assets/Garden/Resources/Campaign.json', false, sourceMap)
