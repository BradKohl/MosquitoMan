# Mosquito Man: The Flying Syringe

A first-person mosquito stealth roguelike. Explore the landscape, feed, lay eggs and evolve the swarm.

[Browse the release history and checkout instructions](RELEASES.md)

## 0.37 / Swarm Flight

**Windows multiplayer** supports one host and up to three guests, each on a separate computer on the same trusted local network. Use the same version on every computer.

1. Run Multiplayer.cmd. One player selects **Host a swarm** and shares the local IPv4 address shown in the launcher.
2. Each guest enters that address and selects **Join host**. If several addresses appear, use the host's Wi-Fi or Ethernet address on the shared network.
3. Check the upper-left room indicator for a player number and count. Look for colored markers above other mosquitoes. Leave by closing the game. A slot opens after five seconds without an update.

For solo play, run FirstBlood.exe as usual. The optional Unreal checkbox requires a built local Unreal Editor module. Unreal also accepts `-SwarmLAN=host` or `-SwarmLAN=192.168.1.12` with the host's local address when launching with -game.

The host shares the clock, rain frequency, positions and nearby wildlife poses. Player movement and saves are local. Swats, detection, feeding, mutations, eggs and collectibles are personal. Some animal behavior and reactions can differ across screens. Menus keep the session running. If the host exits, guests continue locally and try to reconnect.

In a connected game, Skeeter-Time stretches your swat countdown to 16% speed and multiplies your travel by 6.25. Other players see you accelerate. Sensory vision uses the same reciprocal scaling based on your slider. The shared world and other players keep their clock. Solo time effects are unchanged.

This is direct LAN play using UDP 47836, with no matchmaking, authentication, public relay or host migration. Use a trusted network only. Do not forward the port to the internet.

## 0.36 / Wild Horizons

Extract the full archive to a writable folder and run FirstBlood.exe on Windows. Keep your Saved folder when upgrading. This package also includes the Unreal 5.8 project source. The Windows executable is the standalone version.

- Press P or click the trophy to view records. Left and right switch between the expedition log and genetic library. On a controller open settings then press Y. B closes the log.
- Approach a glowing chest and press E or Xbox X. Choose with 1-3, a click, or D-pad and A. Each of the nine regions has three chests and a local gene. Choose one of up to three options. Each selected gene lasts this life and enters the library. Five pairs activate hybrid effects automatically. After evolution, inherit one of up to three previously collected genes. All chests reset each generation.
- Head west through Cypress Fen into the Everglades for the Sawgrass Drift course. Look for spoonbills, white ibises and crocodiles among the reeds. Follow the dirt spur from the western bend of the campsite road to the red dairy barn and silo near the mountains.
- Fly past the inhabited map to enter the Wastelands. Six procedural terrain types stream around you. Return alive to save return records. Tour jumps interrupt expeditions.
- F toggles Auto Skeeter-Time. On Xbox hold Y during flight. Flight speed ranges from 25% to 200% in settings.
- Land on exposed skin or fur, stop, look down at your feet and click or press RT. Feeding continues until both health and stamina reach 100%, unless interrupted. Click again to release. Completing a capillary, vein or artery feed launches you into flight. Skin feeds leave you perched. V shows vessels.
- Direct impacts scale with the square of excess closing speed plus a small linear cost. A plain 16 m/s boost costs about 5% health on Explore. A 40 m/s surge costs about 31%. Glancing blows use only the speed into the surface.

The prebuilt Yard CSV files are included. For data generation after the original fen, run glades.js, gladeFauna.js, homestead.js and vascular.js in order. Run the append scripts once on the original data only.

## Golden Circuit

Nine hidden routes span the world. Fly through the sparkling ring toward the dimmer rings, then follow the rising chimes. Course clocks measure real time. Crossing the start again restarts the clock. Respawning or flying more than 36 metres from the next ring clears an attempt. Your fastest finish for each course survives restarts. Replays celebrate with fireworks and confetti too.

Each first finish reveals one Golden Star just beyond the last ring. Miss it and you can return later. Progress from Skyline carries forward. Older versions kept times only in memory, so existing players can set their first saved best on their next lap.

The shore and woodland conifers now have solid trunks and tapered crowns that support landing and impact damage.

Rain frequency starts at 50% of the original schedule. Set 0% for dry weather or 100% for the original frequency. Snow and sandstorms are independent. Grass, flowers and treetops show wind direction between storms. A light fair-weather breeze moves vegetation without pushing you.

Sensory slowdown starts at 25% when using V or tapping LT. Adjust from 0% to 50%. Skeeter-Time takes priority. In third person, watch the proboscis bend and retract as you feed. Golden Stars now allow one extra body length.

With thumb-button cruise active, click the opposite button to brake immediately. Click that button again to cruise in its direction, then again to boost. Wind and gravity still apply.

