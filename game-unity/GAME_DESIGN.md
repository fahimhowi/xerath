# XERATH — Open-World Game Design Plan

## Vision
XERATH is an original, mobile-first, third-person open-world adventure and life-simulation game. It takes broad genre inspiration from large open-world games: a living city, a story campaign, side activities, enterable buildings, vehicles, shops, homes, companion characters, and free-roam play. It does not copy GTA characters, maps, missions, dialogue, logos, or assets.

## Platform and technical targets
- Engine: Unity (URP preferred for Android).
- Primary target: Android; offline single-player.
- Device-first performance: scalable Low / Medium / High settings.
- FPS choices: 30 / 45 / 60 / 90 / 120 caps where supported; these are caps, not guarantees.
- Local save for story progress, player location, owned items, settings, and mission state.
- Keep online services optional. Core game must remain playable offline.

## World structure
Build the world in streamed districts rather than one enormous scene:
1. Downtown: offices, apartments, shopping streets, bank exterior/interior, transit hub.
2. Residential district: enterable homes, apartments, parks, local stores.
3. Coast and marina: beach, boats, docks, waterfront activities.
4. Industrial district: warehouses, workshops, delivery routes.
5. Rural outskirts: roads, farms, hills, small settlements.
6. Airport and transport district: runway surroundings and hangars as later expansion.

## Core systems
- Third-person movement: walk, run, jump, climb selected surfaces, interact.
- Rope traversal: fictional grappling traversal for reaching marked anchor points.
- Vehicles: cars, bikes, buses, vans and boats; enter/exit, drive, park, basic traffic.
- Interiors: selected buildings can be entered; rooms have interaction points and save-safe transitions.
- Shops and economy: buy clothes, food, vehicle upgrades and property using fictional in-game currency.
- Homes: rent/buy selected properties, sleep to advance time, change outfits, store collectibles.
- NPC simulation: pedestrians, workers, shopkeepers, drivers and service staff with schedules and simple reactions.
- Companion: an original AI-style companion using offline dialogue/state logic initially; optional online AI can be considered later with privacy and cost controls.
- World simulation: day/night, weather presets, traffic density and ambient audio.
- Missions: main story, side stories, delivery, exploration, driving, rescue, timed challenges and character quests.
- Endings: branching story decisions, multiple conclusions, post-story free roam.
- Accessibility: adjustable controls, subtitles, sensitivity and graphics options.

## Story and tone
Create original characters, locations and a new story. Keep action stylized and non-graphic. Focus on character relationships, mystery, exploration, driving, rescue, rivalries and consequences. No explicit sexual content or graphic violence.

## Development phases
### Phase 1 — Playable vertical slice
- One compact district with roads, buildings and a small interior.
- Player movement, camera, mobile joystick and interaction button.
- One drivable vehicle.
- One simple rope traversal route.
- Day/night cycle and local save.
- Three short missions and one NPC companion prototype.

### Phase 2 — Living district
- Pedestrian and traffic systems.
- Shops, currency, clothing and a home.
- More enterable interiors and side activities.
- Mission tracking and dialogue system.

### Phase 3 — Story campaign
- Original cast, cutscenes/dialogue, mission chains and branching choices.
- More districts, vehicles and companion progression.
- Multiple endings and post-story activities.

### Phase 4 — Optimization and release preparation
- Android profiling, memory budgets, LODs, occlusion culling, baked lighting and asset compression.
- Device-based graphics presets and performance testing.
- Build/signing pipeline and installable test APK.

## Scope and honest constraints
A full-scale open world is a long-term project. Start with a small, complete vertical slice and expand only after it runs reliably on target phones. A 120 FPS option cannot guarantee 120 FPS; actual performance depends on device display, GPU/CPU load, thermals and scene complexity. Unity Android builds require a compatible Unity build environment; GitHub source files alone are not an APK.
