# Bleeding City — Unity Project Handoff for Codex

> **Purpose:** This document captures the project's creative direction, the work done collaboratively so far, the current 3D detective-hub implementation, known technical details, and the next tasks. It is intended as the **starting context for Codex working inside the actual Unity project**.
>
> **Source of truth:** The Unity files in the repository are authoritative for exact script code, scene layout, serialized Inspector values, and Unity/URP versions. The information below comes from our discussions and screenshots; settings listed as “recommended” may not match the project's currently saved values. **Inspect before editing.**

---

## 1. Immediate instructions for Codex

We are developing **Bleeding City** in Unity. The immediate focus is the **3D first-person playable detective/main-menu hub** set in a destroyed underground laboratory, while preserving the project's existing **2D main game**.

**Please start by:**

1. Open/inspect `Assets/Scenes/3DHub/DetectiveHub.unity` (if present) and identify the actual hierarchy, active camera, moon, windows, lighting, and the current Game View rendering path.
2. Inspect `Assets/Scripts/3DHub/` and find `DetectiveFirstPersonController.cs`, `MoonSystem3D.cs`, `MoonlightWindow3D.cs`, and `MoonlightBeamSystem3D.cs` (names may vary if later changed).
3. Find and inspect the `MoonSystem` prefab, `MoonVisual` material, `M_MoonlightBeam`, `DetectiveHub_3DRenderer`, URP asset(s), relevant Volume profiles, and the low-resolution Render Texture/RawImage setup.
4. **Report what actually exists and what is currently functioning before modifying anything.** In particular, check whether moon Emission and Bloom are implemented and working. That is the next visual task.
5. Keep changes incremental and reversible. Do **not** overwrite the functioning first-person movement, moon orbit, or aligned window beam unless necessary.
6. **Do not break the existing 2D scenes or replace their default 2D Renderer with the 3D Renderer globally.**
7. When changing C# scripts, prefer targeted changes with clear explanations, compile validation, and inspector wiring instructions. Verify all references and serialized data rather than assuming them.

The user wants Codex to **inspect and edit the real project**, not just propose generic scripts. Work collaboratively, step by step, with the user's approval for larger architectural changes.

---

## 2. Vision and narrative context

### Bleeding City — core world

- Bleeding City is the capital of a fictional country. A devastating nuclear blast after approximately **50 years of world war** tears open a **space-time rupture** or wound in reality. Red mist and demonic entities emerge from the underworld through the rupture; this is the origin of the city's name.
- A secret government program creates genetically altered/mutated humans. Humans call them **Cleaners**; demons call them **Executioners**. These are central playable characters in the **2D-era game**.
- Bleeding City is the focal point of a larger, flower-like map with several surrounding regions: **Dead Shores**, **Jungle of Souls**, **Frozen Castle**, **Unending Night**, and the **Dunes of Gods** (planned DLC). Uncannily punctual automated subways connect parts of this world.

### Two connected eras — extremely important

1. **2D game era:** The underground laboratory is **still operational**. It connects to tunnels, surviving settlements, and the world explored by the Executioners.
2. **3D detective era:** A **second, much worse catastrophe takes place AFTER the original 2D events**. Generations later, a detective explores the now-destroyed, abandoned laboratory. The playable 3D hub/main menu reveals clues about the past and can lead into the original 2D gameplay.

**Do not rewrite the timeline:** The laboratory was **not** already destroyed during the original game's first nuclear-war catastrophe. Its destruction belongs to a later event.

### Mood and art direction

- Haunted, ruined, subterranean research facility; oppressive darkness, architectural damage, abandoned equipment, mystery, evidence, and environmental storytelling.
- The 3D environment should retain a **PS1/PSX-style low-poly, visibly pixelated presentation**, compatible with assets modeled using an **Aseprite 3D modeling addon**. Avoid inadvertently turning it into clean modern HD realism.
- Desired lighting: **realistic near-black rooms**, blue-white moonlight entering through a real window opening, a **visible volumetric moonbeam** matching the illuminated patch on surfaces, suspended dust, subtle local bounce lighting, and a handheld detective flashlight.
- The moon should glow as an object, ideally with **emissive material and subtle Bloom**, but without flooding the laboratory with unwanted ambient illumination.