Find 50 Golden Stars around the map plus one from each of eight courses. Watch for a moving one. Each adds one percentage point to the permanent stat and mutation bonus and two percentage points to both reserve bars. All 58 give a 58% bonus and 2.16 times base reserves before egg bonuses. Discovery progress lives in Saved/Discoveries.txt. Keep your Saved folder when updating.

The first visit to each of eight regions triggers a short title and sound. Regional music changes on return trips too. Rain leans with the local wind, including outside windows while you shelter. Twelve more crocodiles patrol the swamp pools. Sensory deprivation starts at 50% unless you have already saved a preference.

Settings let you adjust walking from 50 to 500 mm/s and fine movement from 1 to 50 mm/s. At 45 degrees down in first person the two base speeds are averaged.

Tap Insert after choosing a founder. The first five stops are the villas, Market Street, Skyline Avenue, Cypress Fen and Bullfrog Pool. The town has eight walk-in shops and seven towers. Cross streets connect both avenues to the residential road, school and beach. School hours are the best time to see clerks restocking and shoppers at the counters. The office and apartment interiors are open for exploration.

The western pools support egg laying. Look beneath the broken boardwalk for Fen amber. It restores stamina and gives a reroll. Bullfrogs can grab you close to the water. Watch for terrapins, spoonbills and fireflies among the cypress roots.

Each visible egg, including a partial clutch, grants 0.5% extra health and stamina capacity and 0.25% extra flight speed outside precision mode. Recovery still takes the same time to refill a bar. At hatch, each new boost or mutation gains 0.5% potency per egg in the previous life. These bonuses stay on individual ranks and active mutations. A replacement receives the new hatch's bonus. Pinhead gains concealment without changing its physical size tiers. Completed sacs still determine picks, rerolls and Royal Hatch.

To feed, land on exposed host skin, animal flesh, fur or a snake. Stop cruise and release movement. Aim into the patch beneath your feet until the mint crosshair appears. Click once or press RT. Regular tissue works at 1x, veins at 2x and arteries at 4x. Movement, aiming away, jumping, crossing to a different body part, getting brushed off or clicking again breaks the latch. Start laying a clutch to empty a full meal. The first egg frees the next meal. A full mosquito at the 100-egg cap stays full for that life. Insects have no sensory cones or vessels. Worms still support feeding.



Watch the last three seconds in third person at half speed as you choose your next trait. The replay holds briefly at the final hit and loops automatically. Short lives show only the time available. You can pick immediately. In the Windows preview the replay uses recorded poses, simplified scenery and a translucent swat overlay. Unreal records a low-resolution chase camera. Both keep the rolling history in memory.

After death, the adaptation and boost screens show an illustrated cause of death and a survival tip. The panel stays through rerolls and replacements. Royal Hatch rescues do not count as deaths.

Press Insert to visit the east neighborhood. Ten families follow daily schedules. Watch for school commutes in the morning and afternoon, cars along the road, afternoon pool laps, dog walks and lawn mowing. Storms can interrupt outdoor plans.

Alt+Enter switches between fullscreen and windowed play. F or holding Xbox Y for 0.45 seconds toggles automatic Skeeter-Time. Middle mouse works like Space. Tap to jump or gain height and hold to switch flight mode.

The original meadow score now blends into six arrangements for woodland, coast, river, mountains, desert and neighborhood. The regional parts recede during detection and Skeeter-Time. Run FirstBlood.exe soundtrack to render a 30-second Biomes.wav sample.


Extract the entire ZIP and open FirstBlood.exe on Windows. It includes the standalone OpenGL game. LaunchValley.cmd is for developers with Unreal 5.8 and its compiler toolchain installed.

Storms remain visible outside while you shelter. Listen for muffled rain, wind and blowing sand. Cover still protects your flight and body temperature.

## Wild Neighbors

Pick a founder. Tap Insert to cycle through Shoreline Villas, Market Street, Skyline Avenue, Cypress Fen, Bullfrog Pool, the school junction, the foothill cottages, the wild honey tree, the worm patch and the fishing bend. Follow the marked eastern road north to the beach or turn west at the junction for school and the old cabin road. Pupils leave after dusk.

H compares base and adaptive detail throughout the map. On Windows Ctrl+H hides the HUD and Ctrl+J toggles steady flight. J still tours the Macro Grove. The Windows renderer adds photo-derived skin texture, coat strands, leaf detail, bark and water shaders and speed-sensitive focus. Unreal uses a 32-component pool for nearby geometry and vertex colors. The original models are stylized.

The face at upper left shows the angriest awake human's irritation. Sight, noise, bites and illness build it up. Mobile people pursue you locally, then search the last place they saw you. Citronella drains energy. Violet traps draw you in. Dodge sideways when a spray line appears. Stay unseen and quiet for five seconds to start cooling off. Maximum irritation takes about 40 seconds total to clear. SKEETER-TIME appears above the danger direction.

