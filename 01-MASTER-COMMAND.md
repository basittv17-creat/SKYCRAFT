# 01 — SKYCRAFT Master Command
## Master Technical Direction, Android Compatibility & Adaptive Performance Charter

**Project:** SKYCRAFT — Level 01: The First Flight  
**Phase:** DESIGN & RESEARCH ONLY — GAME CODING NOT AUTHORIZED YET  
**Repository:** basittv17-creat/SKYCRAFT  
**Document version:** 1.2 · 2026-12-31 · Fully offline core, child-led narrative, and Scene 01 concept  
**Companion:** [PLAN.md](PLAN.md)

> یہ گیم کے لیے پہلا ماسٹر کمانڈ اور تکنیکی منصوبہ ہے۔ موجودہ مرحلے میں صرف تحقیق، تصویری خاکے، سین ڈیزائن اور دستاویزات کی اجازت ہے۔ Unity پروجیکٹ، گیم کوڈ، APK، AAB، سکرپٹس، خودکار builds یا deployment ابھی شروع نہیں کرنے۔ ہر نیا تکنیکی فیصلہ گیم کی اصل ضروریات، حقیقی ڈیوائس ٹیسٹ اور صارف کی منظوری کے مطابق دستاویزی شکل میں درج ہوگا۔

## 1. Mission and non-negotiable product vision

- SKYCRAFT is an original, family-friendly, educational third-person 3D open-world adventure. The player investigates clues, travels between regions, talks to mentors and suppliers, solves fair logical challenges, gathers materials, completes fictional factory missions, assembles a virtual civilian aircraft and completes the first flight.
- تمام کردار مکمل طور پر منفرد، humanized 3D کارٹون، دلکش اور اعلیٰ معیار کے ہوں گے۔ بنیادی کہانی میں زیادہ تر بچے اور ان کے دوست ہوں گے؛ بالغ استاد، انجینئر اور دیگر ذمہ دار ماہرین ان کی رہنمائی کریں گے۔ فوٹو ریئلسٹک حقیقی افراد اور پہلے سے موجود مشہور کرداروں کی نقل استعمال نہیں ہوگی۔
- Premium stylized art, natural anatomy and expressive animation, beautiful environments, readable amber/charcoal interface, strong narrative, meaningful exploration, and intelligent challenges must remain recognizable on every supported graphics tier.
- Preserve all core missions, educational explanations, inventory, interactive conversations, puzzle accessibility, save progress and flight gameplay across profiles. Only the visual detail, render workload, nonessential background activity and asset residency may scale. No player must lose mission progress because of a graphics change.
- Aircraft components are represented through simplified virtual educational models, names, purposes and fictional game assembly interactions. This is entertainment, not a certified aircraft manufacturing or flight-training guide.
- One maintainable Android-first product and one gameplay/save-data model. Avoid maintaining separate gameplay implementations or forks for low-end and high-end phones.

### 1A. Fully offline and child-led story rules (owner direction)

- **مکمل آف لائن گیم:** انٹرنیٹ صرف ابتدائی Google Play installation یا صارف کی مرضی کی مفت اپ ڈیٹس کے لیے ہوسکتا ہے۔ ایک بار مکمل گیم انسٹال ہو تو airplane mode، بغیر SIM، بغیر Wi-Fi اور بغیر اکاؤنٹ کے بھی نئی گیم شروع، تمام جاری شدہ کہانی اور مشنز مکمل، مقامی save/continue، تمام لازمی نقشے، تعلیمی کارڈ، آڈیو، مشن اشارے اور کنٹرول دستیاب رہیں۔ No first-launch download, remote configuration, online entitlement, advertisements, server claims, mandatory patch check, AI API, or network-dependent puzzles.
- Optional free online content or app updates can be opened only on user request, preferably through a parent-facing section for children. Updates are secondary to play, clearly state download size, fail gracefully offline, and do not lock existing missions, remove saves, collect unnecessary personal data, or make the story artificially depend on connectivity.
- Use child-led adventure storytelling, friendship, intelligence, humor, curiosity, mild mystery, suspense and varied atmosphere. Fictional disappearance/theft of non-dangerous clues and investigation can add gentle mystery; no glamorization or instruction in wrongdoing, realistic weapon use, graphic injury, extreme horror, threatening jump scares or cruelty. Children investigate with responsible adult guidance, safe virtual activities and appropriate help. Emotional stakes come from discovery and problem-solving.
- Every chapter teaches a general aviation or material-science concept (aircraft part identification, purpose, material properties, simplified virtual factory stages, quality reasoning, safety awareness and planning). Explain concepts in approachable language and use progressively challenging puzzles with optional hints and feedback. Fictional production simulations are educational abstractions, not actionable real-aircraft construction instructions. Do not use a real engineering blueprint or claim that an in-game build is safe or flight-certified.
- Keep scenes varied: scenic travel, discoveries, dialogue, logic, optional observation challenges, gentle suspense, workshops, animated lessons and rewarding achievements. Do not repeatedly ask the player to collect glowing objects in empty spaces. Avoid time-pressure barriers preventing children from learning; adjust hint level, optional complexity and resource-management challenge, while all difficulty modes retain the complete educational story.
- Offline acceptance: perform a complete fresh-install launch and a full released-story route in airplane mode, including save/exit/relaunch, all regions, all mandatory missions, educational text/audio and completion. Test the optional updates flow without internet; it must provide a clear dismissible message and leave main gameplay available. Do not mark this requirement complete until verified.