### Other established lore (background; not current implementation scope)

- **The Teacher**: mysterious, extremely powerful, faceless gentleman in formal attire carrying a watch and book; appears across both the 2D and detective eras. He judges whether humanity merits another chance, and may comment on evidence the detective discovers. His origin predates Bleeding City in an **older, separate gothic game**; do not conflate the projects.
- **Angels** are fantastically powerful beings, vastly beyond Executioners/demons, largely indifferent to humans rather than allies; primarily narrative/NPC entities.
- Current/future 2D-era characters include **Pyro**, **Owl**, **Dezzo**, and proposed **Lynx** (Soul Huntress). Lynx and the detailed elemental systems are broader game design, not requirements for the current 3D lighting work.
- The user also discussed an **older, separate top-down gothic roguelite**. Do not mix its elemental system or story mechanics with Bleeding City.

---

## 3. Unity project architecture and pipeline

### Existing mixed 2D + 3D URP arrangement

The project originally uses **URP with a 2D Renderer**. From earlier inspection/screenshots:

- Active URP pipeline asset: reported as `UniversalRP` (verify the exact current asset).
- Renderer List entry **0**: `Renderer2D` (Renderer 2D Data), the established **default renderer** needed by the existing 2D game.
- Renderer List entry **1**: `DetectiveHub_3DRenderer` (Universal Renderer), created for the new 3D detective hub.
- The **detective camera's Renderer** is specifically set to the **3D Universal Renderer**. Keep the 2D default intact unless the user specifically agrees to a broader migration.
- Note: the Graphics settings' “Default Render Pipeline Asset” appeared to be `None` in an earlier screenshot, but **Quality settings override** selected a URP asset. Inspect actual Quality/Graphics settings rather than inferring the app is built-in pipeline.

### Main 3D scene and scripts (reported paths)

- Scene: `Assets/Scenes/3DHub/DetectiveHub.unity`
- Scripts: `Assets/Scripts/3DHub/`
- First-person controller: `DetectiveFirstPersonController.cs`
- Moon orbit: `MoonSystem3D.cs`
- Window marker: `MoonlightWindow3D.cs`
- Beam generation: `MoonlightBeamSystem3D.cs`
- Moon prefab: `MoonSystem.prefab` (exact path to be located)

### Input system

- Project uses **Unity's New Input System ONLY**. Earlier calls to `UnityEngine.Input` failed with `InvalidOperationException`.
- Existing working controller reads `Keyboard.current` and `Mouse.current` from `UnityEngine.InputSystem`.
- Do not use legacy `Input.GetAxis`, `Input.GetKeyDown`, etc., unless project input handling is deliberately changed.

### Pixelated rendering path

The 3D hub renders at deliberately low resolution:

- Render Texture named `RT_DetectiveHub_Pixel`, originally tried at **480×270**, then **320×180** recommended for more obvious pixelation.
- Point filtering; no antialiasing/mipmaps; example depth format `D24_UNORM_S8_UINT`.
- DetectiveCamera outputs to the Render Texture.
- A fullscreen `PixelDisplayCanvas` (Screen Space – Overlay) with UI `RawImage` (`PixelDisplay`) displays the Render Texture.
- An additional `DisplayCamera` with **Culling Mask = Nothing**, output to Display 1, was added to avoid Unity Game View saying **“Display 1 — No cameras rendering”** because the detective camera renders only into a texture.
- Be careful with camera clear flags / UI / renderer order when altering this setup. Verify which camera actually renders what.
- Bloom/post-processing may be applied **before the low-resolution upscale**, resulting in intentionally chunky/pixelated halos. Verify HDR and post-processing on the **actual rendering camera** (DetectiveCamera), not the placeholder DisplayCamera.

### Existing 3D materials (earlier recommendations, verify)