Watch for bats at dusk. Fly near the little insects to see the food web in action. Of the new invertebrates only the worms accept a landing and a bite. Travel schedules vary by run. Eligible meadow and woodland animals take excursions, pause for danger or storms and return. Marine animals, gulls and habitat specialists stay local. Trips use steering offsets on existing routes, so obstacles can still clip a roaming animal.

For developers, the CSV files are already baked. On a clean 812-track base yard run Content/Yard/understory.js once, run it again with --extend, then run ecology.js and suburbs.js in that folder. Do not append those passes to the supplied baked world. Tests/SyncHabitat.js regenerates the shared Unreal behavior. FlightCheck.exe food-test, wing-test and hunt-test run focused tests. With MM_CAPTURE=1 use world and east for captures.

## Macro Vision demonstration

Choose your founder, then press J once to line up with the open fly-through in the valley. Boost with Shift or press J again to visit the coneflower, alder, sleeping fox, lily pond, dew web and palm in order. H switches between the simplest meshes and adaptive detail at the same position. V keeps its sensory function.

Five detail levels use distance to the subject bounds, with nominal boundaries at 0.39, 2.6, 6.5 and 19.5 metres. These correspond to 15, 100, 250 and 750 unmutated body lengths. Collision remains fixed. The display subjects have fixed poses. The Windows standalone adds textured shading, blended mesh transitions and near-focus blur that fades with speed and switches off during sensory vision. The Unreal prototype uses vertex colours sampled from the textures and discrete mesh transitions.

The baked assets are included. Developers can regenerate them with node Content/Yard/macro.js. Run Test.cmd for regression checks, then set MM_CAPTURE=1 and run FlightCheck.exe macro for seven pairs of captures. Clear MM_CAPTURE before running FlightCheck.exe grove-run for frame timings.

## Recess

Press Home to approach Meadow School or follow the paved road around the cabin garage. Fly through the front doors or the open playground entrance. Four pupils are in class and six run at recess until bad weather or night brings them inside.

Press O to face the open ocean from above the surf. L still goes to the beach. Look around the pier for octopuses and squid, then follow the dorsal fins and dolphin pod toward the two surfacing whales. Salt water is still hazardous. The ocean surface is opaque.

Tap LT or press V for sensory vision and G to hide or restore the cones. Gold shows sight, blue shows hearing. The outlines show maximum reach. Obstacles can block sight and muffle sound inside those limits. Left Ctrl quiets your approach. Deer have overlapping side views, hawks look forward, and owls become active around dusk. A sleeping animal can wake to noise or a bite. Night hunters patrol as daytime animals settle. Weather shortens detection ranges.

Wildlife uses local storm conditions and looks for nearby tree cover, rock shelves or water. Where cover is unavailable creatures hunker down locally. Routes and shelter motion are procedural and can clip through scenery. The school, coast and atmosphere share one simulation clock. K mutes all sounds including the storm and nighttime ambience.

The rotating hatch preview shows your projected primary and secondary colors. Interaction prompts sit along the bottom. In Skeeter-Time the main pulse has five rings. Smaller wakes follow up to eight moving subjects. The existing ripple setting controls both.

## Stormwing

Start at 4 PM. One full day takes 36 minutes of simulation time. Dusk arrives three minutes into a new game. F4 advances the clock to dusk for the 18-minute migration challenge.

The first meadow thunderstorm starts building after 55 seconds. Rain pulls you down and chills you. Blizzard gusts make the pass harder to climb. Sandstorms bring fierce crosswinds and amplify daytime heat and nighttime cold. Each region has its own repeating weather schedule with varying storm lengths. Land to escape drift. Get under a roof or rock shelf to block gusts and recover toward 74 F. Look east of the mountain spring and east of the oasis for rock shelters.

Press V for sensory vision. In settings, Sensory deprivation adjusts the scenery from full color at 0% to grayscale at 100% during sensory vision. Blood vessels and sensory cues keep their colors. Normal vision is unchanged.

## Fire and Ice

Fly inland away from the beach along negative Y. Press F11 repeatedly to visit Frostgate, the Crown, Thawpool and the Amber Sea oasis. The tour keeps your current temperature. Cross the divide through the low pass at X 0, or climb above the clouds. Look for snow foxes and pikas near the alpine spring, then fennecs and jerboas beyond the ridge. The hot spring and oasis are distinct egg nurseries.

The lowest meter marks body temperature from 40 to 110 degrees Fahrenheit. New lives start at 75. Orange borders on health and stamina show warming, blue shows cooling and pale borders indicate equilibrium. Effects depend on your current temperature. Warmth accelerates healing and stamina recovery by up to 25% and passive health loss by up to 43%. Cold cuts passive health loss by up to 43% and increases flight and dash costs by up to 56%. Direct impact and predator damage stay the same.