## 2. Android compatibility objective and actual limits

**Primary ambition:** support compatible Android devices with physical RAM starting from 1 GB; scale upward through 2, 3, 4, 6, 8, 12, 16 GB and future devices without arbitrarily excluding higher capacities.

**Important:** RAM alone does not prove compatibility. The minimum for running an engine is not a promise that a large 3D game runs smoothly. Available process memory, GPU and driver support, CPU architecture, OS version, storage throughput, thermal headroom, screen resolution and battery state all matter. Android shares physical memory between processes and GPU resources. The game must never advertise universal support or guaranteed frame rates before physical-device testing.

### Engine-version decision (before implementation)

| Candidate | Documented Android player baseline | Decision |
|---|---|---|
| Unity 6.3 LTS (6000.3) | Android 7.1/API 25+, ARMv7 NEON or ARM64, GLES 3.0+ or Vulkan, 1 GB+ RAM | Preferred compatibility candidate to benchmark if wider legacy coverage remains necessary. |
| Unity 6.7 LTS (6000.7) | Android 8/API 26+, ARMv7 NEON or ARM64, GLES 3.1+ or Vulkan, 1 GB+ RAM | Preferred newer candidate if it meets the required coverage and real-device performance. |
| Future supported Unity LTS | Re-evaluate official OS, graphics and ABI requirements | Upgrade only after comparing compatibility, tooling, regressions, release compliance, and actual player results. |

The expanded 1 GB requirement changes the earlier provisional preference for Unity 6.7. The selected Unity version must be supported and use its latest tested patch at implementation time. Unity 6.7 cannot support GLES 3.0-only devices lacking Vulkan. Do not silently drop such devices or promise to support them without evidence. Compare compatible versions using the same lightweight prototype and representative assets after design approval. Record results and lock the supported OS/API/GPU/ABI matrix before production; never ship an unsupported or insecure obsolete toolchain merely to widen device coverage.

Minimum SDK and target SDK are distinct. Current Play submission target is API 36 or newer as of 2026-12-31; re-verify at release. This requirement does not imply that the minimum supported OS is Android 16.

## 3. Languages, engines and technology stack

| Area | Planned technology | Scope |
|---|---|---|
| Core game | C# in a supported Unity 6 LTS | Gameplay, interactions, quests, inventory, world management, save system, input and quality controller. |
| Runtime rendering | Universal Render Pipeline (URP) plus ShaderLab/HLSL where necessary | One scalable mobile 3D renderer. Use simple validated shader variants; no HDRP dependency. |
| Android compatibility | ARM64 IL2CPP; ARMv7 IL2CPP where supported by selected toolchain/device coverage | 64-bit Play support is mandatory; consider 32-bit for compatible legacy devices only after testing. |
| Android native bridge | Kotlin or Java only where a required platform function is not covered by Unity | Narrow, optional and version-guarded interfaces. No second gameplay framework. |
| Native performance | C/C++ only for a verified, necessary native plugin or profiled bottleneck | Prefer Unity's managed architecture and measured optimization. IL2CPP generates native code as part of the build. |
| Art pipeline | Blender, glTF/FBX as appropriate, compressed textures and rigged models | Original stylized 3D characters, modular environments, vehicles and civilian aircraft; offline authoring only. |
| Data | ScriptableObjects and versioned JSON or other validated data formats | Data-driven content, localization, quests, inventory and save migrations. |
| Interface | Unity UI Toolkit or uGUI, chosen after touch, localization and performance tests | Landscape-first, scalable, high-contrast UI; support safe areas and readable Urdu/English text. |
| Mobile input | Unity Input System | Touch controls and optional accessible alternatives. |
| Audio | Unity Audio with streamed long clips, compressed short effects and bounded voices | Original or authorized audio; quality and voices scale without interrupting gameplay. |
| Build and release | Unity Hub Android tooling, Android SDK/NDK/JDK, Gradle, APK test builds and signed AAB | Pin compatible versions when implementation is authorized. |
| Profiling | Unity Profiler, Memory Profiler, Android Studio/Perfetto, Android Vitals | Compare release-like builds on actual devices. |

Flutter/Dart is not part of the 3D runtime. Do not introduce additional frameworks solely because they are modern. Apply Jobs/Burst, GPU instancing and other advanced packages only if supported and profiling verifies a useful performance gain; preserve fallback paths.

## 4. Automatic device capability and adaptive rendering system

Design a device capability and quality controller as a first-class system. It must not classify using only the phone brand, CPU name, core count or RAM number.

