# Mosquito Man 0.9 / Treetops

Press V or controller View to start a low pass from the west edge of the meadow. Use H to hide flight instruments, then roll the wheel back for the shoulder view. The V shortcut resets the current meal and vitals. Tab or Menu opens settings even with the HUD hidden.

## Treetops tour

Press F6 to visit a squirrel and a woodpecker, F7 to fly to a bear by the western edge, or F8 to see the branching canopy. Each shortcut resets vitals and the current meal like C. For the screenshot framing set FOV to 75, turn off sense effects with T and hide instruments with H. The screenshots are from the Windows preview.

The meadow now has 197 trees. Land on the limbs or use them as cover. Eight squirrels and eight woodpeckers share eight perch trees. Six brown bears stand around the perimeter. These new animals stay in place and emit CO2 and red pulses. Aim at the body or head to feed. The generator in Content/Yard/woodland.js runs as part of generate.js.

## How to start

- Windows UE 5.8. Double-click LaunchValley.cmd. It builds the editor module if absent, then launches game mode. Use BuildUnreal.cmd to rebuild after editing sources or to install missing dependencies. Close the previous Unreal window first.
- Apple silicon. This is source code. On a Mac with Unreal Engine 5.8 and Xcode including Metal tools installed, open Terminal in the extracted folder and run `bash BuildMac.sh`. Set UE58 to the engine installation directory if it isn't in /Users/Shared/Epic Games/UE_5.8. The script builds the Mac editor target and starts game mode.
- Steam Deck. The profile and controller controls are in Unreal. A cooked Windows build with Proton testing or a native Linux build is still needed for handheld deployment.
- Windows standalone preview. Play.cmd compiles and opens the independent lightweight OpenGL version. Press V, H and mouse wheel back to reproduce the valley viewpoint. J toggles horizon stabilization. Its landscape is a separate artistic interpretation. Xbox input works in the Windows preview. The device and gyro menus apply to Unreal only.

## Picture

The automatic profile uses SteamDeck=1 or recognizable Deck GPU strings first, then Apple M4 family on Mac, then a laptop fallback for other Macs and selected integrated graphics. Other hardware defaults to Desktop. A manual selection overrides detection. The M4 profile includes M4 Macs beyond the Air. No RAM size is assumed.

Each entry lists target 3D render width and frame cap. These are settings, not performance measurements. The render scale stays between 40% and 100% of the current viewport width. The window retains its aspect ratio and UI resolution. A window smaller than the target uses native width. In-editor PIE skips global graphics changes. Use standalone game mode for testing.

| Device | Performance | Balanced (default) | Quality |
|---|---|---|---|
| Desktop | 1600 / 144 | 1920 / 120 | 2560 / 60 |
| M4 Air | 1280 / 60 | 1600 / 60 | 1920 / 30 |
| Steam Deck | 960 / 60 | 1152 / 60 | 1280 / 40 |
| Laptop | 1152 / 60 | 1440 / 60 | 1600 / 30 |

Battery saver caps at 30 FPS and limits render width to 1280 or 960 on Deck. On battery follows the platform power signal if available. Always forces the cap. Graphics affect shadows, post-processing, effects and the visible range of decorative grass. Collisions and gameplay remain identical. Banking defaults to four degrees. Set it to zero for a level camera. Motion blur is off.

## Controller and gyro

Connect an Xbox controller and focus the game window. The preview detects XInput devices automatically. Move with the left stick. Aim with the right. A jumps or holds for flight and landing. B dashes, X lays eggs, Y cycles the five cameras. LB/RB descend and ascend. Click the left stick for boost, LT for precision and RT to pierce. Use the D-pad left/right and A for mutation choices. During play, D-pad up/down adjusts zoom, left toggles the night arrangement and right mutes or restores music. Right stick click toggles vision cones. Menu opens settings. In the preview, use D-pad up/down to select sensitivity, FOV or Skeeter-Time and left/right to adjust. Menu or B resumes. View resets the run position to the valley flyover.

In Unreal settings, select Picture, Controls or Gyroscope with LB/RB or Page Up/Down. D-pad or arrow keys select and adjust rows. B or Menu closes and saves. For precise FOV changes use the slider. Picture, look and motion preferences use Saved/FlightPreferences.txt. FOV and Skeeter-Time use separate files. Buzz mute lasts until the session ends.

Gyro starts off. Choose Native when the platform supplies rotation-rate events to Unreal. Tilt to check the motion indicator. Hold still and select Calibrate for 1.5 seconds. Hold LT gates gyro to the precision trigger. Adjust gain, switch Y/Z horizontal axis or invert vertical input as needed. Clear the bias when changing controllers.