At either limit, the red line below the temperature gauge counts down 15 seconds to death. Leave the limit to cancel the countdown. Descend to the spring at (0, -150, 29) or seek the oasis at (24, -302, 2). Use F11 to tour the refuges. Desert nights are cooler during the migration challenge.

## Wild Memory

For vein alignment, land, scroll all the way into first person and look steeply down at your feet. The default walk is 200 mm/s. In first person, the arrow keys, WASD and left stick ease from full walk speed at 26 degrees down to 104.5 mm/s at 45 degrees and 9 mm/s at 64 degrees or steeper. These speeds assume normal body size and no boosts. The angle follows the surface under your feet. Release to stop immediately, then click to feed. Look up, zoom out or take off to regain speed. Explicit dashes and jumps remain available.

Watch the banks from Kingfisher Bridge. Hungry predators select targets by diet, distance and previous encounters. Animals steer within their home ranges, flee familiar threats earlier and seek out friends. Birds keep their flight paths and can change altitude. Smaller prey are absent for 12 to 20 seconds after capture and get a grace period on return. Birds and rodents escape from close calls. The animal carrying you cannot be taken.

Bites increase an individual's wariness. Nearby friends can learn from a bite too. Press V for a short callout when you witness a nearby catch. Comic captions use coral for warnings, mint for opportunities and yellow for general guidance.

Relationship scores and swarm wariness save to Saved/Habitat.txt about every 30 seconds of simulation and on normal exit. Keep the Saved folder when moving between versions. Active hunts and population timers start fresh on launch. Developers can regenerate the Unreal behavior header from FlightTest/Ecology.cs using node Tests/SyncHabitat.js.

## Glasswater

Follow the paved road from the garage, or take the dirt spur and rejoin it at Kingfisher Bridge. Press Y repeatedly to visit Glasswater Falls, the bridge, the tidal delta, the crocodile and the driveway. Watch for downwash at the falls and the crocodile's jaws. The spring pool and still backwater are separate nurseries.

Settle on a branch near the campsites and watch for a squirrel answering a woodpecker. Dogs spring forward, cats crouch and pounce, and crabs wave their claws. Nearby animals can answer each other after a short delay or shy away from a threat. Each has a quieter solo routine. Follow a flock over the river to the beach. Only gulls stay on the shore. There is exactly one black swan.

## Low Tide

Press L to fly in over the beach or U to visit the well. These shortcuts preserve your current life, stamina and nest. The beach starts at Y +88 m and the old stone well stands at X +36 m, Y +8 m.

Follow the footprints past the sleeping sunbathers. Skim through sandcastle tunnels, dodge the crabs, explore beneath the pier and land on bobbing sailboats. Gulls swoop over the tideline. Get clear of the salt spray close to the ocean surface to avoid losing health and energy. The ocean cannot support eggs.

Descend on the open side of the rope with Z. The water is 12 metres below the meadow. Slow down near the bottom, hold Space to land and hold E to lay a sac. The well counts as its own nursery for migration. Hold Space to take off and use Q to climb.

Find the tide amber, moon pearl and well star. Fly close to claim each once per generation. Each restores stamina and grants one extra mutation reroll at the next hatch, stacking with the egg bonus.

Auto Skeeter-Time now gives half the previous warning distance for existing hazards. Swats trigger halfway through the windup. Hard collision prediction looks ahead 70 ms. The stamina-based duration, actual swat reach and damage zones are unchanged. Explore through Nightmare all have double the previous drain, dash cost and impact damage, and half the recovery rate. Meal duration, vessel bonuses and egg timing remain unchanged.

## Sensory Vision

Press V to switch between the clear world and the sensory overlay. Both views keep natural colors. The overlay combines body heat, exhaled CO2, winding mint and amber scent strands, sight and hearing cones, and pulsating blood vessels. Scent marks the last 6.5 seconds of actual movement, even when V was off. Breath rises from the current mouth. Both curl and thicken at rest and drift in passing gusts. T filters heat, breath and scent. G filters cones. Detection and bite rewards stay active in both views.

| Target | Feeding rate | Overdrive |
| --- | ---: | ---: |
| Red artery, oxygen-rich | 4x | 16 seconds |
| Purple vein, oxygen-depleted | 2x | 8 seconds |
| Pink capillary or ordinary tissue | 1x | None |

The first artery or vein pierced per meal sets the boost and lightning color. The circulatory map is stylized. Close range reveals the fine capillary loops connecting paired supply and return branches. Run node Content/Yard/vascular.js after regenerating the yard to rebuild both the drawing and hit-test data.

## Overdrive