- `M_LabFloor`: URP/Lit, approximately `#353B40`, Metallic ~0.2, Smoothness ~0.35.
- `M_LabWall`: URP/Lit, approximately `#59636B`.
- To achieve neutral darkness, set very low/black ambient lighting rather than bright or strongly tinted ambience, and verify any baked GI, emission, reflection/environment sources, and Global Volume color adjustments.

---

## 4. Completed or working systems (based on user confirmation)

### A. First-person detective controller — working

The user shared a full `DetectiveFirstPersonController.cs` with:

- `CharacterController`-based movement (WASD)
- Movement acceleration/deceleration, gravity, grounded handling
- Mouse look with sensitivity, smoothing, vertical pitch clamp
- Subtle camera head bob while moving
- Cursor lock at startup; Escape releases cursor; left click relocks it
- New Input System direct device reads

Reported starting configuration:

| Setting | Approximate recommended value |
| --- | ---: |
| Walk Speed | 3 |
| Acceleration | 10 |
| Deceleration | 14 |
| Gravity | -20 |
| Mouse Sensitivity | 0.025 |
| Mouse Smoothing | 0.025 |
| Max Look Angle | 80 |
| Head Bob Frequency | 1.7 |
| Head Bob Amplitude | 0.025 |
| Head Bob Smooth Speed | 8 |

**Latest controller update requested and supplied:** a camera-child Spot Light named `Flashlight`, toggled with **left mouse click** while the cursor is locked. The **first click to relock the cursor must not toggle the flashlight**. The script's fields include a `Light flashlight`, `bool flashlightStartsOn`, optional `AudioSource`, and `AudioClip`. Its toggle code uses `Mouse.current.leftButton.wasPressedThisFrame`.

Current hierarchy (approximate):

```text
Detective
├── CharacterController
├── DetectiveFirstPersonController
└── DetectiveCamera
    └── Flashlight (Spot Light)
```

**Important:** If the standalone older `DetectiveFlashlight.cs` component is present and enabled, remove/disable it so two components do not control the same light.

Flashlight initial suggestions: spot light, local position `(0.15, -0.18, 0.3)`, local rotation `(0,0,0)`, white `#FFFFFF` for natural colors (earlier warm `#FFF0D6` caused unwanted color cast), range ~12–16, inner angle ~25–28°, outer angle ~45–48°, shadows soft. Actual intensity depends on URP light units; inspect before tuning.

### B. Moon orbit and light synchronization — **explicitly confirmed working perfectly**

Prefab architecture:

```text
MoonSystem (prefab root)
├── MoonOrbitPivot
│   └── MoonVisual (visible moon model/mesh)
└── Moonlight (Directional Light)
```

`MoonSystem3D.cs` on root:

- Serialized references to `moonOrbitPivot`, `moonVisual`, `moonlight`.
- Can orbit around a local axis (`Vector3.right` proposed) at adjustable degrees-per-second (`orbitSpeed`, suggested ~0.5; 5 for testing).
- Synchronizes the Directional Light's rotation from moon position toward a `lightTarget`, or toward the MoonSystem root if no target specified.
- Light color/intensity configurable from the script; script overwrites values set directly on Light component during play.
- Optionally disables Moonlight below a chosen horizon threshold.
- The user explicitly said, **“its working perfectly”** about Stage 2. Protect this behavior.

**Prefab preference:** The user wants **one reusable MoonSystem prefab** containing/controlling the moon visual, Directional Light, orbital movement, and generated volumetric beams. The window markers reside in each scene, but the code that finds them and generates beams belongs to the MoonSystem prefab.

### C. Moonbeam through the laboratory window — user reports eventually **aligned and fixed**

The user built a real window opening and wanted both the projected patch on the ground and the light shaft visibly traveling through the room.

Design:

