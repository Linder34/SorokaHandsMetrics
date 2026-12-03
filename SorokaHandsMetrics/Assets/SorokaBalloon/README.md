# Soroka Stage 1 balloon

One reusable balloon prefab, six color overrides in SorokaRehabScene.

## In Unity

- Open `Assets/Scenes/SorokaRehabScene.unity`. If it was already open when the files changed, reload the scene from disk after resolving any unsaved work.
- Select any Stage1 balloon and change **Balloon Pop > Balloon Color** in the Inspector.
- At runtime, call `balloon.GetComponent<BalloonPop>().SetColor(Color.blue)` to recolor the intact balloon and fragments together.
- Start Stage 1 normally. In Instant mode, fingertip contact triggers the burst. In Hold mode, the existing required hold duration still applies.
- The original Stage1 pop sound is retained. No new audio is introduced.
- To preview without hand tracking: enter Play Mode, activate a balloon, and use the BalloonPop component's context menu **Preview Pop (Play Mode)**. This visual-only preview does not award a stage score.
- Run **Soroka > Balloon > Validate Assets** for the import check. It also runs automatically once after script reload and writes its result to the Console.

## Assets

- `Assets/SorokaBalloon/RealisticBalloon.prefab`: intact meshes, hidden fragments, collider, BalloonPop, Stage1TouchDisappear.
- `BalloonLatex.mat`: shared opaque Standard material, zero metallic, 0.73 smoothness. Color is applied per instance; transparent fading is not required.
- 6,712 intact triangles; 12 double-sided curled fragment meshes, visible only during the burst.
- Body/neck height 0.375 m; total height approximately 0.399 m including the tied end. Existing Stage 1 size multipliers still apply.
- Pop: 45 ms deformation followed by a 480 ms fragment burst, shrink, and reset on pooling. It uses no Rigidbody debris or per-pop material allocations.

`RealisticBalloon.blend` is the editable Blender source. `Balloon.fbx` and `BalloonFragments.fbx` are portable mesh exports. The actual touch-triggered animation is procedural in Unity's `BalloonPop.cs`, not a baked FBX animation clip. The supplied PNG is a Blender studio render; Unity appearance depends on scene lighting and reflection probes.

## Validation limits

The C# integration was compiled against the project's Unity 2022.3.8f1 and Meta XR assemblies. Mesh indices, normals, asset GUIDs, and changed scene references were checked offline. A separate Unity batch process could not connect to the local licensing client. Verify the automatic import check and test Instant, Hold, timeout, and replay on the headset before use.

Implementation reference: https://docs.unity3d.com/2022.3/Documentation/ScriptReference/MaterialPropertyBlock.html