Use Left and Right or the D-pad to preview a trait, then press Enter or A to accept. In the standalone game you can also hover and click. Number keys still commit immediately. When the genome is full, highlight the slot to replace to see the resulting coat, size and wings.

Find a vessel with V, land, aim down and pierce it. Speed reaches 2.5x and returns to normal over the last two seconds. Hold Ctrl or LT for precision flight. A color-matched electrical border pulses more slowly as the boost expires. The original 160 BPM synth part follows the flight score at double time, reducing its level by up to 52% while leaving alerts audible. M controls both music layers. Test.cmd also writes a 12-second SurgeMix.wav example.

Rates below are relative to Explore in 0.18. Click Difficulty in Settings (Picture in Unreal) or use the D-pad. Saved/Difficulty.txt remembers your setting. Boost cost multiplies normal flight drain when moving at boost speed. Recovery applies to surface stamina and feeding. Each step also increases dash cost by 25% of baseline and impact damage by 15% of baseline.

| Difficulty | Passive health and flight drain | Extra boost factor | Recovery rate |
| --- | ---: | ---: | ---: |
| Explore | 2x | 1x | 50% |
| Scout | 3x | 1.3x | 44% |
| Hunter | 4.5x | 1.7x | 37.5% |
| Survivor | 7x | 2.2x | 30% |
| Nightmare | 10x | 3x | 22.5% |

## Afterglow

Skeeter-Time sends out paired teal and coral waves. Their position follows the incoming hand or a fast relative motion nearby. The Windows version also refracts the image along each wave. Turn ripples off separately from Auto Skeeter-Time in the gear menu or Unreal Controls.

K mutes or restores the current mix. B toggles mosquito sounds. M toggles music, including alerts and the death sting. Saved/Effects.txt remembers the individual audio and ripple settings. Master mute is temporary. Changing audio settings has no effect on stealth.

Trait colors repeat on the mosquito in third person. Jade chevrons indicate mobility, bronze scales resilience, violet spots stealth and turquoise stripes senses. Each active adaptation contributes three points and each boost level contributes two. The leading family determines the pattern. Another family supplies the accent, with band colors switching each generation. This appearance has no extra gameplay effect.

## Pulse

Hold Space or Xbox A for 0.34 seconds to switch between flying and landing. Shorter taps still jump or flap. Skeeter-Time does not lengthen the hold. You can hold through the first or second jump to take off.

With Sensory Vision active, aim at an exposed vessel after landing. Red arterial branches give 4x feeding, purple veins give 2x, and ordinary skin or fur gives 1x. The hit is determined at the moment of piercing. Turning off Sensory Vision does not disable these bonuses. The multiplier also speeds up healing and stamina recovery during the meal. At full size, an uninterrupted meal takes 5 seconds, 2.5 seconds or 1.25 seconds respectively for ordinary tissue, vein or artery. An awake human can feel an arterial bite outside the detection cones. Expect a faster scratch and a possible swat.

The heart shows health and retains the warm or cool outline. The bolt shows stamina. The egg cluster marks the iridescent egg charge meter.

## Sensory settings

Use the Sensory Vision checkbox in Windows or Controls > Sensory Vision in Unreal. Both builds remember the setting in Saved/HeatVision.txt.

F1 starts the valley flyover. Controller View still activates it. The scene generator rebuilds the circulation data from the same body parts used for gameplay. With MM_CAPTURE=1, FlightCheck.exe render thermal captures before, after and pulse frames.

## Wildflower tour

After choosing a founder, press F2 for the front door. Fly straight through to the back door or turn right into the stair hall. The master bedroom and nursery are upstairs. The attached brick garage opens toward the meadow. The three F5 challenges remain accessible.

Press F3 for the flower bank. Watch the bee near the scarlet blooms. The visual layer uses fewer nearby blades and ripple marks above 5.6 m/s, restores them below 4.8 m/s and adds the finest tier in Skeeter-Time. The tall flowers, trees and fine foliage are scenery. The water surface and web retain their original gameplay boundaries.

The snake is a safe feeding target. Bark skinks flee and orange-winged gliders can catch you at their mouths. Dogs patrol and visit other camps. Watch the cats for a full 36-second cycle to see them nap, prowl, jump onto the roof of a tent and roll over. Zoom out using the wheel or D-pad to see the alternating six-leg walk. Hold Shift to run.

## High Alert

Watch the red-shirted walker at the picnic blanket. The walkers turn, cross the grass, pause and retrace their steps. Seated campers sip drinks and check their surroundings. The direction of each face controls sight and hearing. Landing on a moving limb carries you with it.

A bite draws attention nearby. Leave before a scratch brushes you off. Sleepers stir more slowly. A second distinct bite can trigger Meadow Chills for 14 seconds. Sick campers slow down and detect you less easily. Repeated bites raise local suspicion, while swarm growth, discovered traits and later generations make the whole camp more watchful.