- Directional Light casts physically consistent shadows through window geometry.
- A translucent mesh represents the volume of illuminated dusty air (fake volumetric effect; URP alone does not automatically provide true volumetric shafts).
- `MoonlightWindow3D` on scene object `Window_MoonlightMarker` defines a rectangle centered in the opening, with `width`, `height`, `edgeInset`, `allowMoonlight`, and **independently adjustable `openingRotation`** (Euler angles relative to marker Transform). `OpeningWorldRotation = transform.rotation * Quaternion.Euler(openingRotation)`; `OpeningForward = OpeningWorldRotation * Vector3.forward`; `GetCorner(int)` returns four world-space corners. Selected Gizmos draw cyan rectangle and yellow inward arrow.
- `MoonlightBeamSystem3D` on `MoonSystem` root discovers windows at runtime (`FindObjectsByType<MoonlightWindow3D>`), creates a `MoonBeam_<marker name>` child containing `MeshFilter`, `MeshRenderer`, and dynamic Mesh; updates beam vertices to match incoming light angle.
- Visibility uses moonlight enabled state and facing test `Vector3.Dot(lightDirection, window.OpeningForward)`; temporary debug `Force Beam Visible` was introduced when MeshRenderer stayed disabled.
- Initially beam was fixed-length and did not match the light patch. It was changed to **raycast each of four opening corners in the Directional Light's forward direction to the floor** (on a dedicated `MoonlightFloor` layer) to match the cast light area.
- The floor was flickering because an end cap overlapped the actual floor (Z-fighting). Proposed fix was to **remove the floor-facing end-cap triangles** from mesh and optionally offset endpoints slightly before floor.
- User subsequently reported **“I fixed it”** after several alignment iterations; therefore **inspect the actual currently saved source rather than reinstating any earlier draft that may break their fix**.

Expected beam behavior:

- Starts at actual window aperture.
- Matches (as closely as possible) the true projected patch on the floor, extending/shrinking as the moon orbits.
- Follows Directional Light angle (not an unrelated arbitrary transform).
- Disappears when the moon is behind the window or below the horizon.
- Has no flickering/Z-fighting at floor intersection.
- Does not accidentally illuminate the room: transparent, usually unlit geometry is **visual only**.

**Known geometric limitation:** Four corner raycasts against a floor assume a simple rectangular unoccluded projection. Wall thickness, window reveals, mullions, real occluders, stairs, and complex surfaces can make the real shadow footprint differ. Do not promise exact matching in arbitrary scenes without proper clipping/occlusion geometry.

### D. Dark laboratory lighting — work in progress

The user wants the **room to be genuinely black or nearly black except where moonlight enters and the flashlight points**. They reported an unnatural blue/purple/orange cast and even apparent illumination with all scene lights disabled.

Troubleshooting already discussed:

- Unity **ambient/environment lighting** can illuminate scene even when all `Light` objects are disabled.
- Environment → Ambient Source Color, set to **neutral near-black** `#080808`, or **pure black `#000000` for a diagnostic** (earlier blue `#080D16` looked overly tinted).
- Environment Reflections → Intensity Multiplier `0` during diagnosis.
- Check whether baked lighting/lightmaps remain, and if needed clear baked lighting (after backup/awareness of consequence).
- Verify lab surfaces are `Universal Render Pipeline/Lit`, not Unlit, and Emission is off on ordinary walls/floors.
- Verify the room is fully enclosed by shadow-casting walls AND a ceiling so the directional moonlight does not enter through roof gaps.
- Disable temporary beam visual for dark-room tests because its Unlit material can be visible even when there are no lights.
- Inspect any Global Volume color grading / tonemapping / White Balance / Post Exposure and any other emissive materials.
- Camera background is dark Solid Color, not a bright Skybox.
- User wants flashlight light **neutral white** `#FFFFFF` rather than red/orange.

Prior moonlight light recommendations were ~`#A8C4E8` or `#C5D5E8` at intensity ~0.6–0.7 with soft shadows and strength ~1, but the actual `MoonSystem3D` script may be controlling them. These are aesthetic starting points, not authoritative saved settings.

---

## 5. Immediate next objective: glowing moon visual, without changing room lighting

**Latest direct gameplay-art request:** “now I want the moon itself to glow.”

