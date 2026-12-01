# Saul – Character Animation Demo

A Unity 6 demo of Saul, a character I created in MakeHuman, rigged and animated in Blender, and brought into Unity. He can idle, walk, run, wave and jump, leaves footstep sounds and dust as he moves, and turns into a ragdoll when you click on him or run him into a pillar. The demo covers an animation state machine, a blend tree, meta channels (animation events) and an animated-to-ragdoll transition.

![Saul in the scene](<docs/1 - scene.png>)

## Demo video

[![Watch the demo](<docs/8 - VideoThumbnail.png>)](<docs/7 - DemoVideo.mkv>)

The video shows walking, running, waving, jumping, the footstep dust, clicking Saul to knock him down, running into the pillar, and the Stand Up button.

## Running it

1. Open the project in Unity 6.0 and let it import.
2. Open `Assets/Scenes/SampleScene`.
3. Press Play.

| Key | Action |
|---|---|
| W A S D | Walk (relative to the camera) |
| Hold Left Shift | Run |
| E | Wave |
| Space | Jump |
| Left-click on Saul | Knock him down (ragdoll) |
| Walk into the pillar | Knock him down (ragdoll) |
| Stand Up button or G | Stand back up |
| Right-click + drag / scroll | Orbit / zoom the camera |
| R | Reset the scene |

## Work completed

- Created Saul in MakeHuman with a suit, shoes, hair, eyebrows and eyelashes.
- Rigged him in Blender with Rigify, then simplified the rig to a clean 22-bone game skeleton.
- Created four animations in Blender: Idle, Walk, Run and Wave.
- Imported him into Unity as a Humanoid and retargeted the Starter Assets jump animations onto him.
- Built a five-state Animator Controller with a locomotion blend tree.
- Added animation events for footstep sounds, dust particles and a landing sound.
- Built a ragdoll that is triggered by clicking or by running into a pillar, with a Stand Up button to recover.
- Placed everything in the Unity Starter Assets environment with an orbiting third-person camera.

## Character and rigging

Saul was made in MakeHuman and exported without a skeleton, so I could build the rig myself. In Blender I added Rigify's human metarig, lined each bone up with his joints, removed the face bones (Unity's Humanoid system doesn't use them) and set every arm and leg to one segment, so each limb has two bones. I bound the mesh with automatic weights and checked the elbows and knees bend cleanly.

Rigify's generated rig has hundreds of control and helper bones, which don't export well to a game engine. I kept only the deform bones as a simple 22-bone skeleton (Hips, Spine, Chest, UpperChest, Neck, Head, Shoulder, UpperArm, Forearm, Hand, Thigh, Shin, Foot, Toe), merged the fingers into the hands, and scaled him to real-world size (about 1.7 m) so Unity's physics behaves correctly.

![Saul in Blender](<docs/6 - BlenderModel.png>)

## Animation clips

I keyframed four clips in Blender, each as its own Action. The walk and run cycles are built from contact and passing poses for each leg, with the hips dipping on contact, the arms swinging opposite to the legs, and the last key matching the first so they loop smoothly. The run uses bigger angles, a forward lean and bent elbows. The idle is a slow breathing and weight-shift loop, and the wave raises the right arm and waves it side to side.

Idle, Walk and Run loop; Wave plays once. The cycles are made in place, so the PlayerController script controls how fast he moves.

## Importing into Unity

Everything comes into Unity as one file, `Saul_Unity.fbx`: the meshes, skeleton, textures and all four clips. Its Rig is set to **Humanoid**, so Unity builds an Avatar that maps my bones onto its standard human body. Because humanoid animation is stored as muscle movement rather than exact bone positions, animation made for one humanoid can play on another. This is how the Starter Assets JumpStart, InAir and JumpLand clips play on Saul.

## Animation state machine

`SaulAnimatorController` has five states. **Locomotion** is the default state and holds the blend tree. **Wave** is my Blender clip. **Jump**, **InAir** and **Land** are the retargeted Starter Assets clips.

