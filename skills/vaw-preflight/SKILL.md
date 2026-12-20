---
name: vaw-preflight
description: "Use before VRChat avatar work to confirm the project, descriptor, edit scope and backup. Handles new bases and multi-avatar scenes, not world creation or uploads."
---

# Identify the avatar before you edit

Start read-only. Ask what the user wants changed and what must remain identical. If the task is inspection, stop after the inventory. No application, plug-in or assistant is mandatory for this procedure.

For original artwork, confirm the [style brief](../vaw-anime-design/SKILL.md) before modeling. For a repair, record the existing look as a protected behavior. A concept study does not require opening an avatar project.

## Locate the target

1. In Unity, record the active project, scene, unsaved state, selected object and platform. With a bridge, request a read-only project summary first and pass an explicit project selector every time. Stop if target identity changes or import, compilation, building or publishing is in progress.
2. Locate the avatar descriptor on the intended root. Check inactive siblings, alternate platform versions, prefab stages and generated previews. Match hierarchy path **and** source identity. A name match alone is insufficient. If two instances qualify, ask the creator to select one.
3. For a new base, use a separate Avatars project and follow the creator's dependency order. Check [the supported Unity version](https://creators.vrchat.com/sdk/upgrade/current-unity-version/) and [VRChat project setup](https://creators.vrchat.com/avatars/creating-your-first-avatar/). For an existing project, record versions. Don't upgrade to make an unrelated edit.
4. Check whether the rig is humanoid, generic or custom. Identify real attachment transforms and animation paths. Do not invent a head or spine mapping, rename bones or convert the rig to fit a recipe.

## Draw the ownership boundary

Record the renderer, shared mesh, materials, texture importers, rig, active and inactive behaviors, controllers, expression assets and any build processors involved. Follow references to other avatars and prefabs. A duplicated GameObject can still share every asset. For a shared resource, prefer a private copy and change only the requested assignment.

Check what the asset license allows before editing, sharing screenshots or passing files to a service. Keep the source, dependencies, metadata and working notes private. Do not paste raw logs into an issue.

## Define the trial

Make a restorable checkpoint including Unity metadata and unsaved work the creator wants kept. Record its location privately. Capture one failing condition and a control case that works. Describe the minimum edit, rollback and how to recognize success. Get approval for the scope before acting.

Return the confirmed target, dependencies, authorized files, protected behaviors, comparison cases and missing evidence. If the source is generated, find its authoring component before proposing a change. Leave account identity and publishing to the creator.