1. **First launch:** read supported graphics APIs/features, approximate total RAM and low-memory classification, ABI, Android version, display size/refresh rate, available storage and GPU capabilities. Use a conservative default; keep the initial UI/boot scene lightweight. Perform a brief benchmark only when useful and avoid intrusive delays.
2. **Choose a tier:** use the weakest critical resource and validated device behavior. A phone with 8 GB RAM but a weak GPU can select a lower tier. Use a tested Vulkan path on modern devices and GLES fallback when supported by that engine and device. Validate manifests and distribution filters; do not assume a renderer fallback can bypass an unsupported API.
3. **Runtime feedback:** monitor rolling CPU and GPU frame times, frame pacing, memory pressure, GC/allocation spikes, temperature/thermal state where supported, and asset loading. Use Unity Adaptive Performance/Android ADPF when a compatible provider/API is available; otherwise use measured frame-time and memory-based fallbacks. The deprecated Android Memory Advice beta must not be a dependency.
4. **Automatic scaling:** reduce settings in a controlled order based on whether the bottleneck is GPU, CPU or memory. Gradual adjustments, hysteresis, settling time and a cooldown prevent rapid quality oscillation and repeated asset loading.
5. **GPU-bound:** reduce internal render resolution, visual effects, shadow distance/quality, reflections, anti-aliasing and decorative mesh/vegetation density. Keep text, touch controls and puzzle elements at readable UI resolution.
6. **CPU-bound:** reduce nonessential crowd activity, distant AI/animation frequency, decorative simulation and culling overhead. Preserve input response, collision, core mission logic and flight/gameplay behavior. Do not arbitrarily change gameplay physics or puzzle difficulty with FPS.
7. **Memory-bound:** evict optional assets, LODs, textures, unused audio and caches; limit asynchronous loading concurrency. On Unity low-memory notifications, use a safe recovery path, save progress, downgrade residency and avoid reloading evicted content immediately. Never inflate heap or force resources beyond safe platform capabilities.
8. **Thermal or battery stress:** lower workload and sustainable target frame rate, honor OS power/game-mode signals where available, and provide a battery-saver option. Never overclock the device or require root access or modified operating systems.
9. **Recovery:** raise quality slowly after sustained headroom. Avoid expensive profile switches and shader compilation during critical gameplay; defer asset swaps to safe opportunities.
10. **Player control:** Auto (default), Battery Saver, Ultra Low/Lite, Low, Balanced, High and Ultra (when validated). Players can cap their preferred quality and FPS. Safety downgrades for overheating or severe memory pressure may override a manual preference, with clear nonintrusive status feedback. Remember preferences locally and allow reset/recalibration.
11. **Privacy:** classify devices locally without collecting persistent device fingerprints; no mandatory analytics, unnecessary permissions or network access for basic gameplay.

## 5. Graphics profiles and initial engineering budgets

RAM bands below are approximate eligibility hints only; measured capability selects final quality. These figures are **provisional design budgets, not benchmark results or device guarantees**. Revise after actual profiling; no release claim based solely on these numbers. Internal resolution scale is relative to the configured render surface; UI remains legible at the device's native UI scale.

| Profile | Nominal device | FPS target | Initial internal scale | Art and rendering policy |
|---|---|---|---|---|
| Ultra Low / Lite | 1 GB RAM, compatible weak CPU/GPU | 30, validate first; emergency lower cap only as a temporary recovery | 0.50–0.65 | Minimal forward URP, very small streamed sectors, baked lighting, compressed low-resolution textures, few background NPCs, no costly post-effects, simple contact/blob shadows if affordable. |
| Low | 2–3 GB | 30 | 0.65–0.75 | Lightweight textures and mesh LODs, short shadow distance or baked shadows, modest vegetation and particles. |
| Balanced | 4–5 GB | 30; 45 only on suitable tested refresh rate | 0.75–0.90 | Medium LODs, controlled real-time shadows and effects, moderate background density. |
| High | 6–8 GB | 30/60 selectable where sustained | 0.90–1.00 | Richer textures, improved lighting, detailed landscapes, more background life and shadows. |
| Ultra | 12 GB+ and proven fast GPU/CPU, or other validated high-capability hardware | 60 target; higher refresh optional only if validated | Up to 1.00 | Highest validated art assets and effects, greater view distance, quality shadows and weather; never assume RAM alone qualifies. |

Initial profiling experiment for Lite: target a small base installation and a representative active gameplay memory footprint of approximately 200–250 MiB PSS steady-state, with a provisional short peak ceiling of 300 MiB; use actual OS memory-pressure/termination observations to establish the device-safe limit. These are aggressive planning goals, not guaranteed Unity usage. Track native/GPU memory and platform metrics alongside PSS because one metric alone does not represent all memory pressure. For higher profiles, establish measured budgets for each asset category and peak using real device telemetry rather than multiplying by total RAM. If the Lite target cannot be reached, optimize content and streaming first; if it still fails, report the confirmed minimum honestly and get a decision on narrowing supported hardware versus further design simplification before shipping. A 1 GB target must never be marked complete without a physical-device pass.

For asset delivery, use small boot/base content, install-time packs for ALL required released story gameplay, and optional high-definition or future expansion packs. Revised provisional goal: target a compressed initial download near 80–120 MB, preferably 100 MB or less if feasible. Follow the explicit whole-level footprint targets and measurement rules in Section 5A. Lite users must never automatically download unused high-resolution packs.

