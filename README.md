# The Sound of Silence

A point-and-click psychological horror prototype. Alex Graves returns to his mother's apartment after her funeral.

## Open and play

1. In Unity Hub, add the folder containing this README. It targets Unity **6000.6.8f1** and uses the Built-in Render Pipeline.
2. Open **Assets → Scenes → Apartment**, switch to the **Game** tab, and press **Play**.
3. Select **Start** to read the prologue, then **Enter apartment**. Click objects to examine them, and open **Notebook** to review Alex's observations.

Objects can be examined in any order. The player submits a deduction with two observations and an explanation. Each of the first two wrong deductions darkens the room further. The second plays a whisper and reveals peeling paint and cracks. On the third wrong deduction, the plant wilts, the room briefly goes fully black, and only muffled rain remains. The loss screen shows the ruined apartment with its lamp off and offers a fresh attempt. After a correct deduction, **Front door** reveals the daylight win screen. Select **Step into the hallway** to continue. Hallway can replay the apartment.

## Where to edit in Unity

Open the project from Unity Hub, then use the **Project** window in the Unity Editor. If the Project window is hidden, open **Window → General → Project**. Stop Play Mode before editing the scene.

| To change | Open in the Project window |
| --- | --- |
| Apartment or hallway scene | **Assets → Scenes → Apartment** or **Hallway** |
| Default apartment photo | **Assets → Art → Apartment → Resources** |
| Envelope, lamp timer, and keys | **Assets → Art → Apartment → Resources → Props** |
| Menu music, rain, and whisper clips | **Assets → Audio → Resources → ApartmentAudio** |
| Shared colors, fonts, and button style | **Assets → Scripts → DetectiveUi** |
| DOTween timing for panels, room changes, keys, and endings | **Assets → Scripts → Apartment → Presentation → ApartmentTransitions** |
| DOTween Free package | **Assets → Plugins → Demigiant → DOTween** |
| Title, prologue, and clickable areas | **Assets → Scripts → Apartment → ApartmentGame** |
| Clue text, correct deduction, and loss rules | **Assets → Scripts → Apartment → MemoryJourney** |
| Hallway ending and replay button | **Assets → Scripts → Hallway → HallwayArrival** |

To replace the photo, import your image into **Assets → Art → Apartment**. Open the **Apartment** scene, select **Apartment Bootstrap** in the **Hierarchy**, and drag your image into **Background** in the **Inspector**. Save the scene. If the objects moved in the new photo, update their rectangles in `DrawHotspots` in **ApartmentGame.cs**. The rectangles use fractions of the photo's width and height, measured from its top-left corner.

Photography by [Maximilian Bungart](https://unsplash.com/photos/a-dimly-lit-living-room-with-a-couch-and-lamp-8l2iWXLbxnQ), used under the [Unsplash License](https://unsplash.com/license).

The title and prologue loop [The Darkest Place by NaturesEye](https://pixabay.com/music/ambient-the-darkest-place-120191/) at a low volume, with rain underneath. The same rain loop continues through the apartment, blackout, daylight, and hallway. Wrong theories make it lower and more muffled. A correct theory makes it softer and clearer. The whisper fades in and out during its single playback and cuts off at blackout. The door sound plays once.

The [Courier Prime](https://github.com/google/fonts/tree/main/ofl/courierprime) and [IM Fell English](https://github.com/google/fonts/tree/main/ofl/imfellenglish) fonts and their SIL Open Font Licenses are in **Assets → UI → Resources → Fonts**.

## How to see the transitions

1. Open the **Apartment** scene, press **Play**, and enter the apartment. Open **Notebook** or click the lamp. The panel rises slightly and fades in while the room behind it dims.
2. Submit a wrong theory to see the light ease down. On the second wrong theory, the walls fade into the peeling version and the whisper plays as the change settles.
3. Submit a third wrong theory to see the plant wilt, the light go out, and the ruined-room screen appear. The whisper cuts out and the rain stays low and muffled.
4. Select **Try again**, solve the deduction, and watch for the keys fading in beside the bust. Click **Front door** to hear it open before the room fades to daylight.

The free Asset Store edition of DOTween lives at **Assets → Plugins → Demigiant → DOTween**. The game uses its core tweens and sequences. The unused uGUI and 2D physics modules are disabled in `Assets/csc.rsp`, so the project can keep its current IMGUI setup.

**BungartApartmentColor.png** is the starting background. **BungartApartmentAged.png** is an AI-assisted edit with peeling paint, exposed plaster, and cracks that fades in after the second wrong theory. Both versions and the original monochrome photograph are in the same folder.

The envelope is tucked into the sofa seam in an AI-assisted edit of the apartment photo. The normal room uses that complete image. **EnvelopePatch** in **ApartmentGame.cs** is used to blend the paper into the later room states, and **EnvelopePlacement** sets the clickable area. The keys use a transparent PNG made from a photo reference. Inspecting the lamp opens a separate close-up of the timer.

### Prop photo credits

- Envelope source photo by [Kelly Sikkema](https://unsplash.com/photos/a-white-envelope-with-a-merry-christmas-message-on-it-xfyffYwvFYQ), used under the [Unsplash License](https://unsplash.com/license). The card and background were removed and the envelope was shown closed.
- Key photo by [Alejandro Navarro López](https://commons.wikimedia.org/wiki/File:Llaves_casa.jpg), [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The background was removed and the viewing angle adjusted.
- The lamp timer close-up is an AI-assisted illustration based on the apartment reference. The earlier prototype used a [timer photo by Zenhydro](https://commons.wikimedia.org/wiki/File:Ipower_24_Hour_Plug-in_Mechanical_Electric_Outlet_Timer.jpg), [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/).
