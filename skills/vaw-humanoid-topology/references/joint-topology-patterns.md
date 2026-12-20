# Humanoid Animation & Rigging Topology Patterns

Technical reference for [vaw-humanoid-topology](../SKILL.md). Every pattern below targets real-time Linear Blend Skinning (LBS) in Unity/VRChat (`<= 4` bone weights per vertex) without relying on heavy corrective blendshapes to hide broken edge flow.

The loop counts, clearances and poses here are workshop targets, not SDK requirements. For the design reasoning, see [Blender Studio on motion and articulation](https://studio.blender.org/blog/live-retopology-at-bcon22/) and Topology Guides on [bends](https://topologyguides.com/modeling-for-animation) and [hands](https://topologyguides.com/human-hand). Check the actual [Unity skinning limits](https://docs.unity3d.com/2022.3/Documentation/Manual/class-SkinnedMeshRenderer.html) on the imported avatar.

## 1. Joint-by-Joint Structural Targets

| Zone | Primary motion | Required edge flow | Radial / loop minimums | Forbidden defects |
| --- | --- | --- | --- | --- |
| **Shoulder & Armpit** | 3-axis ball-and-socket (`140°` raise, forward reach, arm drop) | Continuous chest -> deltoid -> scapula concentric wrap loops + U-shaped armpit gusset (`>= 3` compression loops) | `10–14` radial arm-root segments; `>= 3` concentric shoulder-cap rings | Vertical torso grid slamming perpendicularly into arm cylinder; 5-poles sitting inside armpit crease |
| **Elbow** | Hinge flex (`0°–135°`) | `>= 3` concentric hinge loops centered on pivot; outer olecranon diamond/fan expansion; tighter inner-crease spacing | `8–12` radial limb segments; `>= 3` bend loops across hinge | Single edge loop at bend (volume collapse); 5-pole or triangle on inner elbow crease |
| **Forearm & Wrist** | `±90°` pronation/supination twist + `±60°` wrist flex | Evenly spaced longitudinal twist rings along forearm; clean radial wrist collar perpendicular to arm axis | `2–3` forearm twist rings; `8–12` radial wrist segments | Uneven course spacing jump at wrist (causes geometric wrinkle/pinch); poles on wrist collar |
| **Hand & Fingers** | Fist curl (`90°–100°` per phalanx), point, peace, thumbs-up | Radial thumb-web (`thenar`) fan loop; `2–3` loops centered on each knuckle (MCP/PIP/DIP) with outer knuckle diamond/fan & tight palmar crease | `6–8` radial segments per finger; `>= 2–3` loops per knuckle joint | Flat boxy 4-sided fingers; poles on dorsal knuckle apex or palmar crease (tuck poles on lateral finger sides) |
| **Spine & Waist** | Forward/side lean (`±45°`) + axial twist (`±45°`) | Horizontal parallel loops encircling ribcage and waist with clean vertical mirror centerline | `3–5` evenly spaced rings across `Hips` -> `Spine` -> `Chest`; `16–24` radial torso segments | Diagonal spiral loops across waist (candy-wrapper distortion on twist) |
| **Hips, Pelvis & Groin** | `90°` sit, crouch, high kick, FBT leg swing | Diagonal "underwear/briefs" pelvic loops sweeping from sacrum around outer hip trochanter into front groin crease + gluteal fold loops | `12–16` radial upper-thigh segments; `>= 3` diagonal pelvic-crease loops | Straight horizontal belly rings colliding directly into vertical leg cylinders (causes severe hip/groin cave-in when seated) |
| **Knee** | Hinge flex (`0°–135°`) | `>= 3` concentric hinge loops centered on knee axis; front patella diamond/fan expansion; tighter popliteal (back-of-knee) compression spacing | `8–12` radial leg segments; `>= 3` bend loops across knee | Single-loop hinge; pole inside back-of-knee crease |
| **Ankle & Foot** | Plantar/dorsiflexion (`±40°`) + toe bend | `>= 3` angled ankle-hinge loops wrapping over instep and heel; `2–3` loops across toe-ball hinge if barefoot/soft shoe | `8–12` radial ankle segments | Sharp pinch across front instep; flat un-looped ankle cylinder |
| **Neck** | Pitch/yaw/roll (`±45°`) | Even radial loops concentric around neck cylinder; weld head and body into one continuous mesh (`Face` + `Body` slots) when targeting Unity `Legacy Blend Shape Normals` (`0.00°` mismatch), or coincident seam (`0.000 mm`) + matched split normals (`<= 0.1°`) only when imported custom normals stay preserved | `16–24` radial neck segments; `>= 3` vertical stem courses | Pinched oval neck rim; open separate head-neck boundary under `Legacy Blend Shape Normals`; unmatched split normals across head/body seam |
| **Face (Eyes & Mouth)** | Blinks, `>.<` scrunch, 15 VRChat visemes, expressions | Concentric orbital loops around eyelid margins; concentric nasolabial & mouth loops; rigid non-deforming iris/sclera islands | `>= 3–5` concentric orbital rings; `>= 3–5` mouth rings | Star poles on eyelid crease or lip corners; iris vertices moving during blink |

## 2. Pole Placement Discipline

- **Standard quad vertex:** valence `4` (4 edges meet). Smoothly transmits tension and bends without artifacts.
- **N-pole (valence `3`):** appears at corners and loop terminations. Safe on flat or low-bend planes; avoid on sharp silhouette curves.
- **E-pole (valence `5`):** appears wherever two edge-loop systems meet (e.g., shoulder-to-chest transition, hip-to-pelvis transition, cheek-to-orbit transition). **Always place E-poles one or more rings OUTSIDE the bending crease** on a stable muscle/bone plate (deltoid cap, scapula, outer hip trochanter, cheekbone, lateral side of finger).
- **6+-valent poles (stars):** **Forbidden** on any deforming humanoid body or clothing surface (except closed static sphere poles on rigid eye lenses or hidden interior caps).

## 3. Layered Clothing & Dynamic Chain Loop Matching

VRChat avatars fail most visibly where clothing interacts with animated skin:

1. **Sleeve-to-Arm Phase Matching:** Place matching concentric bend loops on sleeves directly opposite the `UpperArm` cuff boundary and the `LowerArm` (elbow) pivot. Keep `>= 0.8–1.5 mm` rest clearance at fitted cuffs so slight LBS chord-shortening never exposes skin through cloth.
2. **Bodice/Coat-to-Torso Alignment:** Align horizontal waist and ribcage loops on fitted bodices, collars, and overcoats to the same Z heights as `Spine` and `Chest` body loops so axial twist and forward lean move both surfaces identically.
3. **Skirt/Apron-to-Hip Alignment:** Give fitted waistbands `>= 2` clean rings matching the upper `Hips` band, transitioning smoothly below the hip line into evenly spaced vertical pleats/flares (`8–12` circumferential segments per PhysBone skirt sector) so seated skirt-drape shape keys and leg colliders deform smoothly without sharp polygonal creases.
4. **Socks/Leg Warmers & Footwear:** Align upper sock cuffs and ankle bends to the `LowerLeg` and `Foot` joint heights. Keep platform shoe soles flat and rigid (`Z = 0.000 m`) with clean toe-ball loops only where bending is intended.
5. **PhysBone Chains (Hair, Tail, Ears, Coat-Tails, Bow Streamers):** Distribute longitudinal rings evenly along the bone chain (`2–3` rings per PhysBone segment minimum) so dynamic spring bends stay silky-curved instead of kinking at bone pivots.

## 4. Quantitative Pre-Rig Audit & Stress-Test Suite

Run all checks on a freshly reopened Blender file before approving topology for final rigging:

### A. Static BMesh & Pole Metrics
- `0` non-manifold vertices, `0` non-manifold edges, `0` winding errors, `0` degenerate polygons (`< 1e-9 m²`), `0` within-shell self-intersections (e.g., via `BVHTree.overlap`).
- `>= 92%` quads across primary deforming meshes; `0` valence `>= 6` poles on deforming skin/cloth exteriors.
- Count of valence-5 poles inside each joint's primary crease band (`Elbow`, `Knee`, `Armpit`, `Groin`, `Wrist`, `Knuckle`) — target **`0`** poles directly on crease lines.
- Edge-ring count per joint hinge: `>= 3` on `Elbow`, `Knee`, `Shoulder/Armpit`, `Hip/Groin`, `Ankle`, `Neck`, `Wrist/Forearm`, and `>= 2–3` per finger knuckle.

### B. Disposable Test-Rig Deformation Check (Visual + Geometric)
Bind a temporary test armature on a disposable copy using standard smooth weights (`<= 4` bone influences/vertex, normalized) and inspect renders + self-crossing checks at:
1. **Overhead Reach (`140°` upper-arm raise + `25°` shoulder/clavicle lift):** Verify smooth anime shoulder slope, zero armpit implosion, and clean sleeve cuff follow-through.
2. **Elbow Flex (`130°`) + Forearm Twist (`90°`):** Verify rounded outer elbow silhouette, smooth inner fold, zero forearm/wrist candy-wrapper narrowing.
3. **Hand Gestures (`90°` fist curl + open spread):** Verify clean knuckle bends, zero palm-web tearing or flat-cardboard fingers.
4. **Seated Pose (`90°` hip flex + `95°` knee flex, plus seated skirt-drape shape keys / skirt lift):** Verify clean pelvic groin fold (zero hip cave-in), rounded kneecap, zero thigh-through-skirt or thigh-through-shorts clipping.
5. **Twist & Lean (`40°` spine/chest twist + `35°` neck yaw/pitch):** Verify invisible neck seam (`0.000 mm` gap), smooth midriff/coat follow, zero collar clipping.

### C. Preservation Gates
- Total triangles within target budget (e.g., `<= 70,000` for VRChat Desktop Medium).
- Bidirectional BVH deviation against the locked beauty master within budget (`<= 0.15 mm` median, `<= 0.60 mm` P95).
- `0` UV overlaps across unique atlases; UV aspect stretch preserved (`<= 1.25` on patterned cloth); all packed textures byte-identical.
- All shape keys (`Basis`, visemes, blinks, expressions, garment drapes) intact and crossing-free across full sweep samples.
