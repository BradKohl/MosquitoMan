# Mosquito Man / Meadow flight test 0.5

Extract the complete folder on Windows. Play.cmd builds and starts the C# OpenGL test. BuildUnreal.cmd checks prerequisites, requests the Microsoft installer if needed, then builds the native UE 5.8 editor target and starts game mode. Both read the same field geometry. They have separate movement, rendering and input code. Screenshots are from the Windows test.

## First flight
Press C for a practice view over the nearest picnic. Fly toward the red blanket, avoiding the web between the posts. The open strips beyond the camps are for high-speed flight. The original bedroom is still straight ahead from the starting pond. R returns to the latest spawn. C and R reset current health and meal progress.

* Mouse steers. WASD moves. Q ascends, Z descends. Shift gives fast flight or running, Ctrl gives precision flight and X dashes.
* Hold Space to drop or attach. Release and hold to fly again. Tap on a surface to jump, or tap twice for a double jump.
* Wheel back for four shoulder distances, forward for first person. Esc opens Windows settings. Tab opens Unreal settings. Drag the horizontal FOV slider from 75 to 130 degrees, reset to 105. Both tests use Saved/FOV.txt and Saved/Skeeter.txt.
* Auto Skeeter-Time starts enabled. Switch it off in settings. An imminent swat, predicted hard collision or nearby predator or web can slow simulation to 16% speed for up to 2.5 seconds depending on stamina, followed by a cooldown. Look input stays live. Proximity checks can trigger early and cannot guarantee a save.
* Hold Space to land on exposed skin or fur. Stop moving and aim down within about 26 degrees of the surface beneath your feet. The mint indicator means you can click once to pierce. You can release the mouse button. Click again, move, look away or jump to detach. The progress bar tracks five cumulative seconds of feeding. The coaching text retires after three complete meals in a session. A human starts to swat after roughly 2.3 seconds nearby. Escape at least 26 cm from the attack point. Return to finish the meal.
* After a meal land on a pond and press E. The next generation starts above that pond. After death press 1 for speed, 2 for health, 3 for agility, or 4 for stealth. Traits and nests persist during the current session only.
* B toggles buzzing. Five synthesized wing loops respond to hovering, movement, boost, feeding and slow motion. An optional user-supplied PCM WAV in Content/Yard/Meadow.wav plays on loop on Windows if the system multimedia driver supports it. Music is not bundled.

Base health lasts 30 minutes without feeding. A full stamina bar lasts 7 minutes 30 seconds in flight. Recovery rates and collision damage are unchanged. Timings use simulation time.

## Scope
The 240 by 180 metre field contains four picnic camps, a bedroom, five water locations and patrolling birds and stationary low-poly animal and human models. Hazards and human attacks use proximity and timers. Ground animal movement, articulated swats, dynamic scent simulation, temperature, inherited saves and full stealth AI remain future work. Grass detail, the hand representation and trail effects vary between renderers. Unreal uses the Entry map and constructs scenery at runtime. One metre is 1,000 Unreal units.

Test.cmd runs Windows-only checks. Set MM_CAPTURE=1 to write 15 camera test frames. FlightCheck.exe render camp uses the picnic viewpoint. The deterministic node scripts generate.js, insect.js and buzz.js in Content/Yard reproduce the included CSV and wing effects. No Node installation is needed to play.


