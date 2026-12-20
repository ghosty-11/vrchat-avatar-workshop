---
name: vaw-controls
description: "Use for VRChat menus, toggles, props, animation conflicts, reset paths and synced parameters. Not for mesh fitting or face tracking calibration."
---

# Follow a control from input to visible state

Run [preflight](../vaw-preflight/SKILL.md) before edits. Use the [review loop](../vaw-verify/SKILL.md#review-loop): watch the whole avatar and the affected item through interruption and reset after every fix. A parameter trace alone cannot pass the visual check.

Work on one confirmed avatar and a reversible copy. Draw the complete path:

```text
menu control → expression parameter → animator parameter → condition or blend tree
→ state and clip → relative transform path → component → property
```

Record every name and value after processing as well as before. Look for prefixing, compression, remapped paths, duplicate drivers and masks. Some controls are created only at build time. Do not repair a generated controller directly.

## Design the switch

1. Name one owner. Use the project's existing builder or native animator. For native avatars, check [Playable Layers](https://creators.vrchat.com/avatars/playable-layers/): humanoid and generic rigs do not have the same slots. Use FX for object visibility, shader properties and facial shape animation. Do not put a humanoid hand pose into an unrestricted FX layer.
2. Write a truth table including the reset value. Match the menu value, expression default, animator default, initial state and authored object. Decide persistence and remote visibility separately. A stored value can mask a correct default. Do not declare built-in inputs as custom parameters.
3. For a two-state switch, key the owned property in **both** clips. Use complementary conditions and no exit time for a direct switch. Preserve deliberate timing for fades. Inspect nested state machines, transitions, masks, Write Defaults and other writers before changing any convention.
4. Couple dedicated physics and effects to visibility. With a dissolve, keep the renderer active while the shader animates. Switch it off only after fade-out, and restore it before fade-in. Test reversal partway through. Preserve shared components.
5. Keep related actions near each other. Example order: **Outfits → Accessories → Expressions → Motion → Settings**. Omit empty pages. [Menus](https://creators.vrchat.com/avatars/expression-menu-and-controls/) support up to eight controls per page. Check puppet axes as well as the optional main parameter.

## Check the generated result

Inspect the SDK's reported parameter cost, including advanced bit settings where available. Across platforms compare the resulting synced layout, types and encodings. Matching display labels are not enough.

Test cold start, off → on → off, repeated on, fast reversal, saved reload, reset, interrupted action, walking and gestures. For mutually dependent switches, test each input order and verify the menu indicator as well as the object. If a hidden item leaves a hand curled or a sound playing, trace the return path rather than adding a second competing reset.
