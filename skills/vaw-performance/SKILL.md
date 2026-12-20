---
name: vaw-performance
description: "Use to measure VRChat avatar cost, propose low-risk optimizations and check desktop or mobile regressions. Not permission to remove content or change build targets."
---

# Measure before trading away detail

Use [preflight](../vaw-preflight/SKILL.md) to scope the audit. For authorized trials, use the [review loop](../vaw-verify/SKILL.md#review-loop): compare the full avatar and vulnerable details in matching motion after each change. Mark unavailable views untested.

Choose the creator's target platform, priority and acceptable visual loss. If they only asked for an audit, deliver candidates, not edits. Use the installed SDK's [performance report](https://creators.vrchat.com/avatars/avatar-performance-ranking-system/) for platform constraints. Rank does not measure frame time.

## Build a baseline

Record the same revision, camera, environment, animation, quality settings and avatar scale. Capture the SDK's triangle, material slot, renderer, bone, texture, component and dynamics counts where available. Separate source inventory from generated output. Distinguish texture memory, download size, build size and measured runtime cost. Mark unsupported estimates unknown. Test default and maximum-cost reachable combinations.

## Rank candidates by risk

- **References:** trace apparently unused textures through material slots, alternate shaders, material swaps and animated properties. Check other consumers. Removing a reference may save nothing if another path still reaches it.
- **Dynamics:** switch off item-exclusive motion with hidden clothing. Check shared roots, colliders and constraints. Report runtime savings separately from SDK rank. Do not merge chains with different settings, permissions or endpoints based on matching names.
- **Textures:** compare a trial platform override to the original at portrait and conversation distance. Watch faces, hair gradients, thin lines, alpha edges and normal maps. Check numerical masks with their intended sampling. Restore the original if detail breaks.
- **Atlases and merges:** group only compatible surface modes, shader features, texture transforms and toggle behavior. Check seams at lower mip levels, independent visibility, sorting, culling, bounds and animation paths. One mesh with many slots is not one draw call.
- **Bones and shapes:** zero weight does not mean unused. Include sockets, physics, constraints, masks, descriptor visemes, face tracking, external inputs and build processors. Two identical deltas can have independent meanings. Keep ambiguous candidates.

## Decide

For each candidate record measured delta, risk, visual comparison, owner and reversal. Keep the smallest change that helps the requested metric. Check on a generated copy and on the target device when possible. A mobile variant needs its own materials, limitations and verification. Never delete the desktop source to meet a mobile target.
