# Real vs Virtual Object Reaching Experiment

This branch contains the Unity/Meta XR application for the real-versus-virtual reaching and grasping experiment. Participants reach toward named objects, while the application records time to grab, thumb–index opening, wrist-to-object distances, and hand trajectories. Physical objects are represented by aligned virtual proxies; during trials the proxies' meshes are hidden while their interaction components remain available.

**Branch:** `real-vs-virtual-object`  
**Code baseline documented:** `e582430` — `Update OVRHandCountdownCycle.cs`  
**Documentation reviewed:** December 3, 2026  
**Unity project directory:** [`SorokaHandsMetrics/`](SorokaHandsMetrics/)  
**Current build entry scene:** [`Assets/Scenes/SetupSceneTest.unity`](SorokaHandsMetrics/Assets/Scenes/SetupSceneTest.unity)

The separate rehabilitation application is documented in the [Soroka-Rehab-Project README](https://github.com/Linder34/SorokaHandsMetrics/blob/Soroka-Rehab-Project/README.md). That branch descends from this experiment branch and adds the four rehab stages. `real_vs_object` is an older, separate branch; use the hyphenated `real-vs-virtual-object` branch for the experiment version described here.

All `Assets/...`, `Packages/...`, and `ProjectSettings/...` paths below are relative to the **nested Unity project**, not the Git repository root. Scene hierarchy paths identify objects in the Hierarchy window; they are not disk folders. Expand prefab instances to see their children. Serialized scene/prefab values take precedence over C# field initializers.

## Contents

- [Opening and running the project](#opening-and-running-the-project)
- [Repository and asset layout](#repository-and-asset-layout)
- [Scenes and build configuration](#scenes-and-build-configuration)
- [Active experiment scene and Inspector wiring](#active-experiment-scene-and-inspector-wiring)
- [Object sets, prefabs, models, and audio](#object-sets-prefabs-models-and-audio)
- [Experiment code and trial lifecycle](#experiment-code-and-trial-lifecycle)
- [Placement and menu systems](#placement-and-menu-systems)
- [Measurements and output files](#measurements-and-output-files)
- [Changing or extending the experiment](#changing-or-extending-the-experiment)
- [Troubleshooting and current implementation limits](#troubleshooting-and-current-implementation-limits)
- [Complete custom script index](#complete-custom-script-index)
- [Serialized scene reference](#serialized-scene-reference)

## Opening and running the project

### Required project environment

The checked-in configuration specifies:

| Item | Checked-in value |
|---|---|
| Unity Editor | **2022.3.8f1**, revision `b5eafc012955` |
| Meta XR All-in-One SDK | `com.meta.xr.sdk.all` **72.0.0** |
| Meta interaction OVR samples | `com.meta.xr.sdk.interaction.ovr.samples` **69.0.1** |
| XR Interaction Toolkit | **2.4.3** |
| OpenXR | **1.8.2** |
| TextMesh Pro | **3.0.6** |
| glTFast | **6.14.1** |
| Android product name | `HandReachingExperiment_beta_v1` |
| Android application identifier | `com.MaidenbaumLab.HandReachingExperiment_beta_v1` |
| Android minimum API | **29** |
| Android architecture / scripting backend | **ARM64 / IL2CPP** |

The package manifest also includes Unity UI, Timeline, Visual Scripting, and Unity's built-in modules. See [`Packages/manifest.json`](SorokaHandsMetrics/Packages/manifest.json) for direct dependencies and [`Packages/packages-lock.json`](SorokaHandsMetrics/Packages/packages-lock.json) for resolved dependencies. The direct Meta packages have different recorded versions; preserve the manifest/lock pair when reproducing this revision.

### First run

1. Select the `real-vs-virtual-object` branch with your Git client. Save Unity scene changes before switching branches.
2. In Unity Hub, add the **`SorokaHandsMetrics` subdirectory** that contains `Assets`, `Packages`, and `ProjectSettings`.
3. Open it with Unity 2022.3.8f1 and let packages/assets import. Install that editor's Android Build Support modules when building for the headset.
4. Open `Assets/Scenes/SetupSceneTest.unity`.
5. Inspect the right-hand skeleton/interactor, `MenuModeController`, object containers, and dialog references described below.
6. Use the scene's main menu to enter workspace placement, align virtual proxies with physical objects, then return and start Trial 1 or Trial 2.
7. Run the hand-tracked interaction on the configured Meta/OVR headset setup. Editor Play Mode is useful for scene and UI inspection, but does not by itself establish that the required skeleton/interactor data is present.

### Android build

In **File > Build Settings**, select Android and verify the enabled scene is `Assets/Scenes/SetupSceneTest.unity`. The committed build configuration enables only that scene. The older multi-scene buttons require their destination scenes to be enabled if you choose to use them.

Build an APK to a build/output directory, install it on the test device through your normal Unity/ADB workflow, and verify placement, both object sets, audio, reset, acceptance, and CSV output on the device. The product/package settings above determine the installed application and its data directory. This README was checked against source and serialized assets; it is not a headset test report.

## Repository and asset layout

```text
Repository root/
├── README.md                         # This guide on this branch
├── .gitignore / .gitattributes
└── SorokaHandsMetrics/                # Open THIS folder in Unity Hub
    ├── Assets/
    │   ├── Scripts/                   # All 11 custom experiment C# scripts
    │   ├── Scenes/                    # Current experiment + earlier scenes
    │   ├── Prefabs/                   # ExperimentRoot, object sets, player, etc.
    │   ├── Downloaded Objects/        # Imported object geometry and textures
    │   ├── Sounds/                    # Object names and spoken instructions
    │   ├── Materials/                 # Shared authored materials
    │   ├── Tables and Chairs/         # Furniture models, prefabs, sample scene
    │   ├── Oculus/ / XR/ / XRI/       # XR configuration and supporting assets
    │   ├── Resources/                 # Meta/OVR runtime settings assets
    │   ├── StreamingAssets/           # Runtime bindings and mouse glTF assets
    │   ├── Samples/ / TextMesh Pro/   # Imported sample/UI support
    │   └── Plugins/                   # Platform/native support
    ├── Packages/                      # Dependency manifest and lockfile
    └── ProjectSettings/               # Editor version, build scenes, player/XR settings
```

`Library`, `Temp`, `Logs`, IDE projects, and local user settings are generated. The `.gitignore` excludes common Unity caches and APK/AAB builds. Some older `*_BurstDebugInformation_DoNotShip` directories are already tracked in this branch; they are generated build diagnostics, not application source. The APK filename or an existing local build is not the authoritative description of this branch's current code.

Keep Unity `.meta` files with assets: scenes and prefabs refer to their GUIDs. Moving or replacing assets outside Unity without preserving those files can break references.

## Scenes and build configuration

All application scenes are under [`Assets/Scenes/`](SorokaHandsMetrics/Assets/Scenes/).

| Scene | Role and current state |
|---|---|
| `SetupSceneTest.unity` | **Current enabled entry point.** Combines main menu, table/object placement, two object-set selection controls, and the current experiment controller in one scene. |
| `MainSceneTest.unity` | Earlier separate experiment scene; contains `LoadPlacementFromMemoryOnStart` and an older serialized experiment component configuration. Disabled in the current build list. |
| `SetupScene.unity` | Earlier setup/real-proxy visibility scene using `SetupSceneController`. Disabled. |
| `SetupScene2.unity` | Another earlier setup variation using the same controller. Disabled. |
| `MainScene.unity` | Earlier experiment scene, retained with older serialized fields. Disabled. |
| `MainScene2.unity` | Earlier experiment variation. Disabled. |
| `MainMenuScene.unity` | Earlier scene-switching menu driven by `MenuController`. Disabled. |

There is also an imported furniture demo at `Assets/Tables and Chairs/Sample Sccene/Sample.unity`; note the actual folder spelling `Sample Sccene`. It is not the experiment entry point.

Older scenes serialize fields such as `objectsParent` that the current controller has replaced with `objects1Parent` and `objects2Parent`. Their presence on disk does not mean they are wired to the current workflow. Use `SetupSceneTest` as the reference when developing the active experiment.

## Active experiment scene and Inspector wiring

The useful high-level arrangement in `SetupSceneTest` is:

```text
SetupSceneTest
├── MainMenu
├── MenuModeController
├── PlacementMenuRoot
├── ObjectsSelectorMenuRoot
├── ExperimentRoot                    # Instance of Assets/Prefabs/ExperimentRoot.prefab
│   └── Table
│       ├── Objects                   # Set 1; instance of Objects.prefab, with scene overrides
│       ├── Objects2                  # Set 2; instance of Objects2.prefab, with scene overrides
│       ├── Dialog                    # Prompt text; Meta sample UI instance
│       ├── ContinueNextCycleButton
│       └── RestartCycleButton
├── OVRCameraRigInteraction           # Meta XR package prefab instance
│   └── ... hand skeletons / interactors / OVRHandPrefab ...
├── PointableCanvasModule / EventSystem / Gaze Pointer
├── HeightManager
└── Directional Light
```

This is a navigation map of the important objects, not a replacement for Unity's expanded prefab hierarchy. Some hand/UI children are inherited from Meta package prefabs. `OVRHandCountdownCycle` is attached to an `OVRHandPrefab` object; find the component by its type if the SDK hierarchy is collapsed.

### `MenuModeController` references

Select the scene object named `MenuModeController`. Its script connects:

| Inspector field | Scene assignment / purpose |
|---|---|
| `mainMenuRoot` | `MainMenu` |
| `placementMenuRoot` | `PlacementMenuRoot` |
| `placementSelectorMenuRoot` | `ObjectsSelectorMenuRoot` |
| `tableRoot`, `tableTransform` | `ExperimentRoot/Table` |
| `objects1Root` | `ExperimentRoot/Table/Objects` |
| `objects2Root` | `ExperimentRoot/Table/Objects2` |
| `experiment` | The scene's `OVRHandCountdownCycle` component |
| `storeLocalPose` | `true` in the scene; reset cached rigidbodies relative to their set root |
| `stepMeters` | `0.02` — each placement nudge is 2 cm |
| `verticalIsWorldUp` | `true` |
| `moveRelativeToCameraYaw` | **`false` in the scene**, although the script initializer is `true` |

The horizontal nudge axes therefore use world directions in the committed active scene. If you enable camera-relative movement, assign `cameraTransform`; only camera yaw is used, not pitch.

### `OVRHandCountdownCycle` references

The required wiring is the two object roots, the right-hand `TouchHandGrabInteractor`, the dialog root/TMP text, and the hand skeleton. The active scene also assigns a `MenuModeController`, an audio source, the table, object-name clips, and the two spoken instruction clips. The optional `restartButtonWrapper` is **unassigned** in this scene; a full scene restart is not automatically wired merely because `RestartScene()` exists in the code.

Defaults/current values include `closedThreshold = 0.02 m`, `openThreshold = 0.15 m`, a **3-second** return-to-start prompt, a **2.5-second** pickup prompt coded in the coroutine, and a **1-second** delay after detecting a grab. Scene fields omitted from the YAML, such as the trajectory settings in this revision's active scene, fall back to the script initializers: `hand_trajectory.csv`, 30 Hz, and subject 1.

## Object sets, prefabs, models, and audio

### Two sets, each containing real and virtual conditions

**Trial 1 and Trial 2 select object sets. They do not select the real and virtual conditions separately.** Each set contains four physical-object proxies and four virtual targets, so a normal run visits eight target children once in randomized order.

| Container | Object identities | Expected trial names in the scene |
|---|---|---|
| `ExperimentRoot/Table/Objects` | Bottle, Coke Can, Phone, Tennis Ball | `Real ...` and `Virtual ...` for each identity |
| `ExperimentRoot/Table/Objects2` | Coffee Mug, Cube, JBL, Wallet | `Real ...` and `Virtual ...` for each identity |

The prefab assets contain some older unsuffixed names (`Bottle`, `Phone`, `JBL`, etc.); the active scene supplies `Virtual ...` name overrides. Inspect the **scene instance** when checking the names used in prompts and logs. The active scene removes the inherited planes and old bottle proxy, then adds a replacement `Real Bottle` model instance under set 1. Historical `Real Bottle old` override records can therefore remain in YAML even though that inherited object is removed. `targetObjects` is built from the selected container's **direct children**, with only exact names `Plane` and `BottlePlane` excluded by code.

### Prefab responsibilities

| Prefab | Location and purpose |
|---|---|
| `ExperimentRoot.prefab` | `Assets/Prefabs/`; table hierarchy with `TablePlacementRuntime`, table level support, and inherited furniture/interaction components. The object sets/UI are connected in scenes. |
| `Objects.prefab` | `Assets/Prefabs/`; base set 1, its plane, real proxies, and virtual object geometry/interactions. |
| `Objects2.prefab` | `Assets/Prefabs/`; base set 2 and its plane/proxies/virtual objects. |
| `Player.prefab` | `Assets/Prefabs/`; reusable earlier player rig with camera, event/gaze support, and recorder-related children. The active scene uses an `OVRCameraRigInteraction` package instance instead. |
| `HeightManager.prefab` | `Assets/Prefabs/`; older height/menu UI support, including a `MenuController` child. |
| `TransparentCube.prefab` | `Assets/Prefabs/`; reusable transparent cube asset/variant. |
| `Table1`–`Table5`, `Chair1`–`Chair5` | `Assets/Tables and Chairs/Prefabs/`; imported furniture library. |

### Geometry and textures

Imported source assets live under [`Assets/Downloaded Objects/`](SorokaHandsMetrics/Assets/Downloaded%20Objects/). The principal folders are `Bottle`, `coke-can`, `pixel 7 pro`, `classic-red-coffee-mug`, `JBL`, `Wallet`, `Transparent Cube`, and `GlowCircle`. Additional retained assets include `Mouse`, `Deordorant` (the repository spelling), `source`, `textures`, and `uxrzone_circle_rotating_ring_se02.glb`.

Examples: `Bottle/source/steel bottle.fbx`, `coke-can/source/coke_can.fbx`, `pixel 7 pro/source/pixel7pro.fbx`, `classic-red-coffee-mug/source/Coffee-Mug.fbx`, and `JBL/source/jbl_full.fbx`. Scene/prefab assignments determine which imported model is actually used; an asset's existence does not put it into the experiment automatically.

`PositionGlow` is an important renderer child name: the experiment deliberately leaves that mesh visible when hiding real proxies. Physical objects must be placed/aligned with those proxies by the operator; the experiment does not automatically recognize or track the physical item itself.

### Audio matching

Object-name recordings are under `Assets/Sounds/`, with explicit virtual recordings under `Assets/Sounds/Virtual Object Sounds/`. Instruction clips are `movehandstartingpos.mp3` and `startnextcycle.mp3`.

`GetClipForObject()` searches the assigned `objectClips` list by **exact equality of `AudioClip.name` and the target GameObject name**. Renaming a target requires a matching clip name and Inspector assignment. Having an MP3 somewhere under `Sounds` is not sufficient.

## Experiment code and trial lifecycle

The main implementation is [`OVRHandCountdownCycle.cs`](SorokaHandsMetrics/Assets/Scripts/OVRHandCountdownCycle.cs). It owns the target shuffle, prompts, metric collection, resets, accepted attempts, CSV writers, and return to the menu.

```mermaid
flowchart TD
    A[Menu: Trial 1 or Trial 2] --> B[Select object set and randomize direct target children]
    B --> C[Return hand to start: 3 seconds]
    C --> D[Speak object name and show pickup prompt: 2.5 seconds]
    D --> E[Measure openness and trajectory until right-hand interactor selects]
    E --> F[Wait 1 second and prompt Start Next Cycle]
    F --> G[Accept: flush trajectory buffer and store cycle metrics]
    G --> H[Release selection and restore object placement]
    H --> I{Targets remaining?}
    I -->|Yes| C
    I -->|No| J[Append results CSV and return to main menu]
    E -->|Reset Cycle| R[Discard this attempt's trajectory and restore objects]
    F -->|Reset Cycle| R
    R --> C
```

1. `MenuModeController.StartExperiment(1 or 2)` resets/enables the selected set, hides menus, shows the table, and calls the experiment controller.
2. The experiment chooses its container, hides the other set, caches original world poses for that container, hides real-proxy mesh renderers, and randomizes the direct children.
3. Each attempt starts with the return-to-start and pickup prompts. The movement measurement window begins **after** the 2.5-second pickup prompt, not at the beginning of the spoken instruction.
4. During the approach, the coroutine samples thumb/index opening and buffers hand trajectories until `rightHandInteractor.State == InteractorState.Select`.
5. After the post-grab delay, the participant/operator must request `RequestStartNextCycle()` to accept the attempt. Requests made before that waiting phase are cleared.
6. Acceptance writes the buffered trajectory rows, optionally forces release by disabling/re-enabling the right-hand interactor, restores object placement, stores the cycle metrics, and advances.
7. `RequestResetCycle()` restarts the same target without advancing. Its pending trajectory rows are discarded. Already accepted cycles remain accepted.
8. After all targets, `ShowResultsPopup()` writes the results, the object/table roots are hidden, the trajectory writer closes, and the main menu returns.

The implementation currently hides the dialog again immediately after creating the final popup; do not rely on that popup remaining visible. The CSV is the persistent result.

## Placement and menu systems

### Active single-scene menu

[`MenuModeController.cs`](SorokaHandsMetrics/Assets/Scripts/MenuModeController.cs) has public callbacks for settings, start Trial 1/2, placement back, show set 1/2, and six directional nudges. It caches rigidbody poses for each root in `Awake()`.

In placement mode it shows the table, exposes all `Real` proxy meshes, shows one set at a time, resets its objects, disables gravity, and makes its rigidbodies kinematic. Starting a trial restores the chosen set and enables gravity/non-kinematic physics. The default set shown on entering placement is set 1.

There are **two pose caches** to understand: the menu caches rigidbody transforms at startup (local poses when configured), while the experiment caches direct target world poses the first time that set is started. Repositioning the workspace after a first run can therefore interact with already-cached experiment positions; test placement and repeat-run behavior when changing this workflow.

### Retained cross-scene placement implementations

| Script | Actual behavior |
|---|---|
| `TablePlacementRuntime` | Finds a child named `Table` if unassigned; saves world pose to `PlacementMemory`, then loads `nextSceneName` (code default `MainSceneTest`). Can reapply an in-memory pose. |
| `PlacementMemory` | Static `HasPose`, `TablePos`, and `TableRot`; survives scene changes within the process, not application restarts. |
| `LoadPlacementFromMemoryOnStart` | Early `Awake()` (`DefaultExecutionOrder(-100)`) calls the colocated runtime loader. |
| `TablePlacementLock` | Levels/locks the table and saves JSON in PlayerPrefs key `PLACEMENT_TABLE_POSE`; has load, unlock, and clear methods. This is a separate persistent mechanism. |
| `LoadPlacementOnStart` | Loads the colocated `TablePlacementLock` pose and disables assigned table grab components. |
| `KeepTableLevel` | Removes pitch and roll in `LateUpdate()` while preserving yaw. |
| `SetupSceneController` | Older scene navigation plus showing real-proxy meshes. |
| `MenuController` | Older scene-name navigation and application exit. |

`TablePlacementRuntime.LoadPlacementIfAvailable(bool lockAfterLoad)` currently reapplies the transform but does **not** use its `lockAfterLoad` argument to disable grabbing. `TablePlacementLock.Unlock()` re-enables the assigned behaviours; it does not fully restore the rigidbody state that `LockAndSave()` changed. These helpers should not be treated as interchangeable APIs.

## Measurements and output files

All runtime paths are based on `Application.persistentDataPath`; they are not written into `Assets`. The experiment's default outputs are:

| File | Contents / write timing |
|---|---|
| `results.csv` | Appended cycle summaries after a complete run, or the full-restart path. |
| `hand_trajectory.csv` | Appended approach samples, buffered per attempt and flushed only after acceptance. |
| `placement_log.txt` | Timestamped diagnostic messages from `FileLogger`. Logging failures are caught there. |

On the Android build, the app data files normally sit under `/sdcard/Android/data/com.MaidenbaumLab.HandReachingExperiment_beta_v1/files/`. Confirm the actual `persistentDataPath` on the device if the package identifier is changed. Example retrieval with ADB available:

```sh
adb pull /sdcard/Android/data/com.MaidenbaumLab.HandReachingExperiment_beta_v1/files/results.csv ./results.csv
adb pull /sdcard/Android/data/com.MaidenbaumLab.HandReachingExperiment_beta_v1/files/hand_trajectory.csv ./hand_trajectory.csv
```

### Summary CSV schema

```text
ExperimentID,ObjectName,TotalTime_s,MaxOpenness_pct,MaxOpennessDist_m,InitialDistance_m,DistancePalmOpened_m
```

| Field | Meaning in the implementation |
|---|---|
| `ExperimentID` | Local timestamp string `yyyy-MM-dd_HH-mm-ss`, generated once per run and shared with trajectories. |
| `ObjectName` | Scene target name, including the `Real`/`Virtual` condition prefix. |
| `TotalTime_s` | Time from the end of the pickup prompt until the right-hand interactor selects. Excludes the preceding prompts and the acceptance wait. |
| `MaxOpenness_pct` | Maximum normalized thumb–index separation during the measured approach. |
| `MaxOpennessDist_m` | Maximum raw thumb–index separation in meters. |
| `InitialDistance_m` | Wrist-to-target-transform distance at the start of the measurement window. |
| `DistancePalmOpened_m` | Wrist-to-target-transform distance at the first sampled openness of at least 30%; remains zero if never recorded. |

`initialOpenness` is retained in the in-memory `CycleData`, but is not a column in the summary CSV. `subjectId` is written to the trajectory file, **not** the experiment results header.

### Trajectory CSV schema

```text
Subject,ExperimentID,UnixTime_s,CycleIndex,ObjectName,tSinceCycleStart_s,Openness_pct,
Wrist_x,Wrist_y,Wrist_z,ThumbTip_x,ThumbTip_y,ThumbTip_z,
IndexTip_x,IndexTip_y,IndexTip_z,MiddleTip_x,MiddleTip_y,MiddleTip_z,
RingTip_x,RingTip_y,RingTip_z,PinkyTip_x,PinkyTip_y,PinkyTip_z
```

The header is one physical line in the CSV; it is wrapped here for readability. Cycle indexes are zero-based. Positions use Unity world coordinates; distances are measured in Unity meters and time values are seconds. `UnixTime_s` is UTC epoch time; the ID string uses local time. The default limit is at most 30 samples per second, subject to frame rate; it is not an exact fixed-rate acquisition clock.

The hand cache requires wrist, thumb tip, and index tip; thumb/index can fall back to `Hand_Thumb3` / `Hand_Index3`. Optional missing fingertip positions are logged as zero vectors.

### Openness definition and acceptance semantics

```text
d = distance(thumb tip, index tip)
openness percent = 100 × clamp01((d - closedThreshold) / (openThreshold - closedThreshold))
```

With default thresholds, 2 cm maps to 0% and 15 cm maps to 100%. Despite the method's name `ComputePalmOpenness`, this is **thumb–index aperture**, not an average of all fingers or a measured anatomical palm angle. Keep `openThreshold` greater than `closedThreshold`.

Both CSVs append across sessions; headers are created only when the file does not exist. Join files by `ExperimentID` and `ObjectName` (and subject where present). A reset attempt has no accepted trajectory rows. A normal app interruption can leave accepted trajectory rows without the end-of-run summary, because summary output occurs later. The full-restart code writes zero-valued summary rows for remaining targets, which must not be interpreted as successful zero-time trials.

## Changing or extending the experiment

### Add or replace an object

1. Import its geometry/textures under `Assets/Downloaded Objects/` or another deliberate project asset folder, preserving `.meta` files.
2. Add the trial root as a **direct child** of the intended `Objects` or `Objects2` container in `SetupSceneTest`.
3. Preserve/configure the collider, rigidbody, and Meta hand-grab interaction components by following an existing target.
4. For a physical condition, use a name containing `Real`, align the proxy to the physical object, and preserve a `PositionGlow` child if a location cue is required. Hiding uses `MeshRenderer`, not every possible renderer type.
5. For the virtual condition, use the corresponding `Virtual ...` scene name and leave the visual geometry enabled.
6. Supply a clip whose name exactly matches each target and assign it to `objectClips`.
7. Check the randomized list, physical alignment, detection, reset, and both output files. Any helper that becomes a direct child will also become a trial unless it has an excluded name.

### Common edits

| Desired change | Edit here |
|---|---|
| Participant number / output names / sample rate | `OVRHandCountdownCycle` Inspector (`subjectId`, filenames, `trajectoryLogHz`) |
| Openness calibration | Same component's `closedThreshold` / `openThreshold` |
| Prompt text/timing | `returnToStartMessage`, `returnToStartDuration`, `showNextCyclePromptDelay`; pickup prompt duration is coded in `CycleCoroutine()` |
| Trial contents and start positions | Active scene's direct children under `ExperimentRoot/Table/Objects*` |
| Nudge step/coordinate basis | `MenuModeController` Inspector |
| Target shuffle / acceptance / reset logic | `OVRHandCountdownCycle.cs` |
| CSV fields or measurement equations | `CycleData`, `ComputePalmOpenness`, `WriteCsvAll`, `LogTrajectorySampleIfDue` |
| Which scene ships | `ProjectSettings/EditorBuildSettings.asset` through Unity Build Settings |

## Troubleshooting and current implementation limits

| Symptom / question | What to inspect |
|---|---|
| Start does nothing | Required object roots, right-hand interactor, dialog root/TMP text; controller errors in Console. |
| No trajectory rows | Skeleton bones/cache, writer path, and whether **Start Next Cycle** accepted the attempt. Reset discards it. |
| No result rows yet | Normal summary output happens only at the end of the complete run. |
| Missing object audio | Exact target/clip name equality and assignment in `objectClips`. |
| Real meshes remain visible | Name must contain `Real`; the hide path only disables `MeshRenderer` and deliberately skips `PositionGlow`. |
| A wrong object can end the approach | Current experiment success checks right-hand interactor `Select` state; it does **not** verify that its selected interactable is the prompted target. |
| Unexpected target count | Direct children of the selected set, scene-added/removed children, and exact `Plane` / `BottlePlane` exclusions. |
| Scene button cannot load a scene | Only `SetupSceneTest` is enabled; older navigation scene names/build entries may not match the active workflow. `MenuController` even defaults `setupSceneTestName` to lowercase `setupSceneTest`. |
| Placement fails to persist | Distinguish live menu pose caches, process-only `PlacementMemory`, and PlayerPrefs-based `TablePlacementLock`. |
| Zero or inconsistent metrics | Missing bones are not encoded as a dedicated validity column; zero can be a fallback/unrecorded value. The optional `hand` reference is not used as a tracking-validity gate in the measurement loop. |
| A full restart before a trial errors | `RestartScene()` assumes `targetObjects` is initialized; its optional wrapper is unassigned in the active scene. |
| CSV parsing differs by locale | Numeric interpolation uses the process culture; the experiment writer does not explicitly force invariant formatting or quote object names. Preserve known names and validate exported CSV before analysis. |

The full restart helper and Reset Cycle are different operations: resetting repeats one target; full restart reloads the scene and has separate partial-result handling. The current source exposes no participant-ID entry UI or automatic physical-object detection.

## Complete custom script index

The following index covers every C# file tracked under `Assets/Scripts` on this branch. Vendor SDK code is restored through Package Manager; the package prefab paths referenced above are under `Packages/`, not copies in `Assets/Prefabs`.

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
| [TablePlacementLock.cs](SorokaHandsMetrics/Assets/Scripts/TablePlacementLock.cs) | Table leveling/grab locking and PlayerPrefs JSON persistence using PLACEMENT_TABLE_POSE. | `LockAndSave()`, `Unlock()`, `LoadSavedPoseIfExists()`, `ClearSavedPose()` |
| [TablePlacementRuntime.cs](SorokaHandsMetrics/Assets/Scripts/TablePlacementRuntime.cs) | Table auto-wiring, process-memory pose save/load, and optional next-scene transition. | `SavePlacementAndGoToNextScene()`, `LoadPlacementIfAvailable()` |

## Serialized scene reference

The tables below record the active scene's custom component assignments and scalar settings. They are useful for locating components after expanding prefab instances and for distinguishing saved values from source defaults. Unity file IDs identify references within the scene YAML; they are not stable names to use as application APIs.

<details>
<summary>MenuModeController.cs — MenuModeController (component 1792901577)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `mainMenuRoot` | `MainMenu {fileID: 488080662}` |
| `placementMenuRoot` | `PlacementMenuRoot {fileID: 1866662255}` |
| `placementSelectorMenuRoot` | `ObjectsSelectorMenuRoot {fileID: 291091343}` |
| `tableRoot` | `ExperimentRoot/Table {fileID: 944728955}` |
| `tableTransform` | `ExperimentRoot/Table {fileID: 944728956}` |
| `objects1Root` | `ExperimentRoot/Table/Objects {fileID: 2143757475}` |
| `objects2Root` | `ExperimentRoot/Table/Objects2 {fileID: 981761555}` |
| `storeLocalPose` | `1` |
| `stepMeters` | `0.02` |
| `verticalIsWorldUp` | `1` |
| `moveRelativeToCameraYaw` | `0` |
| `cameraTransform` | `OVRCameraRigInteraction {fileID: 1109855488}` |
| `experiment` | `OVRHandPrefab {fileID: 1128144239}` |

</details>

<details>
<summary>OVRHandCountdownCycle.cs — OVRHandPrefab (component 1128144239)</summary>

Component enabled flag: `1`.

| Serialized field | Saved value / reference |
|---|---|
| `objects1Parent` | `ExperimentRoot/Table/Objects {fileID: 2143757475}` |
| `objects2Parent` | `ExperimentRoot/Table/Objects2 {fileID: 981761555}` |
| `table` | `ExperimentRoot/Table {fileID: 944728955}` |
| `handSkeleton` | `RightOVRHand {fileID: 1039521970}` |
| `hand` | `RightOVRHand {fileID: 1039521971}` |
| `closedThreshold` | `0.02` |
| `openThreshold` | `0.15` |
| `rightHandInteractor` | `RightControllerAnchor_old {fileID: 1039521968}` |
| `dialogRoot` | `Dialog {fileID: 331802037}` |
| `dialogText` | `Dialog {fileID: 331802035}` |
| `menuController` | `MenuModeController {fileID: 1792901577}` |
| `restartButtonWrapper` | `{fileID: 0}` |
| `returnToStartMessage` | `Move your hand to the starting position` |
| `returnToStartDuration` | `3` |
| `showNextCyclePromptDelay` | `1` |
| `forceUnselectIfStillGrabbedOnNext` | `1` |
| `forceUnselectToggleFrames` | `1` |
| `restoreAllObjectsOnNextCyclePress` | `1` |
| `audioPlayer` | `RightControllerAnchor_old {fileID: 1039521973}` |
| `moveHandToStartClip` | [SorokaHandsMetrics/Assets/Sounds/movehandstartingpos.mp3](SorokaHandsMetrics/Assets/Sounds/movehandstartingpos.mp3) — `{fileID: 8300000, guid: b62b7b22cbbbad94e9e6a7129e5ebf78, type: 3}` |
| `pressStartNextCycleClip` | [SorokaHandsMetrics/Assets/Sounds/startnextcycle.mp3](SorokaHandsMetrics/Assets/Sounds/startnextcycle.mp3) — `{fileID: 8300000, guid: 2c3811fb049b8a945809976d4fc0c99c, type: 3}` |
| `outputFileName` | `results.csv` |
| `objectClips` (ordered array) | `SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Bottle.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Coffee Mug.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Coke Can.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Cube.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual JBL.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Phone.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Bottle.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Coffee Mug.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Coke Can.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Cube.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real JBL.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Phone.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Tennis Ball.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Real Wallet.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Tennis Ball.mp3`<br>`SorokaHandsMetrics/Assets/Sounds/Virtual Object Sounds/Virtual Wallet.mp3` |

</details>


## Complete prefab asset index

- [Assets/Prefabs/ExperimentRoot.prefab](SorokaHandsMetrics/Assets/Prefabs/ExperimentRoot.prefab)
- [Assets/Prefabs/HeightManager.prefab](SorokaHandsMetrics/Assets/Prefabs/HeightManager.prefab)
- [Assets/Prefabs/Objects.prefab](SorokaHandsMetrics/Assets/Prefabs/Objects.prefab)
- [Assets/Prefabs/Objects2.prefab](SorokaHandsMetrics/Assets/Prefabs/Objects2.prefab)
- [Assets/Prefabs/Player.prefab](SorokaHandsMetrics/Assets/Prefabs/Player.prefab)
- [Assets/Prefabs/TransparentCube.prefab](SorokaHandsMetrics/Assets/Prefabs/TransparentCube.prefab)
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

This guide was checked against the branch's tracked C# files, `.meta` GUIDs, scene/prefab YAML, build settings, package files, and player settings. Referenced repository links were checked locally. No application code, scene, prefab, package, or runtime behavior was changed while writing it, and no Unity/headset execution was performed for this documentation update.