Frame-time budgets: 30 FPS ≈ 33.3 ms; 45 FPS ≈ 22.2 ms; 60 FPS ≈ 16.7 ms. Target consistent presentation using Android optimized frame pacing and refresh-rate-compatible caps. Report measured sustained rates and slow frames instead of assuming peak FPS is representative.

## 5A. Compact game size and low-memory mandate (owner priority)

**صارف کی بنیادی ترجیح:** SKYCRAFT کو کم RAM، کم ڈاؤن لوڈ MBs اور کم اسٹوریج کے اندر ممکنہ حد تک خوب صورت، مکمل اور دلچسپ بنانا ہے۔ یہ ترجیح تمام آئندہ ڈیزائنوں، اثاثوں، سینز، فنکشنز اور ڈیولپمنٹ کے فیصلوں پر لاگو ہوگی۔ صرف پہلے ڈاؤن لوڈ کو چھوٹا دکھانا کافی نہیں؛ مکمل لازمی پہلے لیول کا ڈاؤن لوڈ اور حقیقی installed footprint بھی کم رکھنا ہوگا۔

### Proposed measurable size budgets — not tested or guaranteed

| Measurement | Provisional target / priority |
|---|---|
| Initial compressed device-specific download | 80–120 MB; stretch target 100 MB or less |
| Full mandatory Level 01 Lite content, including the initial download | At most 250 MB total compressed download if feasible |
| Full Level 01 Lite installed footprint | Aim for 500 MB or less after installation, excluding separately elected HD packs; measure actual disk space, updates and temporary space |
| 1 GB devices, active gameplay memory | Aim for 200–250 MiB PSS steady-state; initial short peak target at or below 300 MiB, subject to actual device-safe measurements and native/GPU metrics |
| Optional future expansions and HD packs | Separate, explicitly sized, downloadable only when freely elected; every region required for the currently released story is included at installation |

These are strict planning ambitions to test, optimize and revise transparently, not evidence that the complete game currently fits the budgets. Report initial store download, total required download for Level 01, installed footprint, optional packs, cache/save data and temporary install/update requirements separately. Never market a small base app as the complete game if additional mandatory downloads are required. Preserve the core Level 01 gameplay on every validated profile; no hidden mandatory high-resolution downloads.

### Footprint optimization requirements

1. Design a **Lite-first asset baseline**, then explicitly add enhanced High/Ultra assets. Reuse modular character rigs, environmental pieces, atlas textures, materials and animations. Keep the same recognizable character style, narrative and core puzzles across tiers.
2. Every asset must justify its installed size, runtime memory cost and visual benefit. Use small validated meshes and LODs, appropriate texture sizes and GPU-native compression, optimized skeletal animation data and compressed audio. Do not package large source Blender files, poster images, reference art, duplicate unused models, editor-only files or redundant textures into the game runtime.
3. Establish a size and memory budget before approving each scene and asset category. During actual development, inspect Unity build reports, device-specific AAB download estimates and real installed packages to identify oversized content and dependency bloat. Keep only required packages and supported native dependencies; strip unused code and shader variants safely. Retain 64-bit compatibility and validated low-end fallback.
4. Separate compressed downloads from in-use RAM. Loading a compact file can require considerably more memory after decompression. Use small, asynchronously loaded sectors; limit concurrent decoding/loading, release unused assets predictably and avoid simultaneous high-memory copies. Never load every region, factory, vehicle, voice clip or aircraft at boot.
5. Deliver one compact complete core game. All mandatory regions, story content, models, puzzles, audio, localized interface and lessons for the currently released game must be delivered with the app installation (install-time asset packs if needed). Base Lite art is sufficient for all mandatory gameplay. High-detail graphics, future expansions and optional voice enhancements may be offered as free, clearly sized, user-initiated downloads; offer Wi-Fi-only controls, pause/resume and storage checks. No required download, sign-in, advertising or internet check after installation to begin or finish any released core story mission.
6. Keep optional caches bounded and reclaimable, preserve saves and purchased/unlocked content metadata, provide clear safe controls to remove optional downloaded packs, and recover cleanly from storage exhaustion or interrupted downloads. Never delete user progress to reclaim space.
7. Treat app startup, world transitions, repeated travel, factory scenes, flight and returning from the background as peak-memory scenarios. Log and profile these locally on representative 1 GB and 2 GB devices, plus higher profiles. A smaller download must not introduce frequent stutter, memory pressure, crashes or unnecessarily long loads.
8. If actual complete Level 01 cannot meet the proposed budget, first optimize scene scope, duplication, asset density, compression, package dependencies and streaming. Present the real measured footprint, trade-offs and revised options to the owner before enlarging mandatory content or changing device support. Do not compromise essential puzzles, accessibility, offline functionality or save integrity merely to reach a marketing number.

**Design approval gate:** each new poster/scene specification must describe what the Lite profile retains, what decorative detail scales down or becomes optional, which assets can be reused, and any expected memory/download risk. No coding or build is authorized during the present design phase.

## 6. World streaming and asset architecture

