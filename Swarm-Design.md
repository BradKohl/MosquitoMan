# Mosquito Man | What the next generation remembers

Original planning document, kept for reference. See README.md for the implemented Metamorphosis rules. The current rules are in README.md. The numbers below are starting points for experiments.

## The decision at the heart of a run

You have five sacs. A sixth buys another mutation. You can wait at the pond for the blue bar, but the sun is dropping and the sleeping dog just moved indoors. You could follow it, feed, and leave a sixth sac in the dog's bowl. Now a death puts you inside the house. Which risk will you take?

Build around decisions like that. Flight is the reward from the first second. Progression changes where you can fly, what you can perceive and which risks you can afford.

## Three timescales

| Timescale | Player decisions | What survives |
| --- | --- | --- |
| One life | Choose meals, travel light or full, decide where to lay | Sacs, discoveries and one memory of how you died |
| One evening, roughly 15-25 minutes | Raise a lineage, specialize, unlock routes, try to establish three nurseries before dawn | New mutation options, field journal, wing patterns |
| Permanent swarm | Assemble a library of possible adaptations | A choice of starter traits and environments, with a ceiling on raw power |

Keep the open meadow as a free-flight mode. In the evening challenge, offer a final migration at dawn. A successful colony sends a founder to the next biome. A failed one still contributes discoveries. Let players stay and fly after the result.

## Make the death screen take ten seconds

1. Freeze the final second. Mark the source and offer one short reason, such as "The camper heard your dash through the tent opening."
2. Show the nest and the brood tally. Preview the exact route back. Keep the last sac as the default spawn.
3. Deal three choices. One answers the latest danger, one rewards what the player did well, and one is a wild card from another branch. The reason for each offer appears in small type.
4. Hatch immediately after the choice. A translucent trace of the previous flight fades over six seconds. Give two seconds of grace until the player feeds or dashes.

A swat can offer quieter wings. A web can offer silk vision. A crash can offer a rebound. Also award these options for narrow escapes. Never make intentional deaths the only way to unlock anything.

## Give every sac a job

The original proposal used a 20-second charge, instant placement, five-second drain and ten-sac cap. Flight now charges twice as fast, so the theoretical minimum is 145 seconds. Show the next reward in the water prompt. Avoid forcing players to memorize thresholds.

| Sacs | Proposed reward |
| --- | --- |
| 1 | A local respawn and a record of the route |
| 2 | A reroll on the death screen |
| 3 | Second trait choice |
| 4-5 | Choose which previous trait to protect from replacement |
| 6 | Third trait choice and a visible wing pattern |
| 7-9 | Offer a hybrid if two compatible traits are active |
| 10 | Royal Hatch with a fourth choice and one rescue at half health |

A quiet pond must remain viable. Give the first sac at each distinct water source a habitat affinity that changes the next offers. A dog bowl favors tracking, a rain barrel favors flight, a sheltered basin favors stealth. Waiting at one pond earns all ten sacs, while exploration earns more control over the build. Limit active major traits to four. Once full, let a new trait replace or specialize an existing one.

## Mutations with meaningful costs

| Mutation | What changes | What it costs |
| --- | --- | --- |
| Pinhead | Shrink to 75%, then 55%. Narrow gaps open and visual recognition slows. | Less blood capacity, more wind drift |
| Heavywing | Larger wings resist gusts and lift a full meal. | Longer audible range |
| Velvet | Reduce wing noise at low throttle. | Boost briefly breaks the effect |
| Springtail | Chain three upward taps and rebound from soft surfaces. | The third tap makes a sharp audible chirp |
| Threadlight | Silken strands sparkle at grazing angles. | Distant aura contrast fades |
| Undertow | Skim water for a short burst of speed. | A wake attracts pond predators |
| Mimic | Hide the silhouette on a matching surface. | The effect takes a second of stillness |
| Echo | Leave a false buzz where you dashed from. | Dash cooldown doubles |
| Second Skin | Shed a decoy to escape a swat once per life. | Lose the current meal |

For Pinhead, shrink the visible insect, collider, antenna clearance and camera near plane together. Use matching feeding reach and landing distance. Keep existing sacs at their original size and enforce spacing using the larger of the two parent sizes. Retain readable cues at all sizes. Never shrink the HUD or make the camera shake faster. Build three test shortcuts before shipping size changes, such as a screen tear, a zipper gap and a crack beneath a door.

### Combinations worth discovering

- Pinhead + Velvet unlocks **Mote**. Drift through a screen tear on silent wings, then find a sheltered route back against the wind.
- Heavywing + Springtail unlocks **Slingshot**. Charge a launch by holding onto a swaying branch and release at the top of its arc.
- Echo + Threadlight unlocks **Puppeteer**. Cast a false buzz beyond a visible web to draw a predator away.
- Undertow + Mimic unlocks **Mirror**. Hide among reflections while the egg timer fills. Ripples give you away.

## A world that remembers the swarm

Give each awake human a simple memory of repeated encounters. A suspicious camper turns toward the loudest recent sound. A second close call makes them change seats or put on a sleeve. A third might start a fan. Each defense should create an opportunity elsewhere. The fan opens a lift corridor toward the rafters. A person leaving a picnic uncovers a drink. Let alertness decay when the player moves to another area.

Treat sickness as a fictional, reversible status effect with readable animation and a clear cooldown. A rare mutation could cause a brief sneeze that produces a gust, a sleepy spell that lowers awareness, or an itch that makes a host move a hand. The sneeze can blow you off course, sleep can bring a blanket over the target, and scratching can interrupt feeding. One effect per host at a time. Award clever escapes and route changes. Keep the system entirely fantastical.

## What to build first

1. Pinhead, Velvet and Echo. Add the screen gap, one draft and one moving human. Test whether the same bedroom admits three visibly different solutions.
2. Add the death recap, cause-aware offers and escapes that count toward unlocks. Measure time from death back to flight.
3. Add nursery affinities and four hybrid mutations. Check whether players leave a safe pond voluntarily.
4. Introduce the evening challenge, then test reversible host reactions in one camp before expanding the world.

Track how long people spend stationary waiting for eggs, the fraction who die again within ten seconds of hatching, which upgrades dominate, and whether players use a new route after a mutation. If everyone takes Pinhead, improve the large-body routes. If players farm deaths, move rewards to discoveries and escapes. If players wait at ponds, add something interesting to do in the surrounding ten metres.