The prior assistant recommended **Emission + Bloom** but did **not directly edit the user's Unity files**. **Codex should inspect whether any of this is actually present** and help implement it cleanly.

Desired result:

- `MoonVisual` visibly bright in night sky even when not lit by other lights.
- A subtle pale/cool-white halo around it.
- **No unintended illumination of walls/floor** from this purely visual emission; the Directional Light remains the controlled source of actual moonlight.
- Existing moon orbit and beam alignment continue to work.
- Aesthetic remains intentionally pixelated/PSX rather than smooth HD.

Proposed starting configuration (adjust to actual URP/Unity version and camera/Volume configuration):

| Element | Suggested value |
| --- | --- |
| `MoonVisual` material shader | URP/Lit with Emission (or dedicated emissive shader if appropriate) |
| Base color | `#D5E2F2` |
| Emission color | `#B8D4FF` |
| Emission HDR exposure | about `+2` (tune in HDR picker) |
| Metallic | 0 |
| Smoothness | ~0.2 |
| `DetectiveCamera` | HDR enabled **if supported**, Post Processing enabled |
| Global Volume Bloom | Threshold ~1.1, Intensity ~0.35, Scatter ~0.65 |
| Bloom tint | White/very subtle cool tint |

**Important:** In some URP versions, low-res Render Texture output, camera HDR support, render scale, downsampling, Render Features, color formats, and post-processing timing can affect Bloom. Inspect the active `DetectiveCamera`, its URP Universal Renderer, Render Texture format, and Volume Layer Mask. Test whether a bright emissive surface can exceed Bloom threshold before deciding Bloom is broken. Avoid global color changes or extra lights solely to make the moon appear bright.

Possible follow-up goals after glow works: tune the beam's soft edges, dust motes, subtle moving local bounce light that follows moonbeam landing point, flashlight sway, tasteful detective-friendly visibility in the rest of room, and later interactable evidence/terminals that transition to the 2D timeline.

---

## 6. Suggested scene/prefab relationships

These are conceptual; inspect the actual hierarchy first:

```text
DetectiveHub (scene)
├── Laboratory
│   ├── Floor(s)                         [URP/Lit, collider, shadow receive]
│   ├── Wall(s) + actual window opening [URP/Lit, cast shadows]
│   ├── Ceiling                          [cast shadows]
│   └── Window_MoonlightMarker           [MoonlightWindow3D]
├── MoonSystem                            [reusable prefab]
│   ├── MoonSystem3D                     [orbit & direction]
│   ├── MoonlightBeamSystem3D            [dynamic beam generator]
│   ├── MoonOrbitPivot
│   │   └── MoonVisual                   [mesh + moon material]
│   ├── Moonlight                        [Directional Light]
│   └── MoonBeam_Window_MoonlightMarker  [generated AT RUNTIME, not necessarily serialized]
├── Detective                            [CharacterController + controller]
│   └── DetectiveCamera                  [3D Universal Renderer; renders to RT]
│       └── Flashlight                   [Spot Light; left click toggles]
├── PixelDisplayCanvas                   [Screen Space Overlay]
│   └── PixelDisplay                     [fullscreen RawImage showing RT]
├── DisplayCamera                        [Culling Mask Nothing; Display 1]
└── HubPostProcessing                    [Global Volume, if implemented]
```

**Asset/scene naming:** Don't assume this exact hierarchy exists verbatim; verify via Unity project search and YAML or editor API.

---

## 7. Problems encountered and lessons learned