Listen for a low pulse as suspicion rises. It accelerates with sustained exposure and the incoming hand, even in Skeeter-Time. A one-second distorted sting marks death. Royal rescues skip it. M or D-pad right mutes the entire score. Rebuild the extra sounds with node Content/Yard/panic.js.

## Try shrinking first

1. Pick Pinhead with 1 or Xbox A on the first founder screen. Use 4 or X to browse the other founder sets.
2. Press F5 once for the window screen. Hold Ctrl and W, or LT and the left stick forward. Each F5 cycles to another opening and aligns you with it. It moves your mosquito without resetting your vitals.
3. At death, choose an adaptation, then your inherited boosts. Pinhead II upgrades the same slot. At 55%, try the zipper behind the first picnic tent and the bedroom door gap. Both require more clearance than the 75% body can manage.
4. Choose Velvet while either rank of Pinhead is equipped to form Mote. Press I for the hybrid journal.

The collider, insect, camera distance, near plane, feeding reach, landing distance and egg spacing scale together. A smaller body slows visual detection. Open air causes more drift. Precision flight or Heavywing counters the drift. A small meal fills sooner but gives you less total healing. Old sacs keep their size.

## Evolution

A new session starts with a founder. On death choose from three adaptations based on the cause, current traits, first pond and feeding history. Then select the usual boosts. Press 4 to reroll if available, then 4 to skip. At four active adaptations choose which to replace. Backspace or Xbox B cancels replacement. After four sacs, use the arrow keys or D-pad to highlight and P or Xbox Y to protect a slot. Losing a required trait turns its hybrid off.

| Pair | Hybrid | How to use it |
|---|---|---|
| Pinhead and Velvet | Mote | Hold precision flight for silence after a dash or boost wears off. |
| Heavywing and Springtail | Slingshot | Land on wood, wait a second and jump toward your target. |
| Echo and Threadlight | Puppeteer | Dash within four metres of a web to throw a decoy past it. Nearby predators temporarily ignore you. |
| Undertow and Mimic | Mirror | Stay still on water for a moment to vanish from sight while charging eggs. |

Second Skin saves one swat per life at the cost of your meal. Dreamdust puts nearby awake guards to sleep for seven seconds after you complete a meal. Their cooldown is 32 seconds. Repeated swats increase attention until you leave them alone. The last part of your previous flight appears briefly after you hatch. Feeding or dashing ends your two-second spawn protection.

Press F4 to start the optional 18-minute migration challenge. Lay a sac at three different nurseries before the timer ends. Success unlocks one extra founder selection in future sessions. The challenge spans deaths. Saved/Lineage.txt stores this unlock and the discovery record. I shows progress. Flight continues when the challenge ends.

Two sacs earn a reroll, four enable protection and seven grant a second adaptation selection. These are in addition to core boosts at 3, 6 and 10. The first ten sacs can be placed in 145 simulation seconds with ideal flight timing.


Press F1 or controller View to start a low pass from the west edge of the meadow. Use H to hide flight instruments, then roll the wheel back for the shoulder view. The F1 shortcut resets the current meal and vitals. Tab or Menu opens settings even with the HUD hidden.

## Living Swarm

Tap Space or Xbox A in flight to gain height. Hold for 0.34 seconds to leave flight and land on the closest surface within five body lengths, including the ceiling. Out of range you drop. Tap while grounded to jump. The orange arrow points toward danger during Skeeter-Time. AHEAD or BEHIND identifies the hemisphere.

Blue cones mark hearing on both sides of each awake human. Boosting and dashing attract attention. Holding Ctrl or LT reduces flight noise, as does cover. Stop moving on a surface for silence. Muting wing audio has no effect on detection. G or right stick toggles both sight and hearing overlays.

The iridescent bar fills in 10 simulation seconds flying or 20 on a surface. Hovering counts as flight. Changing mode preserves the fraction charged. Hold Space or A to land on water. Hold E or Xbox X when charged. A visible egg appears every half-second for five seconds. Release to pause. Resume at the same spot. The first egg anchors the nest, and completing all ten restarts the charge. Each life allows 100 eggs in ten sacs. Complete sacs count toward progression. No meal required. Leave one body length between sacs. Your last sac is your respawn point.

Each death grants one core boost plus an extra distinct pick at 3, 6 and 10 sacs that life. Choose 1-4 or use D-pad and A. Ten sacs also give the next generation one emergency return to the nest at half health. A rescue does not replenish the egg allowance.

At death, sacs join the permanent swarm in Saved/Swarm.txt. Each adds 1% flight endurance up to 50%. At 5, feeding restores health 30% faster. At 15, noise detection drops 20%. At 30, maximum Skeeter-Time grows to three seconds. Nest locations and chosen trait levels last for this session. Swarm-Design.md is the original design proposal. This README describes the shipped rules.