If no motion arrives, a controller may need its own mapping. For Steam Input set the controller's gyro behavior to Gyro to Mouse, then choose Steam mouse in the game. That mode accepts ordinary mouse deltas and suppresses native gyro handling. Tune gain in Steam and mouse speed in Controls. The game cannot toggle an external Steam mapping. An external motion-capable controller and driver may be needed. A phone bridge is not included.

## Checks

The Windows UE 5.8 editor target compiled and linked. The Windows preview and standalone tuning tests ran locally. Neither the native game window, physical gyro hardware, Mac build nor Deck performance was verified. Tests/FlightTuningTest.cpp is a small C++20 executable with no engine dependencies.


## First flight
Press C for a practice view over the nearest picnic. Fly toward the red blanket, avoiding the web between the posts. The open strips beyond the camps are for high-speed flight. The original bedroom is still straight ahead from the starting pond. R returns to the latest spawn. C and R reset current health and meal progress.

* Mouse steers. WASD moves. Q ascends, Z descends. Shift gives fast flight or running, Ctrl gives precision flight and X dashes.
* Hold Space to drop or attach. Release and hold to fly again. Tap on a surface to jump, or tap twice for a double jump.
* Wheel back for four shoulder distances, forward for first person. Esc opens Windows settings. Tab opens Unreal settings. Drag the horizontal FOV slider from 75 to 130 degrees, reset to 105. Both tests use Saved/FOV.txt and Saved/Skeeter.txt.
* Auto Skeeter-Time starts enabled. Switch it off in settings. An imminent swat, predicted hard collision or nearby predator or web can slow simulation to 16% speed for up to 2.5 seconds depending on stamina, followed by a cooldown. Look input stays live. Proximity checks can trigger early and cannot guarantee a save.
* Hold Space to land on exposed skin or fur. Stop moving and aim down within about 26 degrees of the surface beneath your feet. The mint indicator means you can click once to pierce. You can release the mouse button. Click again, move, look away or jump to detach. The progress bar tracks five cumulative seconds of feeding. The coaching text retires after three complete meals in a session. Watch the amber awareness bar for a possible swat. Escape at least 26 cm from the attack point. Return to finish the meal.
* After a meal land on a pond and press E. The next generation starts above that pond. After death press 1 for speed, 2 for health, 3 for agility, or 4 for stealth. Traits and nests persist during the current session only.
* B toggles buzzing. Five synthesized wing loops respond to hovering, movement, boost, feeding and slow motion. Five synchronized stereo music layers adapt to flight, walking, detection, Skeeter-Time and night flight. M mutes the music independently. N selects the night arrangement during flight without changing the sky. The original instrumental loops are included and can be rebuilt with node Content/Yard/score.js.

Base health lasts 30 minutes without feeding. A full stamina bar lasts 7 minutes 30 seconds in flight. Recovery rates and collision damage are unchanged. Timings use simulation time.

## Meadow senses

Press G to show or hide the scanning vision cones (right stick click in Unreal). T toggles windblown CO2 and red pulses on nearby creatures. These display switches leave detection active. All 75 subjects emit both cues. A glow can also mark danger. You can feed on humans, dogs, cats, squirrels, woodpeckers and bears.

Each of the eight awake humans scans independently. Stay behind them or break sight behind solid cover to lose attention. The amber bar shows the highest awareness. Moving fast and flying close inside the cone attract attention. Stealth slows detection. Vision reaches 3.6 metres. At full awareness a human can start a swat within 1.18 metres if you are still visible. Sleeping humans have no vision cone.

Roll back and tap Space on a surface to see the body pitch, legs tuck and wings flare. Tap again in midair to repeat the animation. In first person the proboscis bobs.

## Scope
The 240 by 180 metre field contains four picnic camps, a bedroom, five water locations and patrolling birds. People and ground animals stay in place. Rounded models have denser visible geometry with separate simple collision shapes. Predator and web hazards use proximity. Ground animal movement, articulated swats, chemical scent simulation, temperature, inherited saves and human patrols remain future work. A photographic palm cutout follows the strike in screen space. It is a visual effect with no separate collision. Grass detail and trail effects vary between renderers. Unreal uses the Entry map and constructs scenery at runtime. One metre is 1,000 Unreal units.

Test.cmd runs Windows-only checks. Set MM_CAPTURE=1 to write 15 camera test frames. FlightCheck.exe render camp uses the picnic viewpoint. The deterministic node scripts generate.js, insect.js and buzz.js in Content/Yard reproduce the included CSV and wing effects. No Node installation is needed to play.