| Problem | What happened / what to preserve |
| --- | --- |
| 2D URP Renderer made 3D lighting appear flat or wrong | Added a dedicated 3D Universal Renderer and assigned it to the detective camera. Keep the 2D renderer for old scenes. |
| `UnityEngine.Input` exception | Project uses New Input System only. Keep all input in `UnityEngine.InputSystem`. |
| Mouse movement too fast / floating feel | Controller already tuned for smoothing, acceleration/deceleration, gravity, bob. Avoid reintroducing old version. |
| Pixelated Game View showed “No cameras rendering” | Camera renders to a Render Texture, displayed through RawImage; a separate DisplayCamera outputs to Game View. Don't remove blindly. |
| Moon lit entire room instead of window patch | Correct wall shadow-casting, real aperture, light direction, ambient and enclosed ceiling. |
| Moonlight floor patch visible but not beam | Fake volumetric mesh required; Directional Light alone does not show rays in clean air. |
| Beam Mesh Renderer disabled every frame | Visibility checks (`followLightState`, window inward normal / facing) hid it. Added temporary debug `Force Beam Visible`. Debug override should be OFF in production. |
| Beam didn't match real floor projection | Replaced fixed beam length with raycast-based corner projection. User ultimately corrected alignment. |
| Beam flickered on floor | Likely overlapping floor end-cap / Z-fighting. Remove end cap and carefully avoid coplanar surfaces. |
| Scene looked purple/blue with lights off | Ambient sky/lighting, reflections, baked illumination, Unlit/emission, or post-processing may contribute. Neutralize darkness and diagnose systematically. |
| Need visible moon | Emissive `MoonVisual` and restrained Bloom, separate from physically illuminating the room. Next implementation task. |

---

## 8. Additional game design background (not an instruction to implement immediately)

The main Bleeding City gameplay is **2D action combat** with seven distinct elements:

**Rock, Fire, Water, Nature, Illusion, Dark, Light.** Each element has an innate effect, a passive, and an active effect that is visually distinct. **Light** active concept: chain lightning. **Rock** active **Seismic Eruption** was previously implemented successfully: periodic Rock hits cause stun, a crack opens, a radial shockwave damages origin and nearby enemies, and Rock stacks may propagate without creating infinite chain explosions. This was part of the 2D combat work, separate from the current 3D hub.

Character concepts include Pyro, Owl, Dezzo (Rock through sand sharks, rather than ordinary stones), and proposed Lynx: sarcastic Soul Huntress with segmented sword/whip, combo-based abilities, souls as special rewards/currency, enemies that can evolve if not captured, and a powerful temporary Executioner transformation. Some Lynx choices remain unconfirmed; treat them as brainstorming rather than locked designs.

Long-term hub functionality: the detective interacts with surviving terminals and evidence, uncovers history of the lab and 2D-era events, and may encounter The Teacher. The 3D hub should function as more than an ornamental menu but must remain playable and accessible.

---

## 9. Definition of done for the next Codex session

**Task:** Inspect and improve moon glow in the actual Unity project.

A successful pass should establish:

- The real active `DetectiveHub` scene, prefab, renderer and material asset paths were confirmed.
- The moon has a visible controlled glow/halo when looked at from the detective camera.
- The laboratory remains dark except for legitimate moonlight through openings and the player flashlight.
- The glow doesn't produce unwanted environmental tint, bloom everywhere, or break the PSX pixel scale.
- Moon orbit, window-shaped shadow patch, and existing moving moonbeam still work.
- First-person controls and left-click flashlight toggle still work.
- No unintended effects on 2D scenes / original URP 2D renderer.
- Codex summarizes exactly which files/assets/scene objects were changed and why, with any remaining Unity Inspector steps clearly identified.

### Recommended first Codex prompt

> Inspect my current Unity project before modifying anything. Read `Assets/Scenes/3DHub/DetectiveHub.unity`, the `MoonSystem` prefab, `MoonSystem3D`, `MoonlightWindow3D`, `MoonlightBeamSystem3D`, `DetectiveFirstPersonController`, the detective camera, URP renderer setup, moon material, and any Volume profiles. Summarize the real scene hierarchy, current working behavior, and whether Bloom/Emission are already configured. My next goal is to make the moon itself glow softly while the abandoned laboratory remains realistically dark, and to preserve the orbiting light, aligned volumetric beam, pixelated Render Texture output, flashlight, and original 2D scenes. Propose the smallest safe change, then implement/test it with me.

---

**End of handoff.**