## Treetops tour

Press F6 to visit a squirrel and a woodpecker, F7 to fly to a bear by the western edge, or F8 to see the branching canopy. Each shortcut resets vitals and the current meal like C. For the screenshot framing set FOV to 75, turn off sense effects with T and hide instruments with H. The screenshots are from the Windows preview.

The meadow has 205 trees. Branches sway and leaves flutter. Eight squirrels cross between pairs of trees, woodpeckers peck in bursts and six bears patrol the edges. Aim at the body or head to feed. The generator in Content/Yard/woodland.js runs as part of generate.js.

Press F9 for a deer or F10 for a rabbit. Four deer and four rabbits live in separate clearings away from people and bear patrols.

## How to start

Extract the entire archive. On Windows double-click FirstBlood.exe for the compiled preview. Keep Content beside it.

- Windows UE 5.8. Double-click LaunchValley.cmd. It builds the editor module if absent, then launches game mode. Use BuildUnreal.cmd to rebuild after editing sources or to install missing dependencies. Close the previous Unreal window first.
- Apple silicon. This is source code. On a Mac with Unreal Engine 5.8 and Xcode including Metal tools installed, open Terminal in the extracted folder and run `bash BuildMac.sh`. Set UE58 to the engine installation directory if it isn't in /Users/Shared/Epic Games/UE_5.8. The script builds the Mac editor target and starts game mode.
- Steam Deck. The profile and controller controls are in Unreal. A cooked Windows build with Proton testing or a native Linux build is still needed for handheld deployment.
- Windows standalone preview. Play.cmd compiles and opens the independent lightweight OpenGL version. Press F1, H and mouse wheel back to reproduce the valley viewpoint. J toggles horizon stabilization. Its landscape is a separate artistic interpretation. Xbox input works in the Windows preview. The device and gyro menus apply to Unreal only.

## Picture

The automatic profile uses SteamDeck=1 or recognizable Deck GPU strings first, then Apple M4 family on Mac, then a laptop fallback for other Macs and selected integrated graphics. Other hardware defaults to Desktop. A manual selection overrides detection. The M4 profile includes M4 Macs beyond the Air. No RAM size is assumed.

Each entry lists target 3D render width and frame cap. Actual performance varies by device. The render scale stays between 40% and 100% of the current viewport width. The window retains its aspect ratio and UI resolution. A window smaller than the target uses native width. In-editor PIE skips global graphics changes. Use standalone game mode for testing.

| Device | Performance | Balanced (default) | Quality |
|---|---|---|---|
| Desktop | 1600 / 144 | 1920 / 120 | 2560 / 60 |
| M4 Air | 1280 / 60 | 1600 / 60 | 1920 / 30 |
| Steam Deck | 960 / 60 | 1152 / 60 | 1280 / 40 |
| Laptop | 1152 / 60 | 1440 / 60 | 1600 / 30 |

Battery saver caps at 30 FPS and limits render width to 1280 or 960 on Deck. On battery follows the platform power signal if available. Always forces the cap. Graphics affect shadows, post-processing, effects and the visible range of decorative grass. Collisions and gameplay remain identical. Banking defaults to four degrees. Set it to zero for a level camera. Motion blur is off.

## Controller and gyro

Connect an Xbox controller and focus the game window. The preview detects XInput devices automatically. Move with the left stick. Aim with the right. A jumps or holds for flight and landing. B dashes, X lays eggs, tapping Y cycles the seven cameras. LB/RB descend and ascend. Click the left stick for boost. Tap LT to toggle sensory vision (V). Hold LT longer than a quarter second for precision without changing vision. RT pierces. Use the D-pad left/right and A for mutation choices. During play, D-pad up/down adjusts zoom, left toggles the night arrangement and right mutes or restores music. Right stick click toggles vision cones. Menu opens settings. In the preview, use D-pad up/down to select any setting and left/right to adjust. Menu or B resumes. View resets the run position to the valley flyover.

In Unreal settings, select Picture, Controls or Gyroscope with LB/RB or Page Up/Down. D-pad or arrow keys select and adjust rows. B or Menu closes and saves. For precise FOV changes use the slider. Picture, look and motion preferences use Saved/FlightPreferences.txt. FOV and Skeeter-Time use separate files. The master mute lasts until the session ends.

Gyro starts off. Choose Native when the platform supplies rotation-rate events to Unreal. Tilt to check the motion indicator. Hold still and select Calibrate for 1.5 seconds. Hold LT gates gyro to the precision trigger. Adjust gain, switch Y/Z horizontal axis or invert vertical input as needed. Clear the bias when changing controllers.