- Partition the world into connected regions and smaller content sectors to preserve the feeling of a vast open world without loading countries, factories or terrain simultaneously. Use lightweight map representation for long-distance travel. Design streaming boundaries, safe transitions, prefetch zones and recovery if a load fails.
- Use Unity Addressables/additive asynchronous loading where appropriate; independently load/unload terrain cells, NPC groups, workshop interiors, aircraft models, localization and audio. Limit concurrent operations according to profile; avoid synchronous loading and loading spikes.
- Use model LOD groups, collision proxies, occlusion/frustum/distance culling, terrain LODs, instancing/batching, atlases and modular reuse. Profile SRP Batcher, GPU instancing and other optimizations; choose compatible strategies, don't assume every combination improves performance.
- Original art assets must be designed with mobile triangle, material, draw-call, animation, texture and memory budgets. Create explicit Lite/Low/High variants; keep recognizable silhouette and color. Use mipmaps and GPU-native compression; ETC2 fallback on compatible GLES devices and ASTC where supported, with Play texture-compression targeting as validated. Avoid runtime decompression of unsupported formats.
- Prefer baked lighting and inexpensive stylized material design as the baseline. Higher tiers may enable additional lighting/shadows/weather/particles only if supported. Avoid expensive real-time global illumination, ray tracing, excessive render passes, large HDR render targets and unnecessary depth/opaque texture copies on baseline hardware.
- Stream or prefetch longer audio where appropriate, cap nonessential simultaneous voices and recycle short sound effects. Pool recurring effects and NPC objects; avoid creating and destroying excessive objects during play.
- Keep core world state separate from rendering and persistent across unload/reload. Only nearby entities need detailed animation/AI; distant entities maintain simple simulation states. Puzzle clues and important interactables must stay readable and accessible on all profiles.

## 7. Software architecture and content rules (for future implementation)

Design modular systems with clear boundaries: game bootstrap; capability/quality controller; world streaming; character and camera/input; NPC dialogue; quest and puzzle engine; resource/inventory/economy; fictional factory challenges; virtual assembly/inspection; flight simulation; art/audio presentation; save/load; localization; and Android build integration.

- Use data-driven mission definitions with unique IDs, prerequisites, success/failure states, hints, accessible feedback, rewards and recovery. No soft locks; player can retry or use an alternate solution when the story allows.
- Do not tie simulation correctness to render frame rate. Maintain stable game time and carefully profiled fixed-step physics. Keep input responsive even while quality or assets change.
- Fully offline core play after the initial complete app installation. Make every released main-story mission, region, lesson, save and control available without a network, account, ads or server dependency. Save at meaningful events, use versioned transactional saves with safe recovery, handle app pause/resume, interruptions, rotation constraints, low storage and process restarts. Preserve progress when the OS kills a background process.
- No code unrelated to the approved milestone, no broken placeholders presented as features, no secret API keys or signing material in this public repository. Use original or appropriately licensed assets and record provenance. Pin dependencies, prefer supported packages, avoid unreviewed SDKs and collect only necessary data with consent if such features are approved later.
- Family-friendly content and accessibility: non-punitive hint system, readable contrast, comfortable touch targets, adjustable text/volume and camera sensitivity; localize Urdu/English layout and test right-to-left text. Preserve clear challenge feedback and rewarding progress.
- High quality means a coherent world, reliable gameplay, visual consistency and measured stable performance. Do not prioritize decorative graphics at the expense of usability, memory safety or core gameplay.

## 8. Mandatory real-device validation and acceptance gates

Before coding begins, agree on a device test matrix and a representative performance vertical slice. After implementation is authorized, do not claim support until tests pass.

| Required category | Representative validation |
|---|---|
| 1 GB compatible device / Android Go when available | Physical low-memory device, weak CPU/GPU, relevant OS/API and ABI; install, startup, tutorial, travel, workshop, NPC/puzzle, save/reload. |
| 2–3 GB | Old-to-mid architecture, storage and GPU; full representative gameplay cycle, memory pressure and quality fallback. |
| 4–6 GB | Mainstream phones, at least two different supported GPU families where practical; measure Balanced/High. |
| 8–12 GB+ | Modern Vulkan-capable phone, varied refresh rates and resolution; verify 60 FPS target only when sustainable. |
| Android compatibility | Oldest supported OS, current Android, both validated ABIs, supported graphics backends and 16 KB native memory page-size devices/builds. |

Measure using release-like Android builds, actual hardware and consistent test conditions; editor/emulators alone are insufficient for physical performance claims. Test cold start, warm resume, repeated region changes, crowds, factory interaction, assembly/flight, 30-minute sustained sessions, battery saver/thermal pressure, process death, low storage, memory warnings and offline mode. Record device, OS, ABI, graphics API, selected tier, scene, elapsed time, median/p95 frame time, slow frames, FPS, memory (PSS/native/GPU/platform metrics as available), maximum observed footprint, loading and errors. Report loading time separately.

Proposed target for a claimed 30 FPS profile: sustained target in representative active gameplay, with frame-time distributions near 33.3 ms and no recurring freezes; inspect and address p95/slow-frame outliers. A transient lower-FPS emergency fallback is not evidence of a passing 30 FPS profile. For High/Ultra, apply the same test at selected validated frame rate. No reproducible crash, ANR, OS low-memory termination in the agreed normal test suite, progress loss, blocked puzzle or severe quality oscillation. Profile repeatedly and fix bottlenecks at the source; do not hide failures by disabling essential game features. Document exceptions and any revised target for owner approval.

