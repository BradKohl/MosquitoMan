# MOSQUITO MAN / FIRST BLOOD
## Windows flight test 0.2

Extract the whole archive before playing. Double-click Play.cmd on 64-bit Windows with .NET Framework 4.x and desktop OpenGL. It builds FirstBlood.exe locally and launches it. Close the game before rebuilding. The standalone flight test is written in C# and uses OpenGL. It runs independently of Unreal.

### First flight

1. Hold W for about five seconds without turning. The opening lines up with the original camera angle. Follow the gold and blue trail through the window. Use Ctrl to brake into precision flight.
2. Find the exposed tan arm on the near side of the teal blanket. Hover just above it, aim down and hold the left mouse button for five seconds. Watch the window title for progress.
3. When the hand drops, strafe or dash at least 26 cm from the bite point. The escape window lasts 0.25 to 2.5 seconds depending on stamina.
4. Fly back out. The blue pond is on your left as you leave the house. Hold Space to drop onto it, release, then press F to lay eggs. The title shows eggs and generation during the session.

### Camera

Scroll back through four shoulder distances. Scroll forward to return to the original first-person view. A wall can temporarily shorten the camera distance. The character stays at the same position when you scroll. The wings and legs are visual only. Both targets share the model in Content/Yard/insect.csv.

### Controls

- Mouse steers. W A S D move. E rises and Q descends.
- Shift accelerates or runs. Ctrl slows flight. X dashes forward or sideways with A or D.
- Hold Space for 170 ms to drop or attach. Release before pressing again. Tap once or twice on a surface to jump. Hold through a jump to fly.
- Approach a wall or ceiling at low speed and hold Space near contact. The camera aligns to the surface in the standalone test. Corners are experimental.
- Escape opens settings and releases the cursor. Use the gear or Resume to return. R resets. Alt+F4 exits.

### Scope and testing

This is a low-poly movement study with an enlarged collision radius, static scenery and abstract host geometry. The trail is animated along a fixed path. The swat is a timed escape challenge, without global time dilation or perception AI. The bar border indicates indoors or outdoors. Temperature, evolution, persistent inheritance, eye tracking, audio, additional maps and real wind simulation are pending. The two builds have separate movement implementations and share the level and mosquito model data. The Unreal version currently has a simpler HUD and lacks the settings panel, grass, trail and visible hand.

Test.cmd builds a console test for flight, health, recovery, landing, feeding, egg deposition, the starting route, impacts and OpenGL context creation. Set MM_CAPTURE=1 before running to save all five frames as capture0.png through capture4.png.

### Unreal Engine 5.8 source

BuildUnreal.cmd checks for MSVC and a Windows SDK and requests installation of missing tools via the Microsoft installer. Run it from your normal Windows desktop and approve the Microsoft prompt. It invokes the installed engine and launches the project in game mode after a successful editor build. It needs the Unreal C++ toolchain, Visual Studio C++ game development tools and a Windows SDK. Set UE58 if your engine is outside the default Epic Games folder. This target has not been compiled or playtested. The map is assembled at runtime from Content/Yard/yard.csv on the engine Entry map. Hit Play if opening the project in the editor. One metre in the yard corresponds to 1,000 Unreal units. Run node Content/Yard/generate.js only to regenerate the deterministic yard. The CSV is already included.

For the next pass, compare turn response, braking distance, wall transitions and feeding reach on the same route in both builds before tuning art or increasing map size.