The states are driven by four parameters set from my PlayerController script: **Speed** (a float for idle, walk and run), **Wave** and **Jump** (triggers set by the E and Space keys) and **Grounded** (a bool that moves him from InAir to Land when he touches the ground).

Transitions into an action have Has Exit Time turned off, so they react the moment the key is pressed. Transitions back to Locomotion use exit time, so the wave or landing finishes before he moves again.

![Animator Controller](<docs/2 -AnimationStateMachine.png>)

## Blend tree

The Locomotion state is a 1D blend tree driven by **Speed**: Idle at 0, Walk at 1 and Run at 2. Between those values Unity mixes the clips, so Saul eases from standing to walking to running instead of snapping. The PlayerController sets Speed with a small damping value, so the change is smoothed over a fraction of a second.

![Blend tree](<docs/3 - blendTree.png>)

## Meta channels

I used animation events, which are markers on a clip that call a function at an exact moment. The Walk and Run clips have an event on each foot contact that calls `Footstep`, which plays a random footstep sound and spawns a dust puff at that foot. The Starter Assets landing clip calls `OnLand`, which plays a landing sound.

While walking and running blend together, both clips fire their events, which would cause doubled footsteps. The FootstepEffects script checks each event's blend weight and ignores the weaker clip.

![Events on the Walk clip](<docs/4 - metachannels1.png>)

## Ragdoll

The ragdoll was built with Unity's Ragdoll Wizard, which added a Rigidbody, a collider and a Character Joint to eleven of Saul's bones. While he is animated, the rigidbodies are kinematic and the limb colliders are off. The RagdollController switches them on and turns off the Animator and movement scripts when he is knocked down.

He can be knocked down in two ways:

1. **Clicking on him.** A ray is fired from the camera through the mouse position, and if it hits Saul he falls.
2. **Running into the pillar.** The Character Controller detects the hit and checks for the Pillar tag.

Both push the body part nearest the hit, so he falls in the direction he was struck. The **Stand Up** button (or G) puts every bone back into its saved starting pose, moves him to where he fell and turns animation back on.

![Ragdoll](<docs/5 - Ragdoll.png>)

## Scripts

- `PlayerController` reads the keyboard, moves Saul and sets the Animator parameters.
- `FootstepEffects` receives the animation events and plays the sounds and dust.
- `RagdollController` switches the ragdoll on and off and handles the click, the pillar and standing up.
- `CameraOrbit` follows Saul; right-drag to orbit and scroll to zoom.

## Credits

- **MakeHuman**: the base character, clothes and textures.
- **Blender and Rigify**: rigging and animation.
- **Unity Starter Assets – Third Person (Unity Technologies, Asset Store)**: the environment, the JumpStart, InAir and JumpLand animations, and the footstep and landing sounds. Not my work, used under the Asset Store licence.

## Reflection

Before this project I had never used Blender or rigged a character before, so the whole process of building the character and getting it moving in Unity was new to me. It showed me how the different parts work together, the state machine decides which animation plays, the blend tree moves between idle, walking and running. the animation events tie the sounds and dust to the footsteps, and the ragdoll hands the character over to physics.

The biggest problem I had was the rig. At first it wouldn't move properly, and the rigging process turned out to be very specific: every bone has to be lined up with the right joint and set up the right way, or the character doesn't move correctly in Unity. The character often would move horizontally or at an angle when I wanted it to go straight and it took me a while to figure out the way to fix it.

Blend trees were also new to me. I hadn't used them before, but once I saw how one value could smoothly change the character from standing to walking to running, it made sense why they're used instead of switching between separate animations.

The part I enjoyed most was the ragdoll, because it's something I had never done before. It was satisfying to click on the character, or run him into the pillar, and watch him collapse with physics, then press a button to get him back up.

If I was to redo the project or continue on with it I would add a properly made get up animation rather than have him just jolt up to standing again. I could also add more options to UI to make it show speed or what state is active at that moment.

AI Assistance: I used claude to help smooth out my early animations as I felt they were originally very stiff. I also used it for the basic scripts and to help me understand the various systems better(blend trees).
