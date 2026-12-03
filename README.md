# Soroka Hand Rehabilitation Application

`Soroka-Rehab-Project` contains the Unity/Meta XR hand rehabilitation application with four exercises: **balloon pop**, **light-orb grasp/hold**, **fruit pick and place**, and **fruit transport through a ring path**. Each stage has configurable settings, scoring, optional timing, and per-session/per-cycle hand-data logging.

**Branch:** `Soroka-Rehab-Project`  
**Application baseline documented:** `2daa115` — `Update rehab UI and visuals across all four stages`  
**Documentation reviewed:** December 3, 2026  
**Unity project directory:** [`SorokaHandsMetrics/`](SorokaHandsMetrics/)  
**Current build entry scene:** [`Assets/Scenes/SorokaRehabScene.unity`](SorokaHandsMetrics/Assets/Scenes/SorokaRehabScene.unity)

For the original experiment, see the **[full real-versus-virtual-object README](https://github.com/Linder34/SorokaHandsMetrics/blob/real-vs-virtual-object/README.md)**. This branch includes the experiment's commit history and retains its scenes, scripts, object sets, and workspace setup machinery. The rehab stages have their own controllers and loggers; they do not run through the experiment coroutine.

All `Assets/...`, `Packages/...`, and `ProjectSettings/...` paths below are relative to the nested Unity project. Hierarchy paths name **scene objects**, not disk folders. Expand prefab instances to locate inherited children. Inspector values saved in scenes/prefabs override C# initializers; runtime-generated visuals also differ from the authored edit-mode hierarchy.

## Contents

- [Environment, opening, and building](#environment-opening-and-building)
- [Repository and asset map](#repository-and-asset-map)
- [Scenes and the main hierarchy](#scenes-and-the-main-hierarchy)
- [Application architecture and shared UI](#application-architecture-and-shared-ui)
- [Settings and actual defaults](#settings-and-actual-defaults)
- [Stage 1: balloon pop](#stage-1-balloon-pop)
- [Stage 2: light orbs](#stage-2-light-orbs)
- [Stage 3: pick and place](#stage-3-pick-and-place)
- [Stage 4: follow the path](#stage-4-follow-the-path)
- [Objects, prefabs, models, materials, and sounds](#objects-prefabs-models-materials-and-sounds)
- [Hand data and CSV output](#hand-data-and-csv-output)
- [Where to make common changes](#where-to-make-common-changes)
- [Troubleshooting and current limits](#troubleshooting-and-current-limits)
- [Complete custom script index](#complete-custom-script-index)
- [Serialized scene reference](#serialized-scene-reference)

## Environment, opening, and building

| Item | Checked-in value |
|---|---|
| Unity | **2022.3.8f1**, revision `b5eafc012955` |
| Meta XR All-in-One SDK | **72.0.0** |
| Meta interaction OVR samples | **69.0.1** |
| XR Interaction Toolkit | **2.4.3** |
| OpenXR | **1.8.2** |
| TextMesh Pro | **3.0.6** |
| glTFast | **6.14.1** |
| Company / product | `MaidenbaumLab` / **`SorokaNewVersion`** |
| Android identifier | **`com.MaidenbaumLab.SorokaNewVersion`** |
| Android minimum API | **29** |
| Android architecture / backend | **ARM64 / IL2CPP** |

Use [`Packages/manifest.json`](SorokaHandsMetrics/Packages/manifest.json) and [`Packages/packages-lock.json`](SorokaHandsMetrics/Packages/packages-lock.json) together. Additional dependencies include Unity UI, Timeline, Visual Scripting, and built-in modules. The direct Meta packages have different recorded versions; this table describes the committed configuration rather than a package-upgrade recommendation.

1. Select `Soroka-Rehab-Project` and save any Unity scene work before changing branches.
2. Add the nested **`SorokaHandsMetrics/`** folder to Unity Hub and open it using 2022.3.8f1.
3. Allow assets/packages to import. Open `Assets/Scenes/SorokaRehabScene.unity`.
4. Inspect the hand skeletons/interactors and the `Stage1`–`Stage4` controllers/settings components described below.
5. Enter Play Mode to inspect the menus/runtime visual generation. Exercise interaction requires the configured hand-tracked Meta/OVR runtime and valid skeleton/interactor data.
6. For an Android build, install the editor's Android Build Support modules, choose Android in **File > Build Settings**, and verify that `SorokaRehabScene` is the enabled entry scene.
7. Build/install using the normal Unity/ADB device workflow. Check every stage, hand option, timeout, repeat session, score, and CSV output on the target headset.

The build settings currently enable **only `SorokaRehabScene`**. Older experiment scenes are retained but are not automatic entry points. A documentation/source inspection does not establish that a particular local APK matches the branch or that runtime/headset behavior has been tested.

## Repository and asset map

```text
Repository root/
├── README.md
└── SorokaHandsMetrics/                    # Unity project
    ├── Assets/
    │   ├── Scenes/SorokaRehabScene.unity   # Main rehab scene and authored wiring
    │   ├── Scripts/
    │   │   ├── SorokaApp/
    │   │   │   ├── RehabMenuController.cs
    │   │   │   ├── Stage1/                # Config, settings, controller, logger, touch/UI
    │   │   │   ├── Stage2/                # Grasp cycle + orb visuals/resources
    │   │   │   ├── Stage3/                # Pick/place cycle + placement audio
    │   │   │   ├── Stage4/                # Path, rings, directional arrows, logger
    │   │   │   ├── UI/                    # Runtime menu/score skin and timer view
    │   │   │   └── Visuals/               # Runtime fruit/environment/collider support
    │   │   │       └── Resources/SorokaRealism/
    │   │   └── ...                        # Retained experiment/placement scripts
    │   ├── SorokaBalloon/                 # Balloon prefab, meshes, material, animation
    │   ├── Prefabs/                       # Retained experiment/table/player prefabs
    │   ├── Downloaded Objects/            # Imported object, basket, ring, arrow assets
    │   ├── Sounds/                        # Experiment and stage feedback clips
    │   ├── Materials/                     # Shared authored materials
    │   ├── Tables and Chairs/             # Furniture geometry/prefabs
    │   ├── Shield Shader FREE/            # Imported effects library and demo
    │   ├── Oculus/ / XR/ / XRI/           # XR configuration/support
    │   ├── Resources/                     # Meta/OVR runtime settings
    │   ├── StreamingAssets/               # Runtime bindings and mouse glTF assets
    │   └── Samples/ / TextMesh Pro/ / Plugins/
    ├── Packages/
    └── ProjectSettings/
```

The `Soroka Rehab App` directory beside `Assets`, historical `*_BurstDebugInformation_DoNotShip` directories, local APKs, and Unity/IDE caches are not the main source locations. Build diagnostics may include already-tracked older artifacts. Preserve asset `.meta` files when moving content: serialized references use GUIDs. Package prefabs are restored under `Packages/` through Package Manager; do not edit `Library/PackageCache` as project source.

## Scenes and the main hierarchy

### Scene roles

| Location under `Assets/Scenes` | Role |
|---|---|
| `SorokaRehabScene.unity` | **Active rehab scene**, the only enabled build scene. |
| `SetupSceneTest.unity` | Retained single-scene real/virtual experiment setup and trial workflow. See the experiment README. |
| `MainSceneTest.unity`, `MainScene2.unity`, `SetupScene2.unity` | Older experiment variations, present but disabled in the rehab build list. |
| `MainScene.unity`, `SetupScene.unity`, `MainMenuScene.unity` | Earlier experiment/menu scenes still on disk, not enabled in the current rehab build. |

Imported demos are at `Assets/Tables and Chairs/Sample Sccene/Sample.unity` and `Assets/Shield Shader FREE/Demo/Demo.unity`. They are not rehab exercise entry points.

### Important scene objects

```text
SorokaRehabScene
├── MainMenu / MenuModeController / PlacementMenuRoot / ObjectsSelectorMenuRoot
├── ExperimentRoot/Table/...           # Retained experiment/workspace hierarchy
├── OVRCameraRigInteraction/...        # Meta package rig, hands, grab/ray interaction
├── Stage1
│   ├── Stage1SettingsUI               # Prefab instance; settings script and old controls
│   ├── RehabMenuController
│   ├── Stage1CycleController / Stage1HandDataLogger
│   ├── Stage1SpawnReference
│   ├── Stage1Objects                  # Six realistic balloon instances
│   └── Scoring / Stage1FloatingTimerUI / FloatingTimerText
├── Stage2
│   ├── Stage2SettingsUI / RehabMenuController
│   ├── Stage2CycleController / Stage2HandDataLogger / Stage2SpawnReference
│   ├── Objects                        # Blue, Green, Purple, Red, Yellow
│   └── Scoring / Stage2FloatingTimerUI / FloatingTimerText
├── Stage3
│   ├── Stage3SettingsUI / RehabMenuController
│   ├── Stage3CycleController / Stage3HandDataLogger / Stage3SpawnReference
│   ├── Objects                        # Seven authored fruit/vegetable targets
│   ├── Table
│   ├── Stage3PlacementTarget/FruitBasket
│   └── Scoring / Stage3FloatingTimerUI / FloatingTimerText
├── Stage4
│   ├── Stage4SettingsUI / RehabMenuController
│   ├── Stage4CycleController / Stage4HandDataLogger / Stage4SpawnReference
│   ├── Objects / Table / Stage4PlacementTarget/FruitBasket
│   ├── Path
│   │   ├── Ring1 / DirectionArrow
│   │   ├── Ring2 / DirectionArrow
│   │   └── Ring3 / DirectionArrow
│   └── Scoring / Stage4FloatingTimerUI / FloatingTimerText
└── EventSystem / PointableCanvasModule / Gaze Pointer / lighting / HeightManager
```

This is the meaningful navigation structure; Unity expands many inherited UI/rig children underneath it. Some serialized fields live on stripped prefab components, so searching for `StageNSettingsUI` or a component type in the Hierarchy/Inspector is more reliable than looking for a generic child called `Text`.

**The scene instances are the exercise definitions.** Stage 2 orb targets, Stage 3/4 fruits, baskets, ring triggers, and many settings controls are authored/configured inside `SorokaRehabScene`. There is no standalone `Stage3.prefab` or `Stage4.prefab` that contains the entire exercise.

## Application architecture and shared UI

### Stage start-to-finish flow

```mermaid
flowchart TD
    A[MainMenu] --> B[RehabMenuController opens stage settings]
    B --> C[StageNSettingsUI edits StageNConfig]
    C --> D[Clamp values and select one hand skeleton]
    D --> E[StageNCycleController.BeginStage]
    E --> F[Activate direct-child target pool and start logger session]
    F --> G[Prepare target and begin cycle]
    G --> H[Touch / grab / placement / ordered ring checks]
    H --> I[Success or timeout: log cycle and update score]
    I --> J{More trials or endless?}
    J -->|Yes| G
    J -->|No / return| K[Log session score, hide objects, return to stage settings]
```

The code is organized into these roles:

| Role | Source / responsibility |
|---|---|
| Navigation | `SorokaApp/RehabMenuController.cs`: switches main/settings roots. `StartStageN()` hides the settings panel; the actual stage start is performed by `StageNSettingsUI`. |
| Configuration | `StageNConfig.cs`: serializable runtime settings and clamps. Shared `HandSelection`, `TargetDistance`, `TargetSize`, and `TouchMode` enums are defined in **`Stage1Config.cs`**. |
| Settings adapter | `StageNSettingsUI.cs`: Inspector-bound controls, change callbacks, defaults, hand skeleton selection, start calls, and `PresentationSettings()` bindings. |
| Exercise logic | `StageNCycleController.cs`: target pool, spawning/scaling, interaction success, timing, scoring, stage teardown. |
| Data | `StageNHandDataLogger.cs`: settings/cycle/session records and trajectory samples. |
| Feedback | `StageNTouchDisappear.cs`, score/timer scripts, plus new visual components and resources. |

Each stage has a `StageNSessionRuntime.cs` static holder exposing `CurrentConfig`. The active settings flow passes `currentConfig` directly to `BeginStage`; these holders are not the mechanism that starts the current exercises and do not persist data to disk.

### Runtime menus and scores

[`UI/RehabMenuSkin.cs`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/UI/RehabMenuSkin.cs) builds the polished menus at runtime. It:

- Finds the four main-menu navigation callbacks named `OpenStage1Settings` through `OpenStage4Settings` on original UnityEvents.
- Uses explicit `PresentationSettings()` adapters for stage settings; it does not reflect over config field names.
- Builds stage cards titled `Balloon pop`, `Light orbs`, `Pick & place`, and `Follow the path`.
- Keeps original source controls active for their ToggleGroups and serialized events, while hiding their visuals/raycast interaction using CanvasGroups.
- Adds score panels through `StageNScoreUI`, preserving bound navigation actions where available.
- Applies `WorldSizeMultiplier = 2` to the source canvas when creating a generated view. Main/settings/score layout sizes are controlled in this file.

The generated menu object is named **`Soroka polished menu`**. It appears in Play Mode, not as a saved prefab asset. If main-menu stage callbacks cannot be found, the skin logs a warning and retains the original menu. Do not remove the original controls/events just because their visuals are hidden.

There are **four `RehabMenuController` instances** in the current scene. The Stage 1/2 copies have Stage 3/4 roots unassigned; Stage 3/4 copies have all four. Preserve the references used by the original navigation events when changing menus.

### Runtime timer

[`UI/RehabTimerView.cs`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/UI/RehabTimerView.cs) is installed by every `StageNFloatingTimerUI`. It creates a world-space **`Session timer`** card with `m:ss`, a countdown bar, and warning colors. On first show it places the card relative to `Camera.main` at local offset `(0.32, 0.20, 1.10)` meters, then retains that world placement for the timed exercise. The old TMP text is retained as a source but its renderer is disabled. Timer size, offset, colors, and text belong in `RehabTimerView`.

## Settings and actual defaults

Settings scripts call `SetDefaults()` on first `Start()`. The values below describe those methods, rather than only the `StageNConfig` constructors.

| Setting | Stages 1–3 settings defaults | Stage 4 settings defaults |
|---|---|---|
| Hand | Right | Right |
| Endless / planned trials | Off / 10 | Off / 10 |
| Use time limit / duration | Off / **3 seconds** | Off / **10 seconds** |
| Target distance / size | Near / Small | Medium / Medium |
| Touch/grab interaction | Instant; Hold duration 1 second where used | Placement/path flow, no Hold setting in `Stage4Config` |
| Ring size / path height | Not applicable | Large / Medium |

Stages 1–3 clamp trials to 1–100, time limits to 1–20 seconds, and hold duration to 0.1–5 seconds. Stage 4 clamps trials to 1–100 and time limits to 1–60 seconds. Config constructors contain different initial values in places; settings reset values are what the normal UI start path establishes.

### Hand support

All settings adapters choose one `OVRSkeleton`. `Left` selects the left skeleton. `Both` currently logs a message and selects the **right skeleton**. Stage 1 therefore detects fingertips from one skeleton. Stage 2–4 controllers can accept grabs from either interactor when `Both` is selected, but their logger still receives that one right-hand skeleton. This is not simultaneous two-hand trajectory recording.

### Distance and size values

| Parameter | Current serialized value / behavior |
|---|---|
| Stage 1 near / medium / far | **0.05 / 0.10 / 0.15 m** |
| Stage 2 near / medium / far | **0.05 / 0.10 / 0.15 m** |
| Stage 1 C# distance initializers | 0.10 / 0.25 / 0.40 m; overridden by scene |
| Stage 2 C# distance initializers | 0.15 / 0.35 / 0.55 m; overridden by scene |
| Stage 1/2 random spread | ±0.18 m along reference right; ±0.12 m along reference up |
| Stage 1/2 size multipliers | Small 0.8, Medium 1.0, Large 1.2 × cached authored local scale |
| Stage 3/4 fruit/basket size multipliers | 0.8 / 1.0 / 1.2 for both fruit and basket |

Stage 1/2 positions are `spawnReference.position + forward × distance + right/up random offsets`, with an additional world-down offset of 0.15 m. Stage 1 adds another 0.12 m down for Large targets. The distance preset is therefore a forward offset from a transform, not a guaranteed wrist-to-target distance. Stages 3/4 use table-bound spawning; their distance enum is retained in settings/logs but does not drive the same near/medium/far spawning logic.

## Stage 1: balloon pop

**Code:** [`Assets/Scripts/SorokaApp/Stage1/`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/)  
**Targets:** `Stage1/Stage1Objects`  
**Prefab:** [`Assets/SorokaBalloon/RealisticBalloon.prefab`](SorokaHandsMetrics/Assets/SorokaBalloon/RealisticBalloon.prefab)

The six scene instances are **Black Balloon, Blue Balloon, Green Balloon, Red Balloon, White Balloon, and Yellow Balloon**. Their common prefab contains balloon geometry, collider, `BalloonPop`, and `Stage1TouchDisappear`; per-instance colors are scene overrides.

`Stage1CycleController.BeginStage()` takes every direct child of the assigned target parent, caches authored scales, adds/initializes a touch reporter if necessary, shuffles the pool, starts the logger session, and spawns one balloon per cycle. The pool refills and reshuffles when empty, allowing more trials than unique targets.

`Stage1TouchDisappear` caches fingertip bones and tests each fingertip's distance to the root collider's `ClosestPoint`. The touch threshold is 0.015 m by default. It reports touch state to the controller; **the controller decides success**. Instant mode succeeds on touch. Hold mode accumulates touching time toward `holdDurationSeconds`, permits a `touchLossGraceSeconds` gap (scene: 0.5 s), then resets progress when the gap is too long. In Hold mode the timeout countdown pauses during touch and the short grace period, so wall-clock trial duration can exceed the configured time limit.

On success the controller calls `Pop()`, records a success, increments score/cycle count, and waits the success pause. On timeout it hides the target, logs `Timeout`, increments cycle count without score, briefly displays zero, and advances after the timeout pause. Scene success/timeout pauses are 2 seconds; expired-zero display is 0.2 seconds.

### Balloon assets and procedural animation

`Assets/SorokaBalloon/` holds `BalloonBody.asset`, `RolledNeck.asset`, `TiedKnot.asset`, `LatexFragment00.asset`–`LatexFragment11.asset`, `BalloonLatex.mat`, the prefab, and [`BalloonPop.cs`](SorokaHandsMetrics/Assets/SorokaBalloon/BalloonPop.cs). The animation is procedural: deformation, fragment burst/shrink, then pooled reset. It does not depend on a baked Animator clip. `SetColor(Color)` recolors the intact balloon/fragments together through property blocks.

`Editor/BalloonAssetValidation.cs` provides **Soroka > Balloon > Validate Assets** and import-time validation. The component context menu **Preview Pop (Play Mode)** previews the effect without awarding exercise score. See the asset's [README](SorokaHandsMetrics/Assets/SorokaBalloon/README.md) for additional design notes; referenced external Blender/export artifacts are not all tracked in this repository, so the committed Unity prefab/mesh assets are the available source here.

## Stage 2: light orbs

**Code:** [`Assets/Scripts/SorokaApp/Stage2/`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/)  
**Targets:** `Stage2/Objects` — **Blue, Green, Purple, Red, Yellow**

Stage 2 uses grasp detection rather than fingertip proximity. `Stage2CycleController` compares the selected interactable with the **current target hierarchy**, including parent/child relationships. Right/Left selects the matching interactor; Both accepts either, subject to the one-skeleton logging limitation above.

Instant mode succeeds on a valid grab. Hold mode accumulates valid grab duration, uses the same 0.5-second release grace concept, and pauses its timeout while grasping/in grace. Successful collection triggers the effect, logs the cycle, forces release when needed, then proceeds. `Stage2TouchDisappear` delegates its visual collection to the orb component when ready, with its earlier scale/fade effect as fallback.

`Stage2OrbVisual` is added/initialized at runtime on each target. It finds the main mesh, applies the resource materials, creates orbital LineRenderers and a camera-facing grip-charge ring, updates hold progress, and animates collection. The generated hierarchy includes **`Orb energy (visual only)`**, **`Grip charge plane`**, and **`Hold progress`**. These are runtime children, not prefabs to locate on disk.

Resource files are in `Stage2/Resources/SorokaOrb/`: `OrbShell.mat`, `OrbShell.shader`, `OrbLight.mat`, and `OrbLight.shader`. Unity loads them with paths such as `SorokaOrb/OrbShell`, omitting `Resources` and the extension.

`Stage2StationaryGrab.cs` defines a no-motion transformer and freezes rigidbodies when installed, but the current `Stage2CycleController` installs **`RehabFruitGrab`**, not that helper. Do not assume orb selection is fixed in place simply because `Stage2StationaryGrab.cs` exists. `Visuals/RehabFruitGrab.cs` rebases the Meta free-grab transform to preserve the selected target scale.

## Stage 3: pick and place

**Code:** [`Assets/Scripts/SorokaApp/Stage3/`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/)  
**Targets:** `Stage3/Objects` — **Apple, Lemon, Mango, Orange, Pear, Pepper, Pineapple**  
**Surface:** `Stage3/Table`  
**Basket:** `Stage3/Stage3PlacementTarget/FruitBasket`

1. `Stage3SettingsUI` passes its `Stage3ObjectsParent` and selected skeleton to `Stage3CycleController.BeginStage()`; these two serialized field names begin with a capital `Stage3` in this script.
2. The controller shows/lowers the table by the configured `tableLoweringMeters` (**0.10 m** in the scene), synchronizes physics, applies environment surfaces, and initializes fruit visuals/success effects.
3. Each cycle selects a fruit from the shuffled direct-child pool and randomizes fruit/basket positions from table collider bounds. It tries to maintain `minimumObjectBasketDistance` (scene: 0.25 m; 30 attempts).
4. Target and basket scales use the configured size multiplier. `FitFruitAboveTable()` uses visible mesh bounds to move fruit above the table and inside its horizontal extent. Grab transformers are reinitialized after applying trial size.
5. A cycle succeeds after the chosen hand has grabbed the current fruit and then releases it while `Stage3PlacementZone.ObjectInside` is true.
6. The success effect/audio plays, the result is logged, and the next fruit follows. Timeout is a continuously running placement timer when enabled; Stage 1/2 Hold-specific pause rules do not apply here.

`Stage3PlacementZone` handles `OnTriggerEnter/Stay/Exit` and accepts only the current target or its child colliders. It is a trigger-overlap state, not a full geometric containment test. Keep the basket trigger, object colliders, rigidbody/interaction setup, and assigned current object consistent.

The controller preserves fruit size during grabbing through `LateUpdate()` and `Application.onBeforeRender` at execution order 10000. On stage end/disable it restores the table height. The success clip fallback loads **`SorokaAudio/PlacementSuccess`** from `Stage3/Resources/SorokaAudio/PlacementSuccess.mp3`.

`Stage3Config` still contains touch-mode, hold-duration, and distance fields shared with earlier settings. The active Stage 3 cycle is a grab/release placement workflow; these fields do not turn it into the Stage 1/2 Hold exercise or control a near/far spawn distance.

## Stage 4: follow the path

**Code:** [`Assets/Scripts/SorokaApp/Stage4/`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/)  
**Targets:** `Stage4/Objects` — the same seven fruit/vegetable names as Stage 3  
**Basket:** `Stage4/Stage4PlacementTarget/FruitBasket`  
**Path:** `Stage4/Path/Ring1`, `Ring2`, `Ring3`

### Cycle and spawn logic

`Stage4CycleController` follows the pick/place structure but additionally requires `pathController.PathCompleted` before a released fruit in the basket can succeed. The fruit must have been grabbed, all required rings must be completed, and the current fruit must overlap the basket zone when released.

Fruit/basket generation uses the table collider's usable X/Z area with a 0.05 m margin, chooses opposite outer regions along its longest horizontal dimension, and checks horizontal separation. The scene requests **0.80 m** minimum separation and **100** random attempts, overriding the source defaults of 0.25 m / 30. The algorithm clamps impossible requested separation against the usable table diagonal and falls back to opposite corners.

### Path generator

`Stage4PathController.SetupPath()` chooses a path type each cycle from:

| Enum | Path shape |
|---|---|
| `Straight` | Direct progression |
| `Arch` | Raised arch |
| `ZigZag` | Alternating lateral offsets |
| `SideCurve` | Curved sideways progression |
| `SCurve` | Opposing sideways bends |
| `AlternatingTower` | Compact vertically staggered arrangement |

It avoids repeating the immediately previous type by moving to the next enum value when a repeat is drawn. It writes the chosen type back to `config.pathType`; the initial config value is not a fixed path selection in the current UI. Ring positions/orientations derive from the fruit/basket positions and path shape. Ring-bottom clearance is checked against the table; the scene's clearance is **0.04 m**.

| Inspector tuning on `Stage4/Path` | Serialized scene values |
|---|---|
| Large / medium / small ring scale | 1.2 / 1.0 / 0.8 |
| Low / medium / high path amplitude | **0.10 / 0.20 / 0.30 m** (source initializers are 0.15 / 0.25 / 0.35 m) |
| Normal endpoint padding | 0.12 |
| Lateral amplitude multiplier | 0.65 |
| Tower vertical spacing multiplier | 0.60 |
| Tower side offset multiplier | 0.75 |

### Direction, order, and appearance

Each `Stage4RingCheckpoint` is initialized with the current target and checkpoint index. It tracks current-object colliders inside its trigger and checks movement from the **negative** to the **positive** side of the ring plane, with `crossingEpsilon = 0.005 m` in the scene. Touching the ring trigger or passing backward does not itself complete it.

The checkpoint asks `Stage4PathController.TryPassCheckpoint(index)` whether it is the next required ring. A correct next ring advances progress; an already completed one does not; crossing a future ring increments `WrongCheckpointCount`. `NextRequiredRingNumber` is one-based for presentation/logging and becomes zero when complete.

`Stage4DirectionArrowAnimator` moves/fades the arrow along its local direction. `Stage4RingVisual` creates **`Machined ring frame`** and **`Illuminated ring inlay`**, retaining the arrow and authored trigger. The currently required ring gets a brighter teal highlight. The visual frame uses `SorokaRealism/Ring_Frame`, `RingMetal`, and `RingAccent`; **the authored collider still determines the crossing region**.

## Objects, prefabs, models, materials, and sounds

### Authored objects versus runtime additions

| Content | Where to edit |
|---|---|
| Six balloons and their placements/colors | `SorokaRehabScene` → `Stage1/Stage1Objects`; shared geometry/effect in `Assets/SorokaBalloon/RealisticBalloon.prefab` |
| Five grasp targets | Scene → `Stage2/Objects`; runtime shell/energy appearance in `Stage2OrbVisual` and `Stage2/Resources/SorokaOrb` |
| Seven fruit targets per placement stage | Scene → `Stage3/Objects` and `Stage4/Objects`; their colliders/Meta grab components are scene-authored |
| Placement baskets | Scene → `StageNPlacementTarget/FruitBasket`; source model `Assets/Downloaded Objects/rattan-fruit-basket/source/keranjang-buah.fbx` |
| Tables | Scene → `Stage3/Table`, `Stage4/Table`; source `Assets/Tables and Chairs/Models/Table2.fbx` |
| Three ring triggers | Scene → `Stage4/Path/Ring1`–`Ring3`; custom ring visual is installed at runtime |
| Original ring/arrow meshes | `Assets/Downloaded Objects/ring.glb`; `direction-arrow/source/3D RightArrow.fbx` |
| Settings UI templates / rig / sample buttons | Meta package prefabs under `Packages/com.meta.xr.sdk.interaction...`; configured as scene instances |
| Main menu, placement UI, stage controls | Scene objects and their serialized UnityEvents; generated appearance in `UI/RehabMenuSkin.cs` |

### Fruit/environment resources

[`Visuals/RehabStageVisuals.cs`](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Visuals/RehabStageVisuals.cs) loads resources from `Visuals/Resources/SorokaRealism/`. It applies `TableWood` and `Rattan` surfaces and replaces supported target visuals by name matching **Apple, Pear, Orange, or Banana**. The current scene target sets include Apple/Pear/Orange but do not include Banana; Lemon/Mango/Pepper/Pineapple keep their authored visuals.

The resource folder includes fruit skin/stem/leaf meshes, fruit materials, `Stem.mat`, `Leaf.mat`, `TableWood.mat`, `Rattan.mat`, `WoodSmoothness.png`, `OrganicSurface.shader`, `Ring_Frame.asset`, `RingMetal.mat`, and `RingAccent.mat`. These are Unity-native assets/materials, not a single imported fruit prefab library.

For supported fruits the code adds a child named **`Soroka fruit visual`**, scales it to the original visible bounds, hides the original renderers, and creates visible mesh parts. It updates original collider shapes to match the skin; mesh colliders get generated convex hulls, and `RehabFruitColliderMeshes` owns their cleanup. The original object hierarchy remains the basis for grab/physics components. `RehabFruitGrab` is the free-grab scale adapter currently installed by Stage 2.

### Retained reusable prefabs and imported libraries

`Assets/Prefabs/` contains `ExperimentRoot`, `HeightManager`, `Objects`, `Objects2`, `Player`, and `TransparentCube`. These support the retained real/virtual experiment and earlier workspace/player setup; the active rehab target pools are wired separately in the scene. `Assets/Tables and Chairs/Prefabs/` holds five tables and five chairs. `Assets/Shield Shader FREE/Prefabs/` contains the imported shield effects, capsule, ghost, and sphere UV sample assets; the stage resource loaders above do not use that directory as their resource path.

Other imported object folders (`Bottle`, `coke-can`, `pixel 7 pro`, `classic-red-coffee-mug`, `JBL`, `Wallet`, `Mouse`, `Deordorant`, `Transparent Cube`, `GlowCircle`) belong primarily to the retained experiment/asset collection. The appendix lists every tracked prefab and the code index covers every first-party C# file.

### Sound locations

| Asset | Use/location |
|---|---|
| `Assets/Sounds/Stage 1/BubblePop.mp3` | Balloon feedback asset; the new prefab retains stage touch/pop audio wiring. |
| `Assets/Sounds/magic.mp3` | Assigned orb collection feedback on Stage 2 targets. |
| `Stage3/Resources/SorokaAudio/PlacementSuccess.mp3` | Runtime fallback for `Stage3TouchDisappear`; this path is under `Assets/Scripts/SorokaApp`. |
| `Assets/Sounds/Stage2/Eat.mp3` | Retained collection/fruit effect assignments on scene targets. |
| `Assets/Sounds/Stage 4/SuccessRingPassthrough.mp3` | Ring checkpoint success, assigned in the scene. |
| `Assets/Sounds/Stage 4/SuccessSound.mp3` | Retained Stage 4 success feedback asset; confirm the specific effect's Inspector assignment when changing it. |
| `Assets/Sounds/Real ...`, `Virtual Object Sounds/Virtual ...`, instruction MP3s | Original experiment recordings; see its README. |

Some fruit objects retain older `Stage2TouchDisappear` components even in Stage 3/4. Runtime stage-specific effects and controller wiring determine the active behavior; the presence of a copied component does not mean that stage runs the Stage 2 cycle.

## Hand data and CSV output

Every stage has a separate `StageNHandDataLogger`. A session gets a local timestamp ID, and both CSV types include it. Files are appended under **`Application.persistentDataPath`**, not under `Assets`.

| Stage | Results filename in the current scene | Trajectory filename in the current scene |
|---|---|---|
| 1 | `stage1_results.csv` | `stage1_hand_trajectory.csv` |
| 2 | `stage2_results.csv` | `stage2_hand_trajectory.csv` |
| 3 | **`Stage3_results.csv`** | **`Stage3_hand_trajectory.csv`** |
| 4 | **`Stage4_results.csv`** | **`Stage4_hand_trajectory.csv`** |

Capitalization is intentional: preserve it when retrieving files from Android. The scene sets subject 1, 30 Hz trajectory limit, 0.02 m closed threshold, and 0.15 m open threshold on all four loggers. `FileLogger` adds diagnostics to `placement_log.txt`.

For the current Android identifier, files normally reside at `/sdcard/Android/data/com.MaidenbaumLab.SorokaNewVersion/files/`. For example:

```sh
adb pull /sdcard/Android/data/com.MaidenbaumLab.SorokaNewVersion/files/stage1_results.csv ./stage1_results.csv
adb pull /sdcard/Android/data/com.MaidenbaumLab.SorokaNewVersion/files/Stage4_hand_trajectory.csv ./Stage4_hand_trajectory.csv
```

Earlier APKs with `com.MaidenbaumLab.SorokaRehabApp_v_0` or other identifiers have different app-data locations. Renaming the app identifier does not migrate earlier data into the new location.

### Row types and shared measures

| Row type | When / contents |
|---|---|
| `Settings` | At `BeginSession()`, written to both results and trajectory files. |
| `Cycle` | At success/timeout, in the results file. |
| `Trajectory` | During the active cycle, in the trajectory file. |
| `SessionScore` | At `EndStage()`, score, completed-cycle count, and success percentage in results. |

Stages 1–3 results include `Subject`, `SessionID`, UTC `UnixTime_s`, stage, selected settings, cycle index/name/outcome, `TotalTime_s`, `MaxContinuousTouch_s`, maximum openness/raw aperture, initial wrist-to-object distance, distance at first 30% openness, and object position/rotation/local scale. The Stage 2/3 column name `Touch` is retained even though the controller passes grasp-related state/durations. The trajectory files include the same session/config context, interaction state, elapsed time, target position, and wrist/five-tip world coordinates.

Openness is the normalized **thumb–index distance**:

```text
100 × clamp01((thumbIndexDistance - closedThreshold) / (openThreshold - closedThreshold))
```

It is not a combined all-finger or anatomical palm-angle measure. The bone cache requires wrist/thumb/index, can fall back to the third thumb/index bone, and fills optional missing tip positions with zero. A zero `DistancePalmOpened_m` can mean the 30% event was never recorded, rather than literal zero distance. Samples are limited by runtime frame rate and tracking availability; 30 Hz is an upper limit, not a fixed hardware clock.

### Stage 4 additional metrics

The Stage 4 results/trajectory schemas add basket/ring positions, ring size/path height, next required ring, completed/wrong checkpoint counts, path completion, basket overlap, and distances. Key result measures are:

| Column | Exact interpretation |
|---|---|
| `ActualPathLength_m` | Sum of target-transform movement between calls to `SampleTrajectory`, accumulated each frame before the CSV sample-rate gate. It includes movement during the active trial, not only selected/grabbed frames. |
| `IdealCenterlinePathLength_m` | Polyline distance from initial fruit position through checkpoint centers in order to basket position. It is not the analytical arc length of a continuous spline. |
| `DirectFruitBasketDistance_m` | Initial straight-line fruit-to-basket distance. |
| `FinalDistanceToBasket_m` | Final target-transform distance to basket transform. |
| `WrongCheckpointCount` | Valid-direction attempts at future rings before they are required. |
| `CheckpointsCompleted` / `PathCompleted` | Ordered path progress at logging time. |

The generated `pathType` enum is not an explicit CSV column in the current headers; ring coordinates record the realized geometry. See the complete header reference below for exact field names/order. Stage 4 builds aligned row lists and checks column counts; Stages 1–3 use string-concatenated rows, including empty placeholders for other row types. Filter by `RowType` and validate column alignment when importing instead of assuming all rows contain all metrics.

Unlike the original experiment's accepted-attempt buffer, rehab trajectory rows are written during cycles with `File.AppendAllText`. Stopping a stage/app mid-cycle can leave trajectory records without a matching completed Cycle/SessionScore row. The ID uses local time, epoch timestamps use UTC, and indexes are zero-based. Numeric formatting uses the process culture; validate exports under the device locale used for collection.

## Where to make common changes

| Desired change | Source / scene location |
|---|---|
| Main menu appearance, labels, score cards | `UI/RehabMenuSkin.cs`; preserve original navigation UnityEvents |
| Timer position/size/colors | `UI/RehabTimerView.cs` |
| Defaults / sliders / settings callbacks | `StageNSettingsUI.cs`, `StageNConfig.cs`, and assigned source controls |
| Actual stage targets | Assigned `Stage1Objects` / `Objects` scene container; controllers pool **all direct children** |
| Reach distance/spread | Stage 1/2 controller Inspector in `SorokaRehabScene`, then `GetRandomSpawnPosition()` for algorithm changes |
| Balloon geometry/color/pop | `Assets/SorokaBalloon` prefab/assets and scene color overrides |
| Orb shader/charge/collection | `Stage2OrbVisual.cs`, `Stage2/Resources/SorokaOrb`, `Stage2TouchDisappear.cs` |
| Fruit appearance / matching collider | `Visuals/RehabStageVisuals.cs`, `Visuals/Resources/SorokaRealism`, and authored target collider/grab setup |
| Stage 3 surface height/spawn clearance | `Stage3CycleController` Inspector and `LowerTableForExercise` / `FitFruitAboveTable` |
| Basket success detection | `Stage3PlacementZone` / `Stage4PlacementZone` and basket trigger assignments |
| Ring layout/order/height | `Stage4PathController`, checkpoint array order, scene tuning values |
| Ring crossing direction / arrows | `Stage4RingCheckpoint`, arrow transform/forward-axis settings, `Stage4DirectionArrowAnimator` |
| Ring appearance / highlight | `Stage4RingVisual`, `Ring_Frame`, `RingMetal`, `RingAccent` |
| Participant ID / CSV filename / sample rate | Each stage's logger component Inspector |
| CSV schema/metrics | Each `StageNHandDataLogger`; update header and all affected row types together |
| App identifier / build scene | Unity Player Settings / Build Settings (`ProjectSettings`) |
| Original real/virtual experiment | Root-level `Assets/Scripts` and `SetupSceneTest`; use the linked experiment README |

When adding a new target, duplicate a working target's interaction/collider hierarchy into the stage's direct-child pool, then verify its visual replacement, selected size, hand interactions, success/timeout, pooling/reset, and logs. Add helpers outside the direct-child target pool. When adding new rings, update the checkpoint array and logging assumptions: the current exported coordinate columns explicitly cover Ring1–Ring3.

## Troubleshooting and current limits

| Symptom / limitation | Explanation / location to inspect |
|---|---|
| Scene looks different in Play Mode | Menus/timers/orb/fruit/ring visuals are generated at runtime. Inspect `Soroka polished menu`, `Session timer`, `Orb energy (visual only)`, `Soroka fruit visual`, and `Machined ring frame`. |
| Main menu stays in old style | The skin could not find all original `OpenStageNSettings` callbacks; check Console and original UnityEvents. |
| Both-hands logs show one hand | Settings choose the right skeleton for Both; grab detection may use either interactor in Stages 2–4. |
| Changing a source default has no effect | Scene Inspector fields override C# initializers; settings scripts also call their own `SetDefaults()`. |
| Stage 3 distance/Hold setting has no expected effect | Placement-cycle logic does not consume those settings as Stage 1/2 do. |
| Hold sessions exceed their time limit | Stage 1/2 countdown pauses during touch/grab and its release grace. |
| No touch/grab success | Correct skeleton bones, current-target root collider, correct interactor references, and Meta grab components. Stage 1 fingertip caching occurs during initialization. |
| Basket overlap but no success | Fruit must first have been grabbed, then released. Stage 4 also requires all rings. Zone state tracks current-object trigger overlap. |
| Ring touches do not advance | Correct target, correct negative-to-positive crossing, next required checkpoint index, correct trigger/forward direction. |
| Orbs do not stay fixed | The stationary-grab helper is present but is not installed by the current cycle controller. |
| Missing new fruit appearance | Only supported names are replaced; runtime Resources path/material/mesh must exist. The current Banana resources are not a scene target. |
| Endless return control missing | `backToMenuButton` is unassigned on all four cycle controllers in this scene. Separate score-panel navigation UnityEvents exist; verify the intended return action in the current UI. |
| Final score does not stay visible | `EndStage()` hides the score UI and returns to settings; existence of `SetFinalScore()` does not imply a persistent completion screen. |
| Experiment controller unexpectedly present | Two `OVRHandCountdownCycle` copies remain on hand objects in the rehab scene and are serialized disabled. Keep stage/legacy wiring distinct. |
| Missing session data | Confirm the exact app identifier, filename capitalization, normal `EndStage()` completion, and valid skeleton data. |

This update documents these behaviors and assignments; it does not change them. The committed scene also contains retained experiment objects and copied historical components. Use the assigned settings/controller references as the authority for each active target pool.

## Complete custom script index

The index below covers all 59 tracked first-party C# files under `Assets/Scripts` and `Assets/SorokaBalloon`, including the retained experiment helpers. Every entry links to the source on this branch.

| Source | Responsibility | Public entry points / important members |
|---|---|---|
| [FileLogger.cs](SorokaHandsMetrics/Assets/Scripts/FileLogger.cs) | Best-effort append-only placement_log.txt diagnostics under persistentDataPath. | `Log()`, `Clear()`, `GetPath()` |
| [KeepTableLevel.cs](SorokaHandsMetrics/Assets/Scripts/KeepTableLevel.cs) | LateUpdate removes table pitch/roll while retaining yaw. | Unity lifecycle / serialized Inspector fields |
| [LoadPlacementFromMemoryOnStart.cs](SorokaHandsMetrics/Assets/Scripts/LoadPlacementFromMemoryOnStart.cs) | Early Awake adapter for a colocated TablePlacementRuntime. | Unity lifecycle / serialized Inspector fields |
| [LoadPlacementOnStart.cs](SorokaHandsMetrics/Assets/Scripts/LoadPlacementOnStart.cs) | Start adapter for a colocated TablePlacementLock; load pose and disable table grabbing. | Unity lifecycle / serialized Inspector fields |
| [MenuController.cs](SorokaHandsMetrics/Assets/Scripts/MenuController.cs) | Retained scene-name navigation callbacks and quit behavior; used by earlier menus/height UI. | `StartMainScene()`, `StartMainScene2()`, `OpenSetup()`, `OpenSetup2()`, `MainMenuScene()`, `SetupTestScene()`, `ExitApplication()` |
| [MenuModeController.cs](SorokaHandsMetrics/Assets/Scripts/MenuModeController.cs) | Active single-scene menu/placement manager: two target sets, pose caches, physics modes, table nudges, and experiment start. | `OnSettingsPressed()`, `OnStartTrial1Pressed()`, `OnStartTrial2Pressed()`, `OnPlacementBackPressed()`, `OnShowObjects1Pressed()`, `OnShowObjects2Pressed()`, `EnterMainMenu()`, `StartExperiment()`, `MoveUp()`, `MoveDown()`, `MoveLeft()`, `MoveRight()`, `MoveFront()`, `MoveBack()` |
| [OVRHandCountdownCycle.cs](SorokaHandsMetrics/Assets/Scripts/OVRHandCountdownCycle.cs) | Main trial coroutine: set selection/shuffle, prompts, right-hand grab detection, openness/trajectory measurement, reset/accept buffering, results and restart. | `InitializeIfNeeded()`, `RequestStartNextCycle()`, `RequestResetCycle()`, `StartExperiment()`, `HideRealObjects()` |
| [PlacementMemory.cs](SorokaHandsMetrics/Assets/Scripts/PlacementMemory.cs) | Static process-only table pose storage (HasPose, TablePos, TableRot); no disk persistence. | `SavePose()`, `Clear()` |
| [SetupSceneController.cs](SorokaHandsMetrics/Assets/Scripts/SetupSceneController.cs) | Retained setup navigation and real-proxy MeshRenderer visibility. | `StartMainScene()`, `OpenSetup()`, `MainSceneTest()`, `MainMenuScene()`, `MainSceneTestIfOn()`, `ExitApplication()`, `ShowRealObjects()` |
| [RehabMenuController.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/RehabMenuController.cs) | Main/settings-root visibility and runtime UI skin installation. Settings adapters call the exercise controllers. | `EnterMainMenu()`, `OpenStage1Settings()`, `OpenStage2Settings()`, `OpenStage3Settings()`, `OpenStage4Settings()`, `StartStage1()`, `StartStage2()`, `StartStage3()`, `StartStage4()`, `EnterStage1Settings()`, `EnterStage2Settings()`, `EnterStage3Settings()`, `EnterStage4Settings()` |
| [Stage1Config.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1Config.cs) | Stage 1 serializable settings, defaults/clamps; also defines shared hand/distance/size/touch enums. | `GetEffectiveTrials()`, `ClampValues()` |
| [Stage1CycleController.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1CycleController.cs) | Stage 1 session lifecycle, shuffled target pool, prepare/spawn/scale, interaction/timing, cycle/session logging and cleanup. | `BeginStage()`, `BackToMenuFromEndlessMode()`, `SetCurrentObjectTouchState()`, `EndStage()` |
| [Stage1FloatingTimerUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1FloatingTimerUI.cs) | Stage 1 timer wrapper that keeps legacy text bindings and delegates presentation to RehabTimerView. | `SetFollowTarget()`, `Show()`, `Hide()`, `SetTime()`, `SetExpiredZero()` |
| [Stage1HandDataLogger.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1HandDataLogger.cs) | Stage 1 settings/cycle/session CSV rows, bone cache, openness and trajectory sampling. | `BeginSession()`, `BeginCycle()`, `SampleTrajectory()`, `EndCycle()`, `EndSessionScore()` |
| [Stage1ScoreUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1ScoreUI.cs) | Stage 1 score text API and generated RehabMenuSkin score-panel adapter. | `SetScore()`, `SetFinalScore()`, `Show()`, `Hide()` |
| [Stage1SessionRuntime.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1SessionRuntime.cs) | Static Stage 1 CurrentConfig holder; current settings flow passes config directly to BeginStage. | `Stage1SessionRuntime`, `CurrentConfig` |
| [Stage1SettingsUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1SettingsUI.cs) | Stage 1 original control references/callbacks, SetDefaults, config clamping, single-skeleton selection, stage start and PresentationSettings adapter. | `OnHandRightChanged()`, `OnHandLeftChanged()`, `OnHandBothChanged()`, `OnEndlessModeChanged()`, `OnTrialsAmountChanged()`, `OnUseTimeLimitChanged()`, `OnTimeLimitSecondsChanged()`, `OnDistanceNearChanged()`, `OnDistanceMediumChanged()`, `OnDistanceFarChanged()`, `OnDistanceRandomChanged()`, `OnTargetSizeSmallChanged()`, `OnTargetSizeMediumChanged()`, `OnTargetSizeLargeChanged()`, `OnTouchModeChanged()`, `OnHoldDurationSecondsChanged()`, `StartStage1()`, `SetDefaults()` |
| [Stage1TouchDisappear.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage1/Stage1TouchDisappear.cs) | Fingertip-to-collider touch reporter and controller-triggered balloon pop/fallback effect. | `Initialize()`, `Pop()` |
| [Stage2Config.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2Config.cs) | Stage 2 serializable settings, defaults/clamps. | `GetEffectiveTrials()`, `ClampValues()` |
| [Stage2CycleController.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2CycleController.cs) | Stage 2 session lifecycle, shuffled target pool, prepare/spawn/scale, interaction/timing, cycle/session logging and cleanup. | `BeginStage()`, `BackToMenuFromEndlessMode()`, `SetCurrentObjectTouchState()`, `EndStage()` |
| [Stage2FloatingTimerUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2FloatingTimerUI.cs) | Stage 2 timer wrapper that keeps legacy text bindings and delegates presentation to RehabTimerView. | `SetFollowTarget()`, `Show()`, `Hide()`, `SetTime()`, `SetExpiredZero()` |
| [Stage2HandDataLogger.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2HandDataLogger.cs) | Stage 2 settings/cycle/session CSV rows, bone cache, openness and trajectory sampling. | `BeginSession()`, `BeginCycle()`, `SampleTrajectory()`, `EndCycle()`, `EndSessionScore()` |
| [Stage2OrbVisual.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2OrbVisual.cs) | Runtime shell/energy/charge-ring generation, hold-progress presentation, collection animation and reset. | `Initialize()`, `SetInteraction()`, `Collect()` |
| [Stage2ScoreUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2ScoreUI.cs) | Stage 2 score text API and generated RehabMenuSkin score-panel adapter. | `SetScore()`, `SetFinalScore()`, `Show()`, `Hide()` |
| [Stage2SessionRuntime.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2SessionRuntime.cs) | Static Stage 2 CurrentConfig holder; current settings flow passes config directly to BeginStage. | `Stage2SessionRuntime`, `CurrentConfig` |
| [Stage2SettingsUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2SettingsUI.cs) | Stage 2 original control references/callbacks, SetDefaults, config clamping, single-skeleton selection, stage start and PresentationSettings adapter. | `OnHandRightChanged()`, `OnHandLeftChanged()`, `OnHandBothChanged()`, `OnEndlessModeChanged()`, `OnTrialsAmountChanged()`, `OnUseTimeLimitChanged()`, `OnTimeLimitSecondsChanged()`, `OnDistanceNearChanged()`, `OnDistanceMediumChanged()`, `OnDistanceFarChanged()`, `OnDistanceRandomChanged()`, `OnTargetSizeSmallChanged()`, `OnTargetSizeMediumChanged()`, `OnTargetSizeLargeChanged()`, `OnTouchModeChanged()`, `OnHoldDurationSecondsChanged()`, `StartStage2()`, `SetDefaults()` |
| [Stage2StationaryGrab.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2StationaryGrab.cs) | Optional no-motion ITransformer and rigidbody freeze installer; not called by the current cycle controller. | `Initialize()`, `BeginTransform()`, `UpdateTransform()`, `EndTransform()`, `Install()` |
| [Stage2TouchDisappear.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage2/Stage2TouchDisappear.cs) | Collection effect wrapper; uses Stage2OrbVisual when ready, otherwise scale/fade. | `Initialize()`, `PlaySuccessEffect()` |
| [Stage3Config.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3Config.cs) | Stage 3 serializable settings, defaults/clamps. | `GetEffectiveTrials()`, `ClampValues()` |
| [Stage3CycleController.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3CycleController.cs) | Stage 3 session lifecycle, shuffled target pool, prepare/spawn/scale, interaction/timing, cycle/session logging and cleanup. | `BeginStage()`, `BackToMenuFromEndlessMode()`, `SetCurrentObjectTouchState()`, `EndStage()` |
| [Stage3FloatingTimerUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3FloatingTimerUI.cs) | Stage 3 timer wrapper that keeps legacy text bindings and delegates presentation to RehabTimerView. | `SetFollowTarget()`, `Show()`, `Hide()`, `SetTime()`, `SetExpiredZero()` |
| [Stage3HandDataLogger.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3HandDataLogger.cs) | Stage 3 settings/cycle/session CSV rows, bone cache, openness and trajectory sampling. | `BeginSession()`, `BeginCycle()`, `SampleTrajectory()`, `EndCycle()`, `EndSessionScore()` |
| [Stage3PlacementZone.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3PlacementZone.cs) | Current-target collider overlap state for the placement basket. | `SetCurrentObject()`, `ResetZone()` |
| [Stage3ScoreUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3ScoreUI.cs) | Stage 3 score text API and generated RehabMenuSkin score-panel adapter. | `SetScore()`, `SetFinalScore()`, `Show()`, `Hide()` |
| [Stage3SessionRuntime.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3SessionRuntime.cs) | Static Stage 3 CurrentConfig holder; current settings flow passes config directly to BeginStage. | `Stage3SessionRuntime`, `CurrentConfig` |
| [Stage3SettingsUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3SettingsUI.cs) | Stage 3 original control references/callbacks, SetDefaults, config clamping, single-skeleton selection, stage start and PresentationSettings adapter. | `OnHandRightChanged()`, `OnHandLeftChanged()`, `OnHandBothChanged()`, `OnEndlessModeChanged()`, `OnTrialsAmountChanged()`, `OnUseTimeLimitChanged()`, `OnTimeLimitSecondsChanged()`, `OnDistanceNearChanged()`, `OnDistanceMediumChanged()`, `OnDistanceFarChanged()`, `OnDistanceRandomChanged()`, `OnTargetSizeSmallChanged()`, `OnTargetSizeMediumChanged()`, `OnTargetSizeLargeChanged()`, `OnTouchModeChanged()`, `OnHoldDurationSecondsChanged()`, `StartStage3()`, `SetDefaults()` |
| [Stage3TouchDisappear.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage3/Stage3TouchDisappear.cs) | Placement success scale/fade feedback and PlacementSuccess resource-audio fallback. | `Initialize()`, `PlaySuccessEffect()` |
| [Stage4Config.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4Config.cs) | Stage 4 serializable settings, defaults/clamps. | `GetEffectiveTrials()`, `ClampValues()` |
| [Stage4CycleController.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4CycleController.cs) | Stage 4 session lifecycle, shuffled target pool, prepare/spawn/scale, interaction/timing, cycle/session logging and cleanup. | `BeginStage()`, `BackToMenuFromEndlessMode()`, `SetCurrentObjectTouchState()`, `EndStage()` |
| [Stage4DirectionArrowAnimator.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4DirectionArrowAnimator.cs) | Local forward arrow motion, fading, shrinking, and looping reset. | `material`, `colorProperty`, `originalColor` |
| [Stage4FloatingTimerUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4FloatingTimerUI.cs) | Stage 4 timer wrapper that keeps legacy text bindings and delegates presentation to RehabTimerView. | `SetFollowTarget()`, `Show()`, `Hide()`, `SetTime()`, `SetExpiredZero()` |
| [Stage4HandDataLogger.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4HandDataLogger.cs) | Stage 4 settings/cycle/session CSV rows, bone cache, openness and trajectory sampling; also path geometry/progress/distance measures. | `BeginSession()`, `BeginCycle()`, `SampleTrajectory()`, `EndCycle()`, `EndSessionScore()` |
| [Stage4PathController.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4PathController.cs) | Random path type/geometry, ring layout/clearance, ordered progress, wrong future-ring counts, and arrow visibility. | `SetupPath()`, `TryPassCheckpoint()`, `TryGetCurrentCheckpointPosition()`, `GetCheckpointPosition()`, `ResetPath()`, `HidePath()` |
| [Stage4PlacementZone.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4PlacementZone.cs) | Stage 4 current-target basket overlap state. | `SetCurrentObject()`, `ResetZone()` |
| [Stage4RingCheckpoint.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4RingCheckpoint.cs) | Direction-sensitive current-fruit trigger crossing and ordered checkpoint acceptance. | `Initialize()`, `ShowDirectionArrow()` |
| [Stage4RingVisual.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4RingVisual.cs) | Runtime resource-loaded machined ring/inlay and required-ring highlight. | `Initialize()`, `Highlight()` |
| [Stage4ScoreUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4ScoreUI.cs) | Stage 4 score text API and generated RehabMenuSkin score-panel adapter. | `SetScore()`, `SetFinalScore()`, `Show()`, `Hide()` |
| [Stage4SessionRuntime.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4SessionRuntime.cs) | Static Stage 4 CurrentConfig holder; current settings flow passes config directly to BeginStage. | `Stage4SessionRuntime`, `CurrentConfig` |
| [Stage4SettingsUI.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4SettingsUI.cs) | Stage 4 original control references/callbacks, SetDefaults, config clamping, single-skeleton selection, stage start and PresentationSettings adapter. | `OnHandRightChanged()`, `OnHandLeftChanged()`, `OnHandBothChanged()`, `OnEndlessModeChanged()`, `OnTrialsAmountChanged()`, `OnUseTimeLimitChanged()`, `OnTimeLimitSecondsChanged()`, `OnDistanceNearChanged()`, `OnDistanceMediumChanged()`, `OnDistanceFarChanged()`, `OnDistanceRandomChanged()`, `OnTargetSizeSmallChanged()`, `OnTargetSizeMediumChanged()`, `OnTargetSizeLargeChanged()`, `OnRingLargeChanged()`, `OnRingMediumChanged()`, `OnRingSmallChanged()`, `OnPathLowChanged()`, `OnPathMediumChanged()`, `OnPathHighChanged()`, `StartStage4()`, `SetDefaults()` |
| [Stage4TouchDisappear.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Stage4/Stage4TouchDisappear.cs) | Placement/path success scale/fade effect using enabled visible renderers. | `Initialize()`, `PlaySuccessEffect()` |
| [RehabMenuSkin.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/UI/RehabMenuSkin.cs) | Runtime main/settings/score cards, typed settings bindings, source UnityEvent adapters, visual layout and styling. | `Install()`, `CreateScore()`, `UpdateScore()`, `SetScoreVisible()`, `Rounded()` |
| [RehabTimerView.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/UI/RehabTimerView.cs) | Runtime world-space countdown card, progress bar, colors, and initial camera-relative placement. | `Initialize()`, `Show()`, `Hide()`, `SetTime()` |
| [RehabFruitColliderMeshes.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Visuals/RehabFruitColliderMeshes.cs) | Owns generated fruit collision meshes and destroys them with the object. | Unity lifecycle / serialized Inspector fields |
| [RehabFruitGrab.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Visuals/RehabFruitGrab.cs) | Meta ITransformer free-grab adapter that reinitializes relative constraints at grab start; installed by Stage 2. | `Initialize()`, `BeginTransform()`, `UpdateTransform()`, `EndTransform()`, `Install()` |
| [RehabStageVisuals.cs](SorokaHandsMetrics/Assets/Scripts/SorokaApp/Visuals/RehabStageVisuals.cs) | Resource-loaded fruit parts and table/basket materials; supported-name matching and collider-shape updates. | `Environment()`, `Fruit()` |
| [TablePlacementLock.cs](SorokaHandsMetrics/Assets/Scripts/TablePlacementLock.cs) | Table leveling/grab locking and PlayerPrefs JSON persistence using PLACEMENT_TABLE_POSE. | `LockAndSave()`, `Unlock()`, `LoadSavedPoseIfExists()`, `ClearSavedPose()` |
| [TablePlacementRuntime.cs](SorokaHandsMetrics/Assets/Scripts/TablePlacementRuntime.cs) | Table auto-wiring, process-memory pose save/load, and optional next-scene transition. | `SavePlacementAndGoToNextScene()`, `LoadPlacementIfAvailable()` |
| [BalloonPop.cs](SorokaHandsMetrics/Assets/SorokaBalloon/BalloonPop.cs) | Procedural balloon deformation/fragment burst, color application, pooling reset, and visual-only preview. | `SetColor()`, `ResetBalloon()`, `Pop()`, `PlayPop()` |
| [BalloonAssetValidation.cs](SorokaHandsMetrics/Assets/SorokaBalloon/Editor/BalloonAssetValidation.cs) | Editor-only prefab/resource validation menu and post-import check. | `ValidateFromMenu()` |

## Serialized scene reference

These tables record saved assignments/scalars on the current scene's stage controllers, loggers, settings adapters, and menu components. UI control references are listed by serialized field name and scene file ID as well as the resolved object label. Search the stage/component in Unity to inspect inherited prefab children. The tables intentionally preserve naming quirks such as capitalized `Stage3CycleController` and the Stage 3/4 CSV filenames.

<details>
<summary>RehabMenuController.cs — Stage1/RehabMenuController (component 549308542)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `mainMenuRoot` | `MainMenu {fileID: 488080662}` |
| `stage1SettingsRoot` | `Stage1SettingsUI {fileID: 710021344}` |
| `stage2SettingsRoot` | `Stage2SettingsUI {fileID: 1079977856}` |
| `stage3SettingsRoot` | `{fileID: 0}` |
| `stage4SettingsRoot` | `{fileID: 0}` |

</details>

<details>
<summary>RehabMenuController.cs — Stage2/RehabMenuController (component 53826036)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `mainMenuRoot` | `MainMenu {fileID: 488080662}` |
| `stage1SettingsRoot` | `Stage1SettingsUI {fileID: 710021344}` |
| `stage2SettingsRoot` | `Stage2SettingsUI {fileID: 1079977856}` |
| `stage3SettingsRoot` | `{fileID: 0}` |
| `stage4SettingsRoot` | `{fileID: 0}` |

</details>

<details>
<summary>RehabMenuController.cs — Stage3/RehabMenuController (component 62403673)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `mainMenuRoot` | `MainMenu {fileID: 488080662}` |
| `stage1SettingsRoot` | `Stage1SettingsUI {fileID: 710021344}` |
| `stage2SettingsRoot` | `Stage2SettingsUI {fileID: 1079977856}` |
| `stage3SettingsRoot` | `Stage3SettingsUI {fileID: 1249252644}` |
| `stage4SettingsRoot` | `Stage4SettingsUI {fileID: 1045238234}` |

</details>

<details>
<summary>RehabMenuController.cs — Stage4/RehabMenuController (component 271771799)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `mainMenuRoot` | `MainMenu {fileID: 488080662}` |
| `stage1SettingsRoot` | `Stage1SettingsUI {fileID: 710021344}` |
| `stage2SettingsRoot` | `Stage2SettingsUI {fileID: 1079977856}` |
| `stage3SettingsRoot` | `Stage3SettingsUI {fileID: 1249252644}` |
| `stage4SettingsRoot` | `Stage4SettingsUI {fileID: 1045238234}` |

</details>

<details>
<summary>Stage1CycleController.cs — Stage1/Stage1CycleController (component 1173919949)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `timerUI` | `Stage1/Stage1FloatingTimerUI {fileID: 885392651}` |
| `rehabMenuController` | `Stage1/RehabMenuController {fileID: 549308542}` |
| `scoreUI` | `Stage1/Scoring {fileID: 1875383289}` |
| `dataLogger` | `Stage1/Stage1HandDataLogger {fileID: 1720613147}` |
| `timeoutPauseSeconds` | `2` |
| `successPauseSeconds` | `2` |
| `showRedZeroSeconds` | `0.2` |
| `touchLossGraceSeconds` | `0.5` |
| `spawnReference` | `Stage1/Stage1SpawnReference {fileID: 1707636923}` |
| `nearDistance` | `0.05` |
| `mediumDistance` | `0.1` |
| `farDistance` | `0.15` |
| `horizontalSpread` | `0.18` |
| `verticalSpread` | `0.12` |
| `smallScaleMultiplier` | `0.6` |
| `mediumScaleMultiplier` | `1` |
| `largeScaleMultiplier` | `2` |
| `backToMenuButton` | `{fileID: 0}` |

</details>

<details>
<summary>Stage1HandDataLogger.cs — Stage1/Stage1HandDataLogger (component 1720613147)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `subjectId` | `1` |
| `resultsFileName` | `stage1_results.csv` |
| `trajectoryFileName` | `stage1_hand_trajectory.csv` |
| `trajectoryLogHz` | `30` |
| `closedThreshold` | `0.02` |
| `openThreshold` | `0.15` |

</details>

<details>
<summary>Stage1SettingsUI.cs — Stage1SettingsUI (component 710021345)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `rehabMenuController` | `Stage1/RehabMenuController {fileID: 549308542}` |
| `stage1CycleController` | `Stage1/Stage1CycleController {fileID: 1173919949}` |
| `stage1ObjectsParent` | `Stage1/Stage1Objects {fileID: 1054237828}` |
| `rightHandSkeleton` | `OVRHandPrefab {fileID: 1128144244}` |
| `leftHandSkeleton` | `OVRHandPrefab {fileID: 1357738591}` |
| `trialsSlider` | `SmallSlider_LabelsAndIcons {fileID: 2079000505}` |
| `timeLimitSlider` | `SmallSlider_LabelsAndIcons {fileID: 1940082134}` |
| `holdDurationSlider` | `SmallSlider_LabelsAndIcons {fileID: 470677119}` |
| `trialsValueText` | `Stage1/Section/TrialsText/Label {fileID: 307712641}` |
| `timeLimitValueText` | `Stage1/Section/TimeLimitText/Label {fileID: 2083638425}` |
| `holdDurationValueText` | `Stage1/Content/ObjectInteractionSection/Section/GrabDurationText/Label {fileID: 914323848}` |
| `handRightToggle` | `RightHandButtonShelf {fileID: 1994935956}` |
| `handLeftToggle` | `LeftHandButtonShelf {fileID: 1436364079}` |
| `handBothToggle` | `BothHandsButtonShelf {fileID: 1930480070}` |
| `distanceNearToggle` | `NearButtonShelf {fileID: 962141025}` |
| `distanceMediumToggle` | `MediumButtonShelf {fileID: 1364006248}` |
| `distanceFarToggle` | `FarButtonShelf {fileID: 1977523681}` |
| `distanceRandomToggle` | `RandomButtonShelf {fileID: 2027006838}` |
| `sizeSmallToggle` | `SmallButtonShelf {fileID: 1108517653}` |
| `sizeMediumToggle` | `MediumButtonShelf {fileID: 1640567884}` |
| `sizeLargeToggle` | `LargeButtonShelf {fileID: 1546010789}` |
| `endlessModeToggle` | `ToggleSwitchButton {fileID: 1770462311}` |
| `timeLimitToggle` | `ToggleSwitchButton {fileID: 2143998185}` |
| `touchModeToggle` | `ToggleSwitchButton {fileID: 1626857706}` |

</details>

<details>
<summary>Stage2CycleController.cs — Stage2/Stage2CycleController (component 1389359835)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `timerUI` | `Stage2/Stage2FloatingTimerUI {fileID: 991760385}` |
| `rehabMenuController` | `Stage2/RehabMenuController {fileID: 53826036}` |
| `scoreUI` | `Stage2/Scoring {fileID: 141873720}` |
| `dataLogger` | `Stage2/Stage2HandDataLogger {fileID: 1770463558}` |
| `rightHandInteractor` | `RightControllerAnchor_old {fileID: 1039521968}` |
| `leftHandInteractor` | `RightControllerAnchor_old {fileID: 545385714}` |
| `timeoutPauseSeconds` | `2` |
| `successPauseSeconds` | `2` |
| `showRedZeroSeconds` | `0.2` |
| `touchLossGraceSeconds` | `0.5` |
| `spawnReference` | `Stage2/Stage2SpawnReference {fileID: 1076986046}` |
| `nearDistance` | `0.05` |
| `mediumDistance` | `0.1` |
| `farDistance` | `0.15` |
| `horizontalSpread` | `0.18` |
| `verticalSpread` | `0.12` |
| `smallScaleMultiplier` | `0.8` |
| `mediumScaleMultiplier` | `1` |
| `largeScaleMultiplier` | `1.2` |
| `backToMenuButton` | `{fileID: 0}` |

</details>

<details>
<summary>Stage2HandDataLogger.cs — Stage2/Stage2HandDataLogger (component 1770463558)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `subjectId` | `1` |
| `resultsFileName` | `stage2_results.csv` |
| `trajectoryFileName` | `stage2_hand_trajectory.csv` |
| `trajectoryLogHz` | `30` |
| `closedThreshold` | `0.02` |
| `openThreshold` | `0.15` |

</details>

<details>
<summary>Stage2SettingsUI.cs — Stage2SettingsUI (component 1279046352)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `rehabMenuController` | `Stage2/RehabMenuController {fileID: 53826036}` |
| `stage2CycleController` | `Stage2/Stage2CycleController {fileID: 1389359835}` |
| `stage2ObjectsParent` | `Stage2/Objects {fileID: 809081062}` |
| `rightHandSkeleton` | `OVRHandPrefab {fileID: 1128144244}` |
| `leftHandSkeleton` | `OVRHandPrefab {fileID: 1357738591}` |
| `trialsSlider` | `SmallSlider_LabelsAndIcons {fileID: 448898147}` |
| `timeLimitSlider` | `SmallSlider_LabelsAndIcons {fileID: 102604235}` |
| `holdDurationSlider` | `SmallSlider_LabelsAndIcons {fileID: 80914725}` |
| `trialsValueText` | `Stage2/Section/TrialsText/Label {fileID: 1614585230}` |
| `timeLimitValueText` | `Stage2/Section/TimeLimitText/Label {fileID: 1549295572}` |
| `holdDurationValueText` | `Stage2/Content/ObjectInteractionSection/Section/GrabDurationText/Label {fileID: 852040320}` |
| `handRightToggle` | `RightHandButtonShelf {fileID: 366728805}` |
| `handLeftToggle` | `LeftHandButtonShelf {fileID: 36608237}` |
| `handBothToggle` | `BothHandsButtonShelf {fileID: 2066297127}` |
| `distanceNearToggle` | `NearButtonShelf {fileID: 1115238513}` |
| `distanceMediumToggle` | `MediumButtonShelf {fileID: 1397707729}` |
| `distanceFarToggle` | `FarButtonShelf {fileID: 883962942}` |
| `distanceRandomToggle` | `RandomButtonShelf {fileID: 990901758}` |
| `sizeSmallToggle` | `SmallButtonShelf {fileID: 773322249}` |
| `sizeMediumToggle` | `MediumButtonShelf {fileID: 1733298446}` |
| `sizeLargeToggle` | `LargeButtonShelf {fileID: 1028021961}` |
| `endlessModeToggle` | `ToggleSwitchButton {fileID: 288363808}` |
| `timeLimitToggle` | `ToggleSwitchButton {fileID: 859396324}` |
| `touchModeToggle` | `ToggleSwitchButton {fileID: 918554765}` |

</details>

<details>
<summary>Stage3CycleController.cs — Stage3/Stage3CycleController (component 796139711)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `timerUI` | `Stage3/Stage3FloatingTimerUI {fileID: 1808905288}` |
| `rehabMenuController` | `Stage3/RehabMenuController {fileID: 62403673}` |
| `scoreUI` | `Stage3/Scoring {fileID: 614628276}` |
| `dataLogger` | `Stage3/Stage3HandDataLogger {fileID: 1552734948}` |
| `rightHandInteractor` | `RightControllerAnchor_old {fileID: 1039521968}` |
| `leftHandInteractor` | `RightControllerAnchor_old {fileID: 545385714}` |
| `tableObject` | `Table {fileID: 1609979012}` |
| `tableLoweringMeters` | `0.1` |
| `tableCollider` | `Table {fileID: 1609979015}` |
| `placementTarget` | `Stage3/Stage3PlacementTarget/FruitBasket {fileID: 2105415652}` |
| `placementZone` | `FruitBasket {fileID: 2105415655}` |
| `tableHalfWidth` | `0.35` |
| `tableHalfDepth` | `0.25` |
| `objectHeightOffset` | `0.06` |
| `basketHeightOffset` | `0.02` |
| `minimumObjectBasketDistance` | `0.25` |
| `randomPositionAttempts` | `30` |
| `timeoutPauseSeconds` | `2` |
| `successPauseSeconds` | `2` |
| `showRedZeroSeconds` | `0.2` |
| `spawnReference` | `Stage3/Stage3SpawnReference {fileID: 1582725052}` |
| `smallScaleMultiplier` | `0.8` |
| `mediumScaleMultiplier` | `1` |
| `largeScaleMultiplier` | `1.2` |
| `basketSmallScaleMultiplier` | `0.8` |
| `basketMediumScaleMultiplier` | `1` |
| `basketLargeScaleMultiplier` | `1.2` |
| `backToMenuButton` | `{fileID: 0}` |

</details>

<details>
<summary>Stage3HandDataLogger.cs — Stage3/Stage3HandDataLogger (component 1552734948)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `subjectId` | `1` |
| `resultsFileName` | `Stage3_results.csv` |
| `trajectoryFileName` | `Stage3_hand_trajectory.csv` |
| `trajectoryLogHz` | `30` |
| `closedThreshold` | `0.02` |
| `openThreshold` | `0.15` |

</details>

<details>
<summary>Stage3SettingsUI.cs — Stage3SettingsUI (component 1249252649)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `rehabMenuController` | `Stage3/RehabMenuController {fileID: 62403673}` |
| `Stage3CycleController` | `Stage3/Stage3CycleController {fileID: 796139711}` |
| `Stage3ObjectsParent` | `Stage3/Objects {fileID: 89899463}` |
| `rightHandSkeleton` | `OVRHandPrefab {fileID: 1128144244}` |
| `leftHandSkeleton` | `OVRHandPrefab {fileID: 1357738591}` |
| `trialsSlider` | `SmallSlider_LabelsAndIcons {fileID: 1927657501}` |
| `timeLimitSlider` | `SmallSlider_LabelsAndIcons {fileID: 1135322620}` |
| `holdDurationSlider` | `SmallSlider_LabelsAndIcons {fileID: 606314757}` |
| `trialsValueText` | `Stage3/Section/TrialsText/Label {fileID: 1781219789}` |
| `timeLimitValueText` | `Stage3/Section/TimeLimitText/Label {fileID: 692049004}` |
| `holdDurationValueText` | `Stage3/Content/ObjectInteractionSection/Section/GrabDurationText/Label {fileID: 2024979277}` |
| `handRightToggle` | `RightHandButtonShelf {fileID: 670795919}` |
| `handLeftToggle` | `LeftHandButtonShelf {fileID: 2021771531}` |
| `handBothToggle` | `BothHandsButtonShelf {fileID: 1928133893}` |
| `distanceNearToggle` | `NearButtonShelf {fileID: 1759431296}` |
| `distanceMediumToggle` | `MediumButtonShelf {fileID: 1844716037}` |
| `distanceFarToggle` | `FarButtonShelf {fileID: 1810026293}` |
| `distanceRandomToggle` | `RandomButtonShelf {fileID: 1384068149}` |
| `sizeSmallToggle` | `SmallButtonShelf {fileID: 2109674011}` |
| `sizeMediumToggle` | `MediumButtonShelf {fileID: 168923198}` |
| `sizeLargeToggle` | `LargeButtonShelf {fileID: 1569490204}` |
| `endlessModeToggle` | `ToggleSwitchButton {fileID: 1819672837}` |
| `timeLimitToggle` | `ToggleSwitchButton {fileID: 1045258733}` |
| `touchModeToggle` | `ToggleSwitchButton {fileID: 825384041}` |

</details>

<details>
<summary>Stage4CycleController.cs — Stage4/Stage4CycleController (component 439062684)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `timerUI` | `Stage4/Stage4FloatingTimerUI {fileID: 672011687}` |
| `rehabMenuController` | `Stage4/RehabMenuController {fileID: 271771799}` |
| `scoreUI` | `Stage4/Scoring {fileID: 1564129137}` |
| `dataLogger` | `Stage4/Stage4HandDataLogger {fileID: 1634347678}` |
| `rightHandInteractor` | `RightControllerAnchor_old {fileID: 1039521968}` |
| `leftHandInteractor` | `RightControllerAnchor_old {fileID: 545385714}` |
| `tableObject` | `Table {fileID: 514898458}` |
| `tableCollider` | `Table {fileID: 514898459}` |
| `placementTarget` | `Stage4/Stage4PlacementTarget/FruitBasket {fileID: 1924978424}` |
| `placementZone` | `FruitBasket {fileID: 1924978428}` |
| `pathController` | `Stage4/Path {fileID: 122879407}` |
| `tableHalfWidth` | `0.35` |
| `tableHalfDepth` | `0.25` |
| `objectHeightOffset` | `0.06` |
| `basketHeightOffset` | `0.02` |
| `minimumObjectBasketDistance` | `0.8` |
| `randomPositionAttempts` | `100` |
| `timeoutPauseSeconds` | `2` |
| `successPauseSeconds` | `2` |
| `showRedZeroSeconds` | `0.2` |
| `spawnReference` | `Stage4/Stage4SpawnReference {fileID: 753034628}` |
| `smallScaleMultiplier` | `0.8` |
| `mediumScaleMultiplier` | `1` |
| `largeScaleMultiplier` | `1.2` |
| `basketSmallScaleMultiplier` | `0.8` |
| `basketMediumScaleMultiplier` | `1` |
| `basketLargeScaleMultiplier` | `1.2` |
| `backToMenuButton` | `{fileID: 0}` |

</details>

<details>
<summary>Stage4HandDataLogger.cs — Stage4/Stage4HandDataLogger (component 1634347678)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `subjectId` | `1` |
| `resultsFileName` | `Stage4_results.csv` |
| `trajectoryFileName` | `Stage4_hand_trajectory.csv` |
| `trajectoryLogHz` | `30` |
| `pathController` | `Stage4/Path {fileID: 122879407}` |
| `basketTransform` | `Stage4/Stage4PlacementTarget/FruitBasket {fileID: 1924978424}` |
| `placementZone` | `FruitBasket {fileID: 1924978428}` |
| `closedThreshold` | `0.02` |
| `openThreshold` | `0.15` |

</details>

<details>
<summary>Stage4PathController.cs — Stage4/Path (component 122879407)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `tableCollider` | `Table {fileID: 514898459}` |
| `ringTableClearance` | `0.04` |
| `largeRingScale` | `1.2` |
| `mediumRingScale` | `1` |
| `smallRingScale` | `0.8` |
| `lowHeight` | `0.1` |
| `mediumHeight` | `0.2` |
| `highHeight` | `0.3` |
| `normalPathEndpointPadding` | `0.12` |
| `lateralAmplitudeMultiplier` | `0.65` |
| `towerVerticalSpacingMultiplier` | `0.6` |
| `towerSideOffsetMultiplier` | `0.75` |
| `checkpoints` (ordered array) | `{fileID: 409403304}`<br>`{fileID: 265006412}`<br>`{fileID: 1720715716}` |

</details>

<details>
<summary>Stage4RingCheckpoint.cs — Stage4/Path/Ring1 (component 409403304)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `crossingEpsilon` | `0.005` |
| `directionArrow` | `DirectionArrow {fileID: 148259644}` |
| `arrowModelForwardAxis` | `1` |
| `arrowExtraRotation` | `{x: 0, y: 0, z: 0}` |
| `audioSource` | `{fileID: 0}` |
| `successSound` | [SorokaHandsMetrics/Assets/Sounds/Stage 4/SuccessRingPassthrough.mp3](SorokaHandsMetrics/Assets/Sounds/Stage%204/SuccessRingPassthrough.mp3) — `{fileID: 8300000, guid: 38b7e968c018feb41a220d3a12c7454e, type: 3}` |
| `successSoundVolume` | `1` |

</details>

<details>
<summary>Stage4RingCheckpoint.cs — Stage4/Path/Ring2 (component 265006412)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `crossingEpsilon` | `0.005` |
| `directionArrow` | `DirectionArrow {fileID: 1402779208}` |
| `arrowModelForwardAxis` | `1` |
| `arrowExtraRotation` | `{x: 0, y: 0, z: 0}` |
| `audioSource` | `{fileID: 0}` |
| `successSound` | [SorokaHandsMetrics/Assets/Sounds/Stage 4/SuccessRingPassthrough.mp3](SorokaHandsMetrics/Assets/Sounds/Stage%204/SuccessRingPassthrough.mp3) — `{fileID: 8300000, guid: 38b7e968c018feb41a220d3a12c7454e, type: 3}` |
| `successSoundVolume` | `1` |

</details>

<details>
<summary>Stage4RingCheckpoint.cs — Stage4/Path/Ring3 (component 1720715716)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `crossingEpsilon` | `0.005` |
| `directionArrow` | `DirectionArrow {fileID: 280269439}` |
| `arrowModelForwardAxis` | `1` |
| `arrowExtraRotation` | `{x: 0, y: 0, z: 0}` |
| `audioSource` | `{fileID: 0}` |
| `successSound` | [SorokaHandsMetrics/Assets/Sounds/Stage 4/SuccessRingPassthrough.mp3](SorokaHandsMetrics/Assets/Sounds/Stage%204/SuccessRingPassthrough.mp3) — `{fileID: 8300000, guid: 38b7e968c018feb41a220d3a12c7454e, type: 3}` |
| `successSoundVolume` | `1` |

</details>

<details>
<summary>Stage4SettingsUI.cs — Stage4SettingsUI (component 1045238239)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `rehabMenuController` | `Stage4/RehabMenuController {fileID: 271771799}` |
| `stage4CycleController` | `Stage4/Stage4CycleController {fileID: 439062684}` |
| `stage4ObjectsParent` | `Stage4/Objects {fileID: 1719222160}` |
| `rightHandSkeleton` | `OVRHandPrefab {fileID: 1128144244}` |
| `leftHandSkeleton` | `OVRHandPrefab {fileID: 1357738591}` |
| `trialsSlider` | `SmallSlider_LabelsAndIcons {fileID: 570337518}` |
| `timeLimitSlider` | `SmallSlider_LabelsAndIcons {fileID: 326289227}` |
| `trialsValueText` | `Stage4/Section/TrialsText/Label {fileID: 52791685}` |
| `timeLimitValueText` | `Stage4/Section/TimeLimitText/Label {fileID: 1689927241}` |
| `handRightToggle` | `RightHandButtonShelf {fileID: 1134568621}` |
| `handLeftToggle` | `LeftHandButtonShelf {fileID: 390946301}` |
| `handBothToggle` | `BothHandsButtonShelf {fileID: 1522296944}` |
| `distanceNearToggle` | `NearButtonShelf {fileID: 176062977}` |
| `distanceMediumToggle` | `MediumButtonShelf {fileID: 534981022}` |
| `distanceFarToggle` | `FarButtonShelf {fileID: 652369516}` |
| `distanceRandomToggle` | `RandomButtonShelf {fileID: 499161789}` |
| `sizeSmallToggle` | `SmallButtonShelf {fileID: 1058362286}` |
| `sizeMediumToggle` | `MediumButtonShelf {fileID: 665047923}` |
| `sizeLargeToggle` | `LargeButtonShelf {fileID: 2091443769}` |
| `endlessModeToggle` | `ToggleSwitchButton {fileID: 1609675863}` |
| `timeLimitToggle` | `ToggleSwitchButton {fileID: 668453445}` |
| `ringLargeToggle` | `LargeRingButtonShelf {fileID: 1747955798}` |
| `ringMediumToggle` | `MediumRingButtonShelf {fileID: 2095203297}` |
| `ringSmallToggle` | `SmallRingButtonShelf {fileID: 790224207}` |
| `pathLowToggle` | `LowRingHeightButtonShelf {fileID: 1879083992}` |
| `pathMediumToggle` | `MediumRingHeightButtonShelf {fileID: 1528893737}` |
| `pathHighToggle` | `HighRingHeightButtonShelf {fileID: 316725041}` |

</details>


## Exact CSV header reference

The following headers are extracted from the logger source at the documented baseline. Wrapping is for readability; each file's actual header is a single comma-separated line. They are the reference for column names and ordering; a settings/score row can leave many cycle/sample columns empty.

### Stage 1

**Results — 36 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,TouchMode,HoldDurationSeconds,CycleIndex,ObjectName,CycleResult,TotalTime_s,MaxContinuousTouch_s,MaxOpenness_pct,MaxOpennessDist_m,InitialDistance_m,DistancePalmOpened_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,ObjectRot_x,ObjectRot_y,ObjectRot_z,ObjectRot_w,ObjectScale_x,ObjectScale_y,ObjectScale_z,SessionScore,SessionTotalCycles,SessionSuccessRatePercent
```

**Trajectory — 42 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,TouchMode,HoldDurationSeconds,CycleIndex,ObjectName,tSinceCycleStart_s,IsTouchingObject,CurrentContinuousTouch_s,Openness_pct,ThumbIndexDistance_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,Wrist_x,Wrist_y,Wrist_z,ThumbTip_x,ThumbTip_y,ThumbTip_z,IndexTip_x,IndexTip_y,IndexTip_z,MiddleTip_x,MiddleTip_y,MiddleTip_z,RingTip_x,RingTip_y,RingTip_z,PinkyTip_x,PinkyTip_y,PinkyTip_z
```

### Stage 2

**Results — 36 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,TouchMode,HoldDurationSeconds,CycleIndex,ObjectName,CycleResult,TotalTime_s,MaxContinuousTouch_s,MaxOpenness_pct,MaxOpennessDist_m,InitialDistance_m,DistancePalmOpened_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,ObjectRot_x,ObjectRot_y,ObjectRot_z,ObjectRot_w,ObjectScale_x,ObjectScale_y,ObjectScale_z,SessionScore,SessionTotalCycles,SessionSuccessRatePercent
```

**Trajectory — 42 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,TouchMode,HoldDurationSeconds,CycleIndex,ObjectName,tSinceCycleStart_s,IsTouchingObject,CurrentContinuousTouch_s,Openness_pct,ThumbIndexDistance_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,Wrist_x,Wrist_y,Wrist_z,ThumbTip_x,ThumbTip_y,ThumbTip_z,IndexTip_x,IndexTip_y,IndexTip_z,MiddleTip_x,MiddleTip_y,MiddleTip_z,RingTip_x,RingTip_y,RingTip_z,PinkyTip_x,PinkyTip_y,PinkyTip_z
```

### Stage 3

**Results — 36 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,TouchMode,HoldDurationSeconds,CycleIndex,ObjectName,CycleResult,TotalTime_s,MaxContinuousTouch_s,MaxOpenness_pct,MaxOpennessDist_m,InitialDistance_m,DistancePalmOpened_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,ObjectRot_x,ObjectRot_y,ObjectRot_z,ObjectRot_w,ObjectScale_x,ObjectScale_y,ObjectScale_z,SessionScore,SessionTotalCycles,SessionSuccessRatePercent
```

**Trajectory — 42 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,TouchMode,HoldDurationSeconds,CycleIndex,ObjectName,tSinceCycleStart_s,IsTouchingObject,CurrentContinuousTouch_s,Openness_pct,ThumbIndexDistance_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,Wrist_x,Wrist_y,Wrist_z,ThumbTip_x,ThumbTip_y,ThumbTip_z,IndexTip_x,IndexTip_y,IndexTip_z,MiddleTip_x,MiddleTip_y,MiddleTip_z,RingTip_x,RingTip_y,RingTip_z,PinkyTip_x,PinkyTip_y,PinkyTip_z
```

### Stage 4

**Results — 58 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,RingSize,PathHeight,CycleIndex,ObjectName,CycleResult,TotalTime_s,MaxContinuousGrab_s,MaxOpenness_pct,MaxOpennessDist_m,InitialDistance_m,DistancePalmOpened_m,ActualPathLength_m,IdealCenterlinePathLength_m,DirectFruitBasketDistance_m,FinalDistanceToBasket_m,WrongCheckpointCount,CheckpointsCompleted,PathCompleted,FruitStart_x,FruitStart_y,FruitStart_z,BasketPos_x,BasketPos_y,BasketPos_z,Ring1_x,Ring1_y,Ring1_z,Ring2_x,Ring2_y,Ring2_z,Ring3_x,Ring3_y,Ring3_z,ObjectPos_x,ObjectPos_y,ObjectPos_z,ObjectRot_x,ObjectRot_y,ObjectRot_z,ObjectRot_w,ObjectScale_x,ObjectScale_y,ObjectScale_z,SessionScore,SessionTotalCycles,SessionSuccessRatePercent
```

**Trajectory — 62 columns**

```text
RowType,Subject,SessionID,UnixTime_s,Stage,HandSelection,EndlessMode,TrialsAmount,UseTimeLimit,TimeLimitSeconds,TargetDistance,TargetSize,RingSize,PathHeight,CycleIndex,ObjectName,tSinceCycleStart_s,IsObjectGrabbed,CurrentContinuousGrab_s,Openness_pct,ThumbIndexDistance_m,ObjectPos_x,ObjectPos_y,ObjectPos_z,BasketPos_x,BasketPos_y,BasketPos_z,Ring1_x,Ring1_y,Ring1_z,Ring2_x,Ring2_y,Ring2_z,Ring3_x,Ring3_y,Ring3_z,NextRequiredRing,CheckpointsCompleted,PathCompleted,WrongCheckpointCount,BasketObjectInside,DistanceToCurrentRing_m,DistanceToBasket_m,ActualPathLengthSoFar_m,Wrist_x,Wrist_y,Wrist_z,ThumbTip_x,ThumbTip_y,ThumbTip_z,IndexTip_x,IndexTip_y,IndexTip_z,MiddleTip_x,MiddleTip_y,MiddleTip_z,RingTip_x,RingTip_y,RingTip_z,PinkyTip_x,PinkyTip_y,PinkyTip_z
```


## Complete prefab asset index

This index lists every tracked `.prefab` asset on this branch. FBX/GLB imports can also appear as prefab-like scene instances; their source paths are covered in the asset map and serialized reference tables. Meta package prefabs are dependencies rather than repository-tracked prefab files.

- [Assets/Prefabs/ExperimentRoot.prefab](SorokaHandsMetrics/Assets/Prefabs/ExperimentRoot.prefab)
- [Assets/Prefabs/HeightManager.prefab](SorokaHandsMetrics/Assets/Prefabs/HeightManager.prefab)
- [Assets/Prefabs/Objects.prefab](SorokaHandsMetrics/Assets/Prefabs/Objects.prefab)
- [Assets/Prefabs/Objects2.prefab](SorokaHandsMetrics/Assets/Prefabs/Objects2.prefab)
- [Assets/Prefabs/Player.prefab](SorokaHandsMetrics/Assets/Prefabs/Player.prefab)
- [Assets/Prefabs/TransparentCube.prefab](SorokaHandsMetrics/Assets/Prefabs/TransparentCube.prefab)
- [Assets/Shield Shader FREE/Prefabs/Capsule.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Capsule.prefab)
- [Assets/Shield Shader FREE/Prefabs/Ghost.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Ghost.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_1.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_1.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_10.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_10.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_2.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_2.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_3.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_3.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_4.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_4.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_5.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_5.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_6.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_6.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_7.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_7.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_8.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_8.prefab)
- [Assets/Shield Shader FREE/Prefabs/Shield FX_ FREE_9.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Shield%20FX_%20FREE_9.prefab)
- [Assets/Shield Shader FREE/Prefabs/Sphere UV.prefab](SorokaHandsMetrics/Assets/Shield%20Shader%20FREE/Prefabs/Sphere%20UV.prefab)
- [Assets/SorokaBalloon/RealisticBalloon.prefab](SorokaHandsMetrics/Assets/SorokaBalloon/RealisticBalloon.prefab)
- [Assets/Tables and Chairs/Prefabs/Chair1.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Chair1.prefab)
- [Assets/Tables and Chairs/Prefabs/Chair2.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Chair2.prefab)
- [Assets/Tables and Chairs/Prefabs/Chair3.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Chair3.prefab)
- [Assets/Tables and Chairs/Prefabs/Chair4.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Chair4.prefab)
- [Assets/Tables and Chairs/Prefabs/Chair5.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Chair5.prefab)
- [Assets/Tables and Chairs/Prefabs/Table1.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Table1.prefab)
- [Assets/Tables and Chairs/Prefabs/Table2.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Table2.prefab)
- [Assets/Tables and Chairs/Prefabs/Table3.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Table3.prefab)
- [Assets/Tables and Chairs/Prefabs/Table4.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Table4.prefab)
- [Assets/Tables and Chairs/Prefabs/Table5.prefab](SorokaHandsMetrics/Assets/Tables%20and%20Chairs/Prefabs/Table5.prefab)

## Documentation verification

This guide was checked against commit `2daa115` using tracked C# files, scene/prefab YAML, asset `.meta` GUIDs, package manifests, build settings, and player settings. Repository links were checked locally. No application code/assets were changed for this documentation update. Unity/headset execution was not performed, so source-level observations and runtime validation remain distinct.