For every device tier claimed, retain a test report. Track Android Vitals crash, ANR, slow-session and memory indicators during any approved closed tests and after release. The 1 GB ambition is a mandatory research/validation item, not a marketing guarantee.

## 9. Android distribution readiness (future, not now)

- Android App Bundle for Google Play; APK only for appropriate device testing. Sign using owner-controlled release materials kept out of Git. ARM64 support and verified 16 KB page-size compatibility across the engine and native dependencies; include ARMv7 only if validated.
- Target API 36+ per the current Play requirement, and check updated policy, SDK/NDK/JDK and dependency compatibility again at release. Set minimum SDK from actual chosen engine and tested device matrix. Validate manifests/hardware feature filters and Google Play device catalog rather than forcing unsupported installs.
- Use Play Asset Delivery/texture-compression targeting where appropriate; mandatory content must be install-time, not on-demand after launching. Validate complete install, storage, interruption recovery and offline play from first launch through the final mission in airplane mode. High-resolution packs optional for capable devices.
- Play Console quality, Data Safety, privacy policy, content rating, target-audience settings and any applicable personal-account closed-test requirements must be reviewed at release. Do not publish, configure ads, create cloud services or introduce analytics without separate owner direction. Public GitHub does not mean the game has been released.

## 10. Repository operating order — design phase only

This document is the first technical master command; the existing PLAN.md remains the 18-part design roadmap. For each subsequent approved design, prepare a numbered design specification, screenshot/poster concept reference, game-flow/UX detail, asset list, performance implications for each profile and open decisions. Do not begin implementation until the owner explicitly changes the project's phase.

- Preserve original plans and approved design references; number and version changes, and record justification when evidence requires altering earlier choices.
- During design, use Markdown and visual concept assets only. Do not add scaffolding, engine project files, source code, build workflows or build outputs. Do not create issues, releases or other repository changes unrelated to the current authorized design task.
- For future implementation, work in small reviewed milestones, document tests, provide reproducible verification, and use Git history/branches to avoid overwriting approved work. Do not claim completion without a real result.
- At each step, report what was added, what was verified, what remains and any untested assumption. If a technical constraint conflicts with the 1 GB objective, explain the evidence and give viable options to the owner before changing the confirmed support target.

## 11. Research references (official sources)

The following references support platform facts and recommended approaches. The graphics settings, budgets, milestones and gameplay design above are project-specific proposals, not measured performance or official requirements unless marked as such.