If no motion arrives, a controller may need its own mapping. For Steam Input set the controller's gyro behavior to Gyro to Mouse, then choose Steam mouse in the game. That mode accepts ordinary mouse deltas and suppresses native gyro handling. Tune gain in Steam and mouse speed in Controls. The game cannot toggle an external Steam mapping. An external motion-capable controller and driver may be needed. A phone bridge is not included.

## Checks

The Windows UE 5.8 editor target compiled and linked. The Windows preview and standalone tuning tests ran locally. Neither the native game window, physical gyro hardware, Mac build nor Deck performance was verified. Tests/FlightTuningTest.cpp is a small C++20 executable with no engine dependencies.


## First flight
Press C for a practice view over the nearest picnic. Fly toward the red blanket, avoiding the web between the posts. The open strips beyond the camps are for high-speed flight. The original bedroom is still straight ahead from the starting pond. R returns to the latest spawn. C and R reset current health and meal progress.

* Mouse steers. WASD moves. Click mouse button 5 for forward cruise or 4 for reverse. Repeat the same button to alternate boost and normal speed. Click the opposite button once to stop and again to reverse. Q ascends, Z descends. Shift gives fast flight or running, Ctrl gives precision flight and X dashes.
* Hold Space to drop or attach. Release and hold to fly again. Tap on a surface to jump, or tap twice for a double jump.
* Wheel back for six third-person distances, forward for first person. Esc opens Windows settings. Tab opens Unreal settings. Drag the horizontal FOV slider from 75 to 130 degrees, reset to 105. Both tests use Saved/FOV.txt and Saved/Skeeter.txt.
* Auto Skeeter-Time starts enabled. Switch it off in settings. An imminent swat, predicted hard collision or nearby predator or web can slow simulation to 16% speed for up to 2.5 seconds depending on stamina, followed by a cooldown. Look input stays live. Proximity checks can trigger early and cannot guarantee a save.
* Hold Space to land on exposed skin or fur. Stop moving and aim down within about 26 degrees of the surface beneath your feet. The mint indicator means you can click once to pierce. You can release the mouse button. Click again, move, look away or jump to detach. The progress bar tracks the portion of the meal consumed across bites. The coaching text retires after three complete meals in a session. Watch the amber awareness bar for a possible swat. Escape at least 26 cm from the attack point. Return to finish the meal.
* Look down to see each golden egg sac. The newest one sets your spawn.
* B toggles buzzing. Five synthesized wing loops respond to hovering, movement, boost, feeding and slow motion. Six synchronized stereo music layers adapt to flight, walking, detection, Skeeter-Time, surging and night flight. M mutes the music independently. N selects the night arrangement during flight without changing the sky. The original instrumental loops are included and can be rebuilt with node Content/Yard/score.js and node Content/Yard/surge.js. Run node Content/Yard/generate.js and node Content/Yard/shore.js to rebuild world data.

On Explore before upgrades, health lasts 15 minutes without feeding. A full stamina bar lasts 3 minutes 45 seconds in flight. Recovering from empty takes 4 minutes stopped, 10 minutes walking or 20 minutes running. An ordinary full meal restores half a bar. Timings use simulation time.

## Meadow senses

In V mode, press G to show or hide the scanning vision cones (right stick click in Unreal). T toggles windblown CO2 and red pulses on nearby creatures. These display switches leave detection active. All tracked subjects emit both cues. A glow can also mark danger. You can feed on humans, dogs, cats, squirrels, woodpeckers, bears, deer and rabbits.

Each of the eight awake humans scans independently. Stay behind them or break sight behind solid cover to lose attention. The amber bar shows the highest awareness. Moving fast and flying close inside the cone attract attention. Stealth slows detection. Vision reaches 3.6 metres. At full awareness a human can start a swat within 1.18 metres if you are still visible. Sleeping humans have no vision cone.

Roll back and tap Space on a surface to see the body pitch, legs tuck and wings flare. Tap again in midair to repeat the animation. In first person the proboscis bobs.

## Scope
The meadow connects four picnic camps, a cabin, ponds, the coast and a deep well. Rounded models have denser visible geometry with separate simple collision shapes. Predator and web hazards use proximity. Articulated swats, chemical scent simulation, temperature, full run saves and human patrols remain future work. A photographic palm cutout follows the strike in screen space. It is a visual effect with no separate collision. Grass detail and trail effects vary between renderers. Unreal uses the Entry map and constructs scenery at runtime. One metre is 1,000 Unreal units.

Test.cmd runs Windows-only checks. Set MM_CAPTURE=1 to write 15 camera test frames. FlightCheck.exe render camp uses the picnic viewpoint. The deterministic node scripts generate.js, insect.js and buzz.js in Content/Yard reproduce the included CSV and wing effects. No Node installation is needed to play.







