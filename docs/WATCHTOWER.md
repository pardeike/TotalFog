# Watchtower design and validation

## Current status

Current source includes the production tower, timed/drafted orders, wall-link
correction, front ladder placement, native-style blueprints and rotating
undrafted lookouts. RimWorld 1.7 loads the active `1.7/` payload. Earlier native
1.7 controls cover the user's three-tower row drag, watch/draft
transitions, blueprint presentation, all four lookout facings and a visible
tower melee attack.
A bounded native Core-only check on both 1.6 and 1.7 rejects hidden Thing acquisition and shots,
retains visible targets and blind-cell fire, and completes replacement retrieval
after an ascending rescuer dies. Earlier larger suites retain their recorded hashes.
The 13 October Core-only CE 16.7.3.0 slice renews all 26 collision, native
incoming/outgoing arrow, low-wall/tall-obstacle, in-flight save/load and descent
controls on DLL d05f0d97. Broader 1.7 combat and optional-mod acceptance remain
open. Performance retains the accepted Total Fog baseline; further Multiplayer
work is deferred until a concrete report needs it.

The larger suites and performance numbers below belong to the earlier 1.6
preliminary pair and its recorded candidates. The 13 October private pair
includes the subsequent tower corrections, while retaining the earlier broader
checks at their recorded hashes. Later source work is not automatically present
in that archive. [COVERAGE.md](COVERAGE.md#current-status) owns overall status;
[VALIDATION.md](VALIDATION.md) retains candidate hashes, failures and receipts.

## Automatic lookout work in 1.7

Set a colonist's **Surveillance** priority in the Work tab to assign camera
and lookout work. Surveillance is the former Cameras column and keeps its saved
priorities. The native scheduler offers camera consoles first. It offers tower
work to undrafted colonists with sight and movement when both the deck and the
ladder approach are in their allowed area. The Intellectual work tag applies to
camera consoles, so a colonist who cannot do Intellectual work can still keep watch.

A lookout keeps watch for up to one in-game hour. The usual ladder descent lets
the native scheduler choose the next job from a walkable cell. Sight drops during
descent, including when the same colonist returns for another shift. Changing the
schedule to sleep or recreation ends tower work early. Drafting a lookout on the
deck converts the position to a manual hold. Right-click a tower for a manual
timed watch or drafted hold.

Run `totalfog/watchtower_lookout_work` on a paused initialized single-player
fixture with two eligible colonists and a clear patch. It stages a tower and
console, exercises the native work scheduler, then reloads the supplied save.
It passes on macOS RimWorld 1.7.5028 with the vanilla Work tab, Work Rework
1.0.3 and [FSF] Complex Jobs. `totalfog/prepare_lookout_role_fixture` stages a
single assignment for WorkRoles migration. WorkRoles 1.9.3 created and assigned
Surveillance, and the worker took the tower in single-player and shared-colony
Multiplayer.

For two-client 1.7 lookout checks, register `totalfog/multiplayer_watchtower`
on both main menus. Use `setup-lookout` to stage the worker and `priority` to
submit a native Work priority change. Compare both clients at matching paused
clocks. The 1.7 port passed assignment, ascent, sight, cold live rejoin and
descent on disable. The host's map-biome exception in ambient-sound setup also
reproduces with Total Fog absent. These checks cover one local shared-colony
session on the 1.7 port.

## Recorded 1.6 production evidence

The local feedback fixes follow the preliminary gameplay pair privately
delivered on 12 October 2026, following the
compact-deck artwork accepted by Andreas on 11 October 2026. Keep its
shape, outlines, native wall joins and fitted occupant position. The later
stretched texture experiment was rejected; the previous design is again the
default. Native-scale wall-front pieces remain a separate optional experiment.
A separate
non-shipping native access prototype is retained as a historical control. The
new production definition, ladder jobs, elevated sight and ordinary bullet policy
pass the expanded 76-check native suite. The separate native combat/weather
suite passes 75 checks, 15 carrier-emergency checks pass, and native projectile
and construction/breach boundary controls pass. Further combat
producers and broader compatibility acceptance remain outstanding. Final gameplay
bytes pass the bounded original-mod TPS floor; wide frame tails remain a limit.
The fresh shared-colony Multiplayer tower slice now passes 27 controls for native
player orders, all four settings, matching fog/actor state, partial descent,
cold live rejoin and deterministic collapse/death. The existing reflection-only
loader error remains a limit on overall acceptance; saved-replay loading,
separate factions, combined mods and cross-platform tower checks remain open.
The optional CE adapter passes 26 native controls for real bow producers,
incoming damage, climb/descent collision height, tall obstacles, projected
arrows and in-flight reload. This is a bounded weapon/height slice, not every CE
weapon or combined loadout. A fresh 65-check core lifecycle run also passes on
this candidate without CE loaded.
The paired zombie slice passes 27 native controls for wall pushing, structure
attacks, spitter center/ladder landings and an actual bomber collapse. The
spitter payload fix belongs to Zombieland and has no Total Fog dependency.
This replaces the retired watchtower
concept; existing legacy towers do not grow into a new 3x3 footprint on loading.
The new definition and runtime types belong to Total Fog.

## Production checkpoint

`TotalFog_Watchtower` is the new, solid 3x3 stuff building. Legacy saved towers
keep their old footprints and remain retired. Defaults are a 2x pawn sight
multiplier, a 96-cell sight cap, 120 ticks per full climb/descent and shooting
disabled. All four values are settings and use the existing Multiplayer settings
registration. These defaults remain provisional for preliminary playtesting.

New placements face the ladder south toward the player by default; existing
towers retain their saved rotation. Blueprints and placement ghosts use the
native tint with a strong outer contour, broad translucent interior strokes
and a visible translucent fill. Preview geometry omits the wooden cross-braces.
Completed tower artwork retains its materials and detail. The four-rotation
preview mesh cache and two drawing passes remain unchanged.

The generated blueprint uses `RealtimeOnly`, applied after final definition
loading, so native blueprint drawing invokes the custom preview graphic.
Completed towers retain `MapMeshAndRealTime` for their wall-link registration.
Planning follows native resource rules: an insufficient stock warning does not
prevent placement. The 14 October Steam 1.7 check verifies saved and fresh
blueprints with that warning still present; see VALIDATION.md for exact bytes.

Blueprints remain native `Blueprint_Build` instances and construction uses native
`Frame` instances. Owned plans and frames keep their ordinary control commands
outside current sight. Fog filters unavailable Things before native click cycling,
double-click matching and rectangle category priority, so a hidden resource or
pawn cannot preempt the plans. The 14 October native slice verifies tower and
vanilla wall drag selection, grouped cancellation, Forbid/Allow, Build copy and
four-plan double-click matching. It does not renew the construction job sequence.

Completed towers block all nine footprint cells. Native blueprints remain
walkable until construction, like other unbuilt structures. The tower requires
Heavy terrain support across its footprint; unlike walls whose support can vary
with stuff, the tower keeps that same requirement for every material.

Player orders follow native draft and building-use patterns. Drafted colonists
can hold until undrafted or ordered elsewhere; timed watches of 1, 2 or 4 game
hours work with either draft state and do not change it. Time starts at the deck,
uses the native job/toil timer and is retained across save/load. The inspection
panel shows the release condition or remaining time. Explicit player orders do
not end at the ordinary hunger/rest thresholds: a hungry pawn still holds its
drafted position or completes the requested time. Autonomous undrafted orders
retain their needs checks. Downing, mental states, burning and native job
interruptions still end duty. Drafting a lookout already watching on the deck
converts its current watch into a drafted hold, retaining occupation and reservations.
Undrafting still interrupts through RimWorld's existing job tracker and descent
finalizer. Automatic shooting
respects Fire at will. Both ladder directions own native facing during the climb
and face the rungs. Undrafted lookouts turn through south, west, north and east,
pausing 360 game ticks at each direction. The phase comes from the existing job
clock, with no extra saved state or random calls. Idle drafted lookouts face
south toward the player. Native combat facing still takes priority while aiming.

Drafted Go here orders recognize both the logical center and the drawn platform
cells, including the lower visible deck and the raised pawn position. Native
drag input keeps its platform anchor instead of snapping to ground; formation
previews and labels use the raised position. Native dragged lines distribute pawns across individual platforms; Achtung
uses the same destination and ordered-job pipeline with one optional late-bound
anchor hook. The tower stays solid for ordinary pathfinding, with one occupant
and native reservations. Undrafted pawns clear the ladder by one reachable cell
after duty, unless queued work already provides their next destination.

Route eligibility for a registered platform actor uses the ladder entrance as
the ground starting point before their descent. Other pawns, blocked ladders
and the footprint's native impassability retain their original rules. Targets,
danger limits and traversal modes still pass through native reachability.

The earlier local follow-up passes 59 focused native order/facing/wall controls with
Core, Harmony, RimBridgeServer, Camera+ and Total Fog. The delivered pair's
broader combat, CE, Multiplayer and performance evidence below belongs to its
older recorded bytes; these slices have not been rerun for the follow-up.
The later shared `Current/` candidate passes a literal three-pawn row drag in
the user's native 1.7 save, idle south facing, undraft descent, and conversion
of a timed undrafted watch into drafted holding. Its broader order fixture
could not stage clear ground in that map. See VALIDATION.md for exact bytes and
the limits of this focused check.

The realtime tower registers its wall flags across the full footprint when it
spawns and removes them when it despawns. It does not declare a mesh link drawer.
Adjacent walls choose their connected native texture before the existing
cached slanted cut is drawn, preventing a disconnected end cap inside the join.
The accepted tower mesh and the wall's own printed material remain unchanged.

`totalfog/watchtower_gameplay` exercises the actual player definition and job,
not injected prototype classes. Public Steam 1.6.4871 with all DLCs passes all
76 checks, including four ladder rotations, timed descent after a drafted move,
opaque roofs, shooting disabled, native incoming/outgoing bullet damage across
a freestanding wall, ladder rescue followed by native bed rescue, and collapse.
Close and wider captures show raised pawn labels and selection brackets. The
actual camera-edge control excludes the pawn's native ground bounds while its
raised bounds and native drawing remain active. Native shield drawing reads the
same scoped pawn draw tracker as the body. Loose impact particles keep their
native world position, velocity and definition offsets, with an additional
presentation offset that survives motion. Visibility checks exclude that bonus.
Shield absorption retains the native damage and energy behavior.
The carrier-emergency suite covers collapse, downing and death during retrieval.
Native drop handling retains one patient/body, releases carrier ownership and
applies the same scaled fall injury to a living carried patient.
The native bed search keeps its own preferences and validation, using the ladder
approach as its reachability search root for an elevated patient.

The expanded checkpoint reloads during ascent, descent, bullet flight and a
carrying rescue, a temporary rescuer's ascent and a corpse still on the deck.
It also checks blocked exits, reversing a partial climb,
recovery from downing, an interrupted rescuer, death, projected corpse selection
and corpse retrieval. Occupant and temporary rescuer elevations are saved on
the tower; drawing reads those values without moving simulation coordinates.
Native loading briefly moves only the tower's saved actors out of its footprint
during building collision checks, then restores their saved cells. Native
unwalkable-position recovery accepts only the tower's own platform actors; the
ordinary path grid stays impassable to everybody else. Saved references
retain the native dead pawn owned by its corpse; otherwise the engine would
forget the platform owner and refund the tower during load-time collision checks.
Retrieval reserves its destination bed before climbing, using native bed rules.

Mesh/material creation runs after loading finishes on the main thread. Native
wall printing preserves the outer random stream. Muzzle flashes, attached
ordinary motes and attached fire pass actual native drawing controls in
`totalfog/watchtower_combat`. Projectile meshes rotate along their projected
flight, shadows remain at native ground coordinates and bonus culling bounds
follow the raised drawing. Native targeting, default-off shooting, tall blockers,
ground melee exclusion and all four blueprint/ghost rotations have controls.
Native lightning damages wood and exposed occupants on both wood and stone;
stone structure damage matches native resistance within integer rounding.
An elevated actor keeps its fire resistance but no longer receives protection
from the solid tower beneath it. Ordinary ground actors retain that protection.

Rendering projects the native pawn only in drawing/UI calls. Projectile
interception uses a separate height rule and keeps `ExactPosition` in native
map space. Own-footprint exemptions use private sight windows. Native wall
geometry is captured through an existing native layer object; no custom
SectionLayer is registered in every map section. The original control artwork
remains in the companion.

Fog shading treats the opaque 3x3 base as one surface, using the least opacity
of its physical footprint cells. It leaves discovery, current sight, combat
queries and neighbouring ground unchanged. Whole-footprint section invalidation
follows sight changes and native spawn/despawn. The 14 October Steam 1.7 Refog
reproduction and independent target/uploaded mesh checks pass on DLL a43afaf6;
section seams, map corners and short edge buffers have pure controls. A follow-up
on DLL 9635b448 extends depth protection to the raised deck and lookout, whose
artwork reaches beyond the physical footprint. Native occupied-tower Refog
restores exploration fog for actual current sight even when the native flood
fill starts inside the solid tower. Unknown background remains shaded. The
focused check includes a native sandstone blueprint; broader 1.6 rendering and
remembered wall-material pixel checks are not renewed by this follow-up.

The solid base protects a partly climbed actor from incoming fire on the opposite
side; the open ladder side remains exposed. A completed platform is exempt from
its own footprint. A real rear bullet damages the base without injuring the
partial climber. A native frag grenade completes flight/fuse and damages its
ground target without damaging the source tower. Custom projectile rotation
overrides remain native; Zombieland's spinning ball passes actual drawing checks.

A native blueprint becomes a frame and a native worker completes it, preserving
material, rotation and all nine solid cells. Materials are prefilled in this
control, so it does not establish hauling. Native wall spawn/removal rebuilds
and clears the cached joins. The native breach job giver, supplied a target and
a valid lord, issues an attack that actually damages the tower. This is not an
autonomous breacher raid.

The initial performance samples were limited by existing combat in the base save.
A bounded native trace identifies ordinary attack/AI slowdown requests. After
staging quiet native waiting pawns and allowing that timer to expire normally,
four 4-second close/wide samples retain multiplier 15 on every measured tick,
with private speed boost disabled. Ground/occupied throughput is 882–890 TPS.
This is a small stationary-tower cost check with 128 waiting pawns, not the
whole-game comparison against the original mod. The later final-byte comparison
uses three fresh original/candidate pairs with 1,000 zombies and native fourth
speed throughout: 317.97 versus 280.36 median TPS. A separate one-pair wide spot
check covers 50,750 cells: 161.15 versus 155.68 TPS, with frame p95 worse at
86.95 versus 74.38 ms. This accepts the bounded TPS floor, not universal
performance or improved wide frame tails. That common baseline has no occupied
towers. Further combat producers,
autonomous raids/hauling, special-zombie route/target AI and broader CE/Multiplayer
acceptance remain open. Exact tested bytes and newer changes are recorded in
VALIDATION.md.

This checkpoint is not a release or complete tower acceptance. Record remaining
cases and their actual evidence below rather than inferring them from the first
suite.

## Requested behavior

- One rotatable 3x3 structure made from Woody, Stony or Metallic stuff, with
  ordinary material-based health, construction, repair and flammability.
- The lookout stands in the center on a compact upper deck, currently drawn
  1.4 cells wide. Railings sit close to that standing point; the outer footprint
  supplies supports and slanted walls. One outer middle cell supplies the ladder.
- Climbing up and down takes game time and has the normal native progress bar.
  The pawn moves gradually from the cell adjacent to the ladder all the way to
  the center, facing the direction of travel. Descent reverses that movement.
- Only an occupant who has finished climbing gains substantially increased,
  configurable sight. Low walls do not block that sight; mountains and other
  watchtowers do. Normal ground-level sight remains unchanged.
- The occupant is easier to shoot. Destruction can cause severe fall/crush injury.
- Shooting from the platform is disabled by default and configurable.
- When enabled, tower shots can pass over low walls. This was confirmed during
  design review on 2026-10-11; ordinary projectile behavior is insufficient.
- Towers attract a greater share of ordinary lightning strikes. Occupants can
  be injured and flammable towers can catch fire.

## Operating rules and prototype history

The production checkpoint above is the current implementation. The prototype
notes below preserve the earlier design controls and their limits; they do not
override newer production evidence. Optional blind areas and automatic staffing
remain proposals.

Use one platform occupant and an explicit watch job. Keep the pawn spawned on
the map, selectable and governed by native health, damage, needs and faction
rules. Do not place the pawn in a container or create a second simulation layer.
The logical pawn position remains the tower's center cell; the upper-platform
position is a presentation projection. The paused artwork fixture verifies this
for all four occupants and records their projected DrawPos separately. Its
scoped DrawPos postfix is test instrumentation, not the final gameplay patch:
production rendering must avoid changing unrelated consumers of DrawPos, and
elevated sight/projectile/cover rules must be implemented explicitly.
Climbing, on-platform and descending are simulation states; rendering only reads
their progress. Ladder rotation changes the approach cell and drawing together.

Drafted orders and ordinary job interruptions must descend before leaving.
Downing, death, fire/panic, mental breaks and destruction must release the job and
reservation safely. Rescue access must work for a helpless occupant; the one-person
platform rule must permit the temporary rescuer needed to carry that pawn down.
An inaccessible ladder prevents new occupation. It must not silently strand an
existing occupant or teleport a healthy pawn out of danger.

Initially prefer an explicit player order, with needs able to end the watch.
Automatic staffing and schedules remain proposed, not requirements for the first
implementation. Enemies and faction ownership must use the same occupation rules.
Towers must not support roofs or become portable minified structures.

### Historical footprint prototype

The first footprint prototype uses one native impassable 3x3 edifice, with one
authoritative structural health value. Ordinary navigation cannot enter its
center. A ladder job paths to the exterior approach cell and animates ascent;
the pawn's native logical position moves to the center at completed ascent,
and back to the approach at completed descent. No native pathfinding is patched.
The fixture proves that route in all four rotations, native reservations,
blocked-entry rejection, retrieval and subsequent native rescue-to-bed.
Native breaching predicates recognize it, but a natural breacher attack remains
unverified. Avoid nine independently maintained building objects.

The prototype is not the player job. It uses immediate emergency cleanup on
interruption, not the required timed descent, and does not define what to do
when an exit becomes blocked. These, automatic rescue discovery, persistence,
death/destruction, drawing occlusion during climbing and final combat geometry
were addressed in the production checkpoints above. The prototype remains a
historical control.

## Sight and combat

An occupied tower uses an elevated sight policy. Ground observers retain the
existing wall-blocking policy. Its own structure must not block its occupant's
elevated cast; other towers remain opaque. Do not temporarily mutate shared
blocker grids to achieve this exemption. Roofed rooms both hide their interiors
and block elevated sight beyond them. They are opaque obstacles, not merely
cells omitted from the visible result. Natural rock, mountain roofs and other
towers also remain opaque. Seeing over a freestanding wall must not reveal a
pawn or item through its building's roof.
Tree handling retains the configured tree-blocking policy.

A narrow blind strip immediately behind low walls is a tentative option, only
if it can reuse the cast without expensive extra passes. A blind area near the
tower is also tentative. Neither is part of the current implementation. If adopted,
these rules affect this elevated observer only; another observer who sees the
same cells still reveals them. Do not hide nearby cells globally.

## Artwork and adjacent wall history

The following records the 11 October design/prototype review. Production now
uses the accepted compact deck and cached native wall joins. The optional
native-front texture studies remain diagnostics, not the default building.

Start with empty and occupied wood/granite towers. Show the 3x3 footprint, a
raised compact center platform, close railings, supports or slanted masonry walls,
and the rotated ladder. The pawn remains a real native pawn. The drawing must
put the foreground railing in front of it without hiding the whole pawn.

Wall placement is a normal use case. Include a straight perimeter wall meeting
opposite tower edges and a corner meeting two adjacent edges in the first
visual review. Walls meet the outer footprint; they do not share tower cells.
The platform stays visibly above wall height. Keep actual native walls and
their link flags, reusing small fragments of their printed geometry for visual
overlap rather than spawning extra wall objects. The ladder and its approach
cell must remain clear, including at corners. Final construction/pathfinding checks must
reject blocked access without inventing automatic openings in player walls.

The initial visual prototype belongs to the non-shipping BridgeTools companion.
It uses colored meshes built once when spawned and RimWorld's native material;
the accepted default retains its broad hand-drawn surface divisions. The separate
`nativeFrontPieces` fixture option copies the front band of an actual printed
straight wall using only translation/repetition and clipping. Native texture
scale is preserved on the front; the deck and side faces stay unchanged. No image
is copied or generated. This adds one cached pass only to the experimental towers.
Custom wall shapes/shaders and styled-wall selection remain unverified.
It needs no new AssetBundle.
It renders a paused fixture only, then removes its
temporary drawing patch and objects and reloads the unchanged save. It does not
establish placement, climbing, elevated sight, targeting or combat behavior.
The native review covers wood/granite empty and occupied, a straight wall,
a corner and four ladder rotations in one combined screenshot. In the compact
draft, the rear ladder is drawn before the floor so the deck hides the section
behind it; its railing opening remains visible. The foreground railing uses
a layer above the pawn without obscuring the occupant. These are geometry sketches, not final
artwork or animation. See [VALIDATION.md](VALIDATION.md) for the exact tested pair.

### Compact upper deck

The 11 October follow-up implements Andreas's smaller-deck direction in the
test-only drawing. The base and wall joins remain 3x3; the upper deck is 1.4x1.4
cells and the railing sits 0.65 cells from the center. The visual height projects
1.2 cells toward map north in every rotation. The platform floor and railings
are then shifted 0.18 cells toward the viewer, independently of the pawn, to
improve their alignment and leave the rear support edge slightly above the deck.
The ladder's upper attachment follows that shift while its foot remains fixed.
The occupant's drawing projection is 1.65 cells northward: an additional 0.45
cells compensates for the body base sitting below the native sprite origin.
That correction was fitted against the staged native adult colonists, placing
their body base near the deck center, including with the ladder at the front.
It is an artwork fit, not an engine constant or proof for other body renderers.
These are drawing offsets, not physical pawn elevation or implemented climb
progress. Four tapered faces join the wider base to the small deck. The ladder
leans inward from the outer approach.

At Andreas's request, the artwork uses fewer ladder rungs and thicker dark
outlines. The stretched texture follow-up was rejected and the hand-drawn surface
divisions restored. A separate native-scale front-only comparison keeps timber
braces, with the old wood/granite designs beside it as controls. Real native
colonists remain legible on the compact platform. The 1.4-cell proportions are
a reviewable draft, not a final art commitment. The older wide-deck screenshot
remains preserved for comparison.

### Outline weight and connected walls

Outline weight should describe the visible shape rather than enclose every
surface detail equally. A heavy contour separates the tower from the ground;
lighter lines describe braces, masonry courses and folds between its faces.
Openings in the ladder and railing can still need strong edges. When a wall
joins, its end cap disappears into the tower and the outside contour follows
the combined shape. A lighter junction seam preserves the tower's extra height.
This is an artwork direction, not a universal rule for every RimWorld graphic.

The optional `silhouetteOutlines` companion study compares six versions of this
treatment with two accepted controls, without changing proportions, occupant
fit or the default artwork. Andreas's three original building screenshots show
broad light/dark faces, soft raised edges and much quieter internal seams. The
study applies these with vertex-color shading and narrow beam highlights. Deck
and beam lighting stay fixed in map space when the ladder rotates. Wider,
lower-contrast internal edges replace the earlier jagged hairlines. It adds no
material passes. Native straight wood and corner granite joins were inspected;
do not treat the study as approved production artwork.

Andreas accepted the refined direction for now and requested a useful-material
board with native walls on both sides. The `materialComparison` companion mode
stages wood, all five stone types, steel, plasteel, uranium and bioferrite. Gold
and jade are excluded; this comparison does not define production material
restrictions. It uses native `DrawColor` values and actual neighbouring wall
graphics, with timber braces, masonry courses or smooth metal faces as appropriate.
The ladder stays wooden. Rounded cached joins connect outer contour and beam
ends without extra material passes. The native lighting overlay is temporarily
disabled for a neutral colour comparison and restored afterwards. This board
contains no occupants; use the existing occupied/rotation fixture for those.

### Cached native wall overlap prototype

The companion now prints the actual adjacent wall into a temporary native
SectionLayer, retaining its materials, texture coordinates, vertex colours,
secondary texture coordinates, normals and connection state. It shifts a small
fragment into the tower and clips its triangles once to the overlap boundaries.
The side join's diagonal clipping edge and dark visible seam use the same
definition. Layering puts these fragments above the lower supports and below
the platform/railing. The ladder's geometry is unchanged. No replacement masking
shader or extra simulation wall object is created.

Public 1.6 source inspection confirms that Graphic_Linked.MatSingleFor resolves
the connected material from the actual wall and its neighbours. A material-only
copy does not include all geometry: Graphic_LinkedCornerFiller.Print adds extra
corner planes. Graphic.Print and SectionLayer/MapDrawLayer provide a possible
route for retaining the actual printed geometry and materials. The straight
wood and granite corner fixtures now establish the appearance of native centered
joins. This is not a compatibility guarantee for other renderers.
Mods with dynamic DrawAt rendering, animated shaders or external drawing patches
need explicit checks before claiming support.

Resolve reusable graphics after mod loading on the game thread. Build only the
small set needed by the prototype or encountered tower/material combinations;
do not eagerly generate every modded wall/stuff permutation. The exact join
depends on neighbouring placed walls, so build it on tower spawn/load and
invalidate it on relevant local wall or appearance changes. Rendering reads
cached meshes and materials without rebuilding, scanning neighbours or allocating
each frame. The fixture explicitly rebuilds its caches after staging the walls.
Native counts are two draw calls for an unjoined tower, three for the straight
wood example and four for the granite corner, with joins grouped by material.
This is a draw-call count, not a benchmark. Wall spawn/destruction/appearance
invalidation, off-center edge joins and a launch warmup were still implementation
work at this prototype checkpoint. Production now handles local wall-cache
invalidation, with native construction/link controls recorded above. Broader
modded wall graphics remain unverified.

An empty tower provides no sight. Sleeping or downed occupants provide no elevated
sight. Tower range scales with the lookout's ordinary sight capacities and
weather/lighting rules. Proposed starting balance is about twice normal sight,
with a finite maximum radius chosen from measured cost rather than an unlimited
multiplier. Production currently uses 2x with a 96-cell cap; performance evidence
and the finite settings bounds are recorded in the production checkpoint.

Sight, attack target eligibility, cover and projectile interception are separate
rules. Incoming fire also matters: merely increasing hit chance cannot make a
bullet cross a wall that still intercepts it. Prefer an exposure/cover penalty
over a damage multiplier; ordinary armor still applies. Ground melee attackers
must not hit a raised pawn merely because their map cells are adjacent. Attacking
the structure is their basic counter; special climbing creatures need an explicit
integration decision.

Confirmed choice: enabled platform shooting permits shots over low walls.
Outgoing and incoming trajectories therefore need elevation-aware interception,
with mountains and other towers still acting as tall obstacles. The policy must
not simply let the projectile ignore every building along its path. Native
targeting, target cover and intermediate obstacles must agree with the trajectory.
Combat Extended uses the optional adapter and native bow/height controls recorded
above. Further weapons and combined loadouts remain unverified.
The disabled-shooting policy must cover automatic and manual ranged attacks, with
an explicit decision for offensive abilities and thrown weapons.

## Destruction and weather

Damage, repair and burning remain native building behavior. Breachers should be
able to destroy the structure through their ordinary attack flow. Public 1.6
BreachingUtility requires an edifice and checks actual blocking/path conditions;
giving a decorative standable building more hit points alone does not establish
wall-like breaching behavior.

On destructive collapse, remove elevated sight, apply fall/crush damage once and
leave survivors in a valid ground cell. Distinguish hostile destruction/fire from
ordinary deconstruction: deconstruction waits for an empty platform. Occupants
are not exempt from native explosions or damage during climbing.

Use severe, variable crush injuries inspired by roof collapse, not literal
mountain-collapse logic. Public 1.6 RoofCollapserImmediate's thick-roof branch
applies lethal brain-directed damage. Do not create or collapse a real map roof
to simulate a tower falling.

Bias the destination of existing lightning events toward eligible unroofed
towers. Do not increase storm frequency or give every tower its own timer.
Use ordinary native strike/fire behavior with an explicit occupant damage rule,
avoiding duplicate damage if the native strike already hits the occupant.
Metal may burn less but must not automatically protect the occupant from lightning.
Weather/audio remains global under the existing fog policy.

## Performance, persistence and compatibility

Reuse the current casting and coverage machinery with the smallest separate
elevated blocker policy. A doubled radius can cover roughly four times the cells.
Recompute when occupation, source position, range or relevant blockers change;
avoid recasting a stationary tower every tick, full-map scans and per-frame
allocations. Any added indices should be sparse or initialized only when needed.

Occupant ownership, job phase and progress must survive save/load. Job completion,
collapse, lightning and settings use game ticks/native deterministic randomness.
Multiplayer synchronizes gameplay settings and actions; rendering never advances
climbing. Tower blocker changes follow the existing map/faction invalidation path.

Keep optional combat/mod exceptions outside the core sight algorithm. Before
adding public integration APIs, prove the actual missing contract. Zombieland
needs explicit melee/climbing/rescue checks; CE needs native targeting, cover and
projectile controls. Do not infer compatibility from successful vanilla sight.

## Order feedback checkpoint, 12 October 2026

This is the earlier source-only 1.6 order candidate. The later shared `Current/`
and native 1.7 results are recorded above and in VALIDATION.md; the statements
below about unchanged installed bytes belong to this checkpoint.

The 2026-10-12 order follow-up passes 80 native assertions in public 1.6.4871,
using the offline installation and a copy of the active save, with current
Achtung loaded. The fixture now starts its four lookouts at 9% food rather than
full needs. It covers explicit drafted holds, native undrafting, one-cell ladder
clearance, all four facings, an actual Achtung move order, a native dragged line
onto four towers, one-hour expiry, longer timed watches and saved timer state.
The line and order checks do not establish Multiplayer formation compatibility.

Separate live UI checks with the actual hungry colonist confirm that a two-hour
undrafted watch and an indefinite drafted watch both remain at elevation 1 and
Watching=true after 400 ticks. A right-click Go here on the drawn platform also
produces the real ladder/watch job. The long idle pause reported at the ladder
was not reproduced before the change; vanilla JobGiver_Wander can select idle
waits there. The new clearance step has native coverage without claiming that
the old delay was a separate tracker failure.

Evidence is retained under ignored `artifacts/tower-orders-20261012/`, including
the 80-assertion manifest, native saves, UI receipts and Player.log. The tested
source-only Release DLL has SHA-256
`bf592d9af7e199b6ebe3da1623560832ac56c7482eac199f6c8e0d790d62800e`
and MVID `7546be74-72b3-4a25-98c0-830ccccd92e3`. The tracked 0.1.0 DLL and the
running Steam installation remain unchanged. The test process is stopped and
its temporary configuration and mod staging are restored/removed.

1. Prototype footprint, all four ladder rotations, real climb/descent, interruption
   and rescue; confirm the pawn remains one spawned native pawn and breachers work.
2. Check elevated sight across a low wall, mountain, other tower and roofed room,
   including sight gained/lost at completed climbs and collapse, with save/load.
3. Check incoming fire, disabled/enabled shooting, melee counters, destruction and
   a native lightning event; then the relevant Zombieland/CE and MP boundaries.
4. Compare a small representative workload with several occupied towers at normal
   and wide zoom. Establish the range cap and defaults before adding more options.

The accepted footprint and combat design is now implemented. Keep optional
balance extras separate from the current acceptance work.

## Historical native ladder access checkpoint

The companion's `totalfog/watchtower_access` stages four solid towers, four
native colonists and a rescuer/medical bed. Climbing and descent each take 120
native game ticks (a prototype duration, not the final balance), with the native
progress bar and direction of travel. Rendering reads job progress. A movement
tween is reset at the start of the ladder phase, so prior walking does not offset
the animation. The ladder's rungs draw behind the climbing pawn; the accepted
shape and the platform's foreground railing remain unchanged.

At the top, pawns remain spawned in native map/thing-grid registrations. They
are not stored in a tower container. A downed occupant remains at the center;
a rescuer uses the same ladder job, temporarily shares the center for pickup,
then carries the victim down using RimWorld's ordinary carry tracker. After
returning to accessible ground, the fixture orders native rescue to a medical
bed and verifies completion. Production must combine that handoff into a single
player order and support the native automatic rescue workflow.

Twenty native checks pass over 1,560 game ticks in public 1.6.4871. This settles
the basic access representation; it does not establish interrupted descents,
blocked exits, save/load, collapse, elevated sight or combat. Exact proof and
earlier rejected attempts are recorded in [VALIDATION.md](VALIDATION.md).

## First-version review adjustments

New construction requires Complex furniture. Ordinary blueprint placement
rejects impassable structures across an existing ladder, and tower placement
rejects an impassable blueprint/frame already on its approach. Forced/modded
obstructions still produce a persistent inspect warning and a waiting report.
Downing ends the waiting job. Critical food/rest, burning or a mental state
can force a jump using the existing fall/drop cleanup when free ground exists.
A completely enclosed tower still needs an obstruction cleared; no escape moves
through solid cells. Downed own-faction lookouts have a retrieval option on the
pawn, and rescue no longer requires a bed before getting them to ground.
Tending/feeding happens after retrieval. Outgoing shots retain target cover.
The review introduced these changes after the broad delivered-pair checks.
Later order/building follow-ups exercise some of them, but fresh safety/rescue
acceptance on the latest source remains open. Earlier exact-byte proofs do not
validate changed emergency paths.