1. [Unity 6.3 LTS player requirements](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) — Android/API/ABI, RAM and graphics requirements.
2. [Unity 6.3 Android compatibility](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/introducing/requirements-and-compatibility) — GLES 3.0 support and API 36 targeting.
3. [Unity 6.7 LTS player requirements](https://docs.unity.com/en-us/engine/6000.7/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements) — Android/API/ABI, RAM and graphics requirements.
4. [Unity 6.7 Android compatibility](https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/introducing/requirements-and-compatibility) — GLES 3.1 minimum, Vulkan and URP.
5. [Unity Adaptive Performance](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/runtime-performance-scaling/adaptive-performance/introduction) — workload adaptation and bottleneck/thermal signals.
6. [Android Dynamic Performance Framework](https://developer.android.com/games/optimize/adpf) — Android thermal/CPU optimization.
7. [Android game memory management](https://developer.android.com/games/optimize/memory-overview) — process memory management and measurement.
8. [Unity rendering optimization on mobile](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-optimize-rendering) — mobile rendering and bandwidth.
9. [Unity mobile memory reduction](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-reduce-memory) — memory risks and asset management.
10. [Unity Addressables asynchronous scenes](https://docs.unity.com/en-us/com.unity.addressables/4.1.2/manual/loading-scenes) — asynchronous loading; select package version compatible with chosen engine.
11. [Android frame pacing and slow-session guidance](https://developer.android.com/games/optimize/vitals/slow-session) — frame pacing and sustained performance.
12. [Play texture compression targeting](https://developer.android.com/guide/playcore/asset-delivery/texture-compression) — device-specific texture delivery.
13. [Android 16 KB page size compatibility](https://developer.android.com/guide/practices/page-sizes) — native library and build compatibility.
14. [Google Play target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878) — current API target levels; verify again before release.
15. [Play Console technical quality requirements](https://support.google.com/googleplay/android-developer/answer/17492799) — 64-bit and 16 KB compatibility.
16. [Unity mobile settings reference](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-settings-reference) — mobile build and rendering considerations.

**Master command status:** Design specification only. No game source code, Unity project, build or implementation has been created by this document.


# Design 01 — The Beginning / Scene 01: The Missing Page

**Status:** Visual concept and design specification; no code, audio, animation, gameplay, UI implementation or builds have been made.  
**Revision:** Child-led original humanized 3D cartoon visual direction, replacing the earlier provisional adult lead.  
**Scene ID:** L01-S01 · First launch through first playable tutorial.  
**Scope:** Design 01 of 18; story, boot, main menu, difficulty selection, narrated opening and first objective.

## Visual concept poster (the exact image shared in chat for review)

![SKYCRAFT Scene 01 — The Missing Page; six visual mockups of launch, live menu, difficulty, arrival, mystery and first gameplay](Designs/Posters/01-The-Missing-Page.png)

This is the original generated concept poster, not an actual screenshot or final production art. The reference is for design/production review and is not an asset to bundle into the game runtime. Exact original PNG SHA-256: 58e82c2dde1ae833f534dca4a6850238fe6c7ba5505669f9393396e27bb8bec9. In screen 06, the mountain/wind/sun cards are provisional atmospheric journal clue icons visible before interaction; after inspecting the journal, the actual educational matching UI displays the aircraft-part icons described below. All characters and environments must be created as original rigged 3D assets; use the composition, colors and understandable screen hierarchy as reference. Proposed names/dialogue and screen positions remain editable in subsequent design review.

## A. Characters, atmosphere and opening premise

- **Ayaan / ایان** (proposed age 12): curious and observant child inventor; dark tousled hair, warm aviator-style jacket and contrasting backpack; default playable character for this chapter.
- **Zara / زارا** (proposed age 12): courageous, resourceful child friend; teal jacket and satchel; contributes clues and questions. She is an important peer, not merely a decorative companion.
- **Ustad Rahim / استاد رحیم:** kind adult mentor and retired workshop engineer; silver beard, traditional cap, warm clothing; encourages thinking, makes virtual safety boundaries clear and assists the children.
- Setting: a fictional Karakoram mountain village, an old workshop surrounded by green hills and snow-covered peaks; striking golden daylight gradually changing to soft rain and cool shadows inside. Maintain beautiful original 3D cartoon styling and humanized expressive faces, accurate hands and proportions. No real faces or copied characters.
- Mystery: the old inventor's journal is missing a page. A harmless clue hints at a trail of materials, puzzles and places. The children investigate with the mentor; nobody is threatened or injured. Curious suspense, not distressing horror. This question drives future chapters: what was recorded on the missing page, and who moved it?

## B. Complete screen and scene sequence

| Screen | State and visual | What the player does / what happens next |
|---|---|---|
| S01-A — boot / animated splash | Brief locally loaded skyline and paper glider silhouette crossing SKYCRAFT title; simple camera pan, soft wind and glider whoosh. No ads, online login, loading advertisement or required update. | Launch game. Use real local load status if needed; never fake progress. Let a tap skip optional animation as soon as menu is ready. For Lite/reduced-motion, show lightweight static logo/art and simple fade. |
| S01-B — living main menu | Cozy mountain workshop exterior. Ayaan casually walks/looks toward the hangar, Zara waves nearby, subtle foliage/cloud motion and golden light. Camera gently drifts; all controls stay stationary and readable. Menu animation loops without requiring a video file or streamed assets. | New Game is primary; Continue becomes available only with a valid local save; Settings opens language, audio, brightness/motion, accessibility and graphics choices; Optional Updates is secondary and never required. Back from settings returns to same menu. |
| S01-C — choose adventure | Ayaan and Zara portraits, three readable cards: Explorer (more help), Engineer (recommended balanced), Expert (harder optional logic/less help), Begin Journey. Small back button. | Select difficulty and begin. All story areas and learning remain accessible in every mode. Allow changing hint preferences later without deleting progress. Use explicit confirmation before overwriting an existing save; first-time player needs no account. |
| S01-D — arrival / opening cinematic | Wide valley at sunrise, children follow a calm path toward Karakoram workshop, meet Ustad Rahim by door. Gentle camera transitions based on live local 3D or lightweight static panels at low profile, subtitled dialogue. | Watch or skip the short local cinematic. Skipping immediately surfaces the same objective/history in the local journal. No action punishment or time pressure. |
| S01-E — mystery / missing page reveal | Soft rain outside, safe warm workshop interior. Old inventor journal on wooden desk, a page missing. Small flickering lamp, distant creak and music-free atmospheric rain; no jump scare. Zara points at familiar aviation symbols and mentor calmly encourages investigation. | Observe the clue; select Continue / advance subtitle. The missing-page premise and journal objective must be stored in the save, regardless of cinematic playback. |
| S01-F — first playable tutorial | Third-person camera behind Ayaan in a small streamed workshop cell; Zara nearby. Journal highlighted naturally by desk lamp, minimal touch HUD (move stick, camera swipe and interact button, objective text and optional hint). | Move to the workbench, interact with journal, inspect symbols, solve first educational matching challenge. Save completion and unlock the workshop investigation objective for the next scene. |

### Proposed timing and pacing

Boot and transition animation may be about 2–5 seconds on a ready device, but actual startup must be measured, no forced minimum wait. Display menu promptly after local assets are available. Main menu has no forced cinematic. Arrival cinematic about 25–35 seconds and journal reveal about 15–25 seconds, with skip/advance and subtitles; first playable tutorial about 2–4 minutes depending on player. All timings are design targets and can be adjusted after usability/performance testing.

## C. Narrative script (proposed Urdu dialogue with English UI equivalents)

**Opening visuals:** Paper glider, mountain panorama, village pathway, warm-colored workshop. The mentor opens the door to greet the children.

**استاد رحیم:** ہر بڑی ایجاد ایک سوال سے شروع ہوتی ہے۔ تم دونوں کو ایک ایسی اڑان کا خواب پورا کرنا ہے جس کی کہانی ابھی ادھوری ہے۔  
**ایان:** لیکن استاد جی، ہم شروع کہاں سے کریں؟  
**زارا:** دیکھو، یہاں تو ایک پرانی نوٹ بک بھی ہے!  
**استاد رحیم:** یہ میرے استاد کی یادگار ہے۔ اس میں جہاز کے مختلف حصوں کے بارے میں سیکھنے کی بہت سی باتیں لکھی ہیں۔  
**زارا:** رکیے! اس کا ایک صفحہ غائب ہے۔  
**ایان:** شاید باقی صفحات میں کوئی اشارہ ہو۔ ہم اسے کیسے تلاش کریں؟  
**استاد رحیم:** گھبرانے کی ضرورت نہیں۔ پہلے جو معلومات ہمارے پاس ہیں انہیں سمجھو۔ مل کر سوچو، اور جلد بازی نہ کرو۔  
**Objective shown:** Inspect the journal / نوٹ بک کا جائزہ لیں۔

Voice, music and final audio are later production work. Design for optional captions and subtitles in Urdu and English; use brief ambient effects such as paper flutter, wind, birds, soft rain and gentle workshop creaks, with an accessible volume control. Do not make essential hints audio-only.

## D. First cognitive challenge — The Three Symbols

The journal shows three educational icons. **Wing / پر**، **Propeller / پروپیلر** اور **Landing Gear / لینڈنگ گیئر**.
- The abstract clue asks: Which part helps generate lift as air flows around it? Player selects the wing icon, with a short animation explaining the general purpose of a wing.
- Follow-up challenge: match the other two icons to their primary roles (propeller moves air to provide thrust; landing gear supports ground movement and landing). Offer child-friendly visual cards and short explanations.
- Incorrect response provides calm, specific conceptual feedback and allows unlimited retries; Explorer includes a visual hint, Engineer uses a textual clue, Expert may reveal the explanation after a thoughtful attempt. No coins, penalties, lost time, or involuntary ads.
- Correct matching awards a journal entry (not a real aircraft build instruction) and reveals a new harmless clue for the next scene. The next scene opens with a clear instruction such as "Talk to Ustad Rahim"; its detailed mission is deliberately left for the following design.
- The tutorial verifies that movement, camera interaction, captions, controls and first save work. Keep the first task simple enough to learn, then increase multi-step logic later.

## E. Offline, mobile performance and accessibility checklist for Scene 01

- All six states and their required assets are bundled at install time, including offline Urdu/English text, icons, required audio/subtitles and save metadata. No initial content downloads, remote config, login, ad or network wait. Settings/Optional Updates available independent of the opening sequence. If offline, show a brief dismissible message only when the player voluntarily requests updates; gameplay continues.
- Keep boot/title/menu asset count small. Main menu reuses character rigs and a compact workshop exterior rather than loading the world. On 1 GB Lite profile, use a static background or minimal animated loop, baked light, low-poly LODs and a lightweight fade; preserve exactly the same menu, story and puzzle. High profile may add foliage/motion, lighting and particles. Avoid high-resolution pre-rendered intro videos and duplicate assets.
- Loading: initialize conservative device profile, preload only necessary local assets, avoid large memory spikes. Main gameplay workshop cell loaded asynchronously and never waits for internet. Unload cinematic-only assets on entry. Keep touch controls readable and responsive. Reduced motion, text readability, subtitles, larger buttons and clear skip navigation.
- Save checkpoints: after difficulty/intro start, after the journal discovery, and after first puzzle completion. Restore accurately after pause, process kill, app close and airplane-mode relaunch. Invalid/missing save disables Continue; handle recovery gracefully.
- Asset scope: Ayaan, Zara, Rahim, character rig/animations (walk, wave, point, inspect, talk), modular workshop exterior/interior, small mountain vista, paper glider prop, journal/pages and three educational icons; amber/charcoal UI widgets and localized text. Optional cosmetic details never hide clues or affect success.
- Quality acceptance for future implementation: verify airplane-mode first launch, complete story skip/replay, difficulty choices, fresh start/continue, puzzle wrong/correct/hint paths, update-offline dismissal, touch controls and safe local save. On an actual compatible 1 GB device measure cold/warm startup, active memory, peak transition memory, sustained frame times and input responsiveness. Mark no target complete until tested; no marketing screenshots presented as gameplay until built.
- Scene completion criteria during today's design-only phase: six screen concepts, story and dialogue, first puzzle, complete flow, offline policy, scalable visual direction and the exact visual poster stored and linked here. No source code or implementation.

**End state:** first tutorial completed; the player knows basic touch movement and has learned the three aircraft-part functions, and the missing journal page remains the overarching mystery. Continue the next numbered scene only after review.

