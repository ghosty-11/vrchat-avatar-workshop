# Connect your tools

[Workshop home](../README.md) · [Client example](../examples/mcp.json) · [Manual first project](first-toggle.md)

You can read every guide without installing anything. For live assistance, choose the connections you need. **Do not install two bridges for the same app to solve a connection error.** If the project already has a working bridge, use its own documentation and tools instead.

## Load the skills

Extract the kit beside, not inside, your Unity project. Keep the two folders separate when you make backups. You can rename the extracted kit folder.

```text
Workspace/
  AvatarWorkshop/        README.md, WORKSHOP.md, skills/, tools/
  MyAvatar/              Assets/, Packages/, ProjectSettings/
  PrivateNotes/          brief, test results and recovery copies
```

- **Any assistant that reads files:** give it read access to the kit. Start with [WORKSHOP.md](../WORKSHOP.md). Point it at one skill and one private brief. If it cannot access files, paste the relevant guide with a redacted description. Never assume a chat can see your project.
- **Agent Skills clients:** follow the client's project-local skill instructions. Copy the individual `vaw-…` folders from `skills/`, including their `references/` subfolders, not the outer `skills` folder. Each folder contains one [Agent Skills](https://agentskills.io/specification) entry point. Keep sibling folders together for cross-skill links. Keep the kit nearby for examples and templates.
- **oh-my-pi:** in your workspace, create `.omp/skills/` if needed and copy the individual skill folders there. Start a fresh session in that workspace. Run `omp read skill://vaw-preflight` from the same directory. Check that the returned skill path resolves to the intended copy. Don't replace your entire `.omp` directory.

**Upgrading:** Back up the installed workshop folders outside the discovery path. Compare them with your previous release before replacing any files. Preserve local changes and unrelated skills. Restart the client and confirm that it loads the intended copy. Try “Model a pleated sleeve” (`vaw-garments`), “Build a hairpin from a sketch” (`vaw-props`) and “Attach an existing hairpin prefab” (`vaw-outfits`).

For art direction, try “Make this anime character and satchel feel like a set” (`vaw-anime-design`) and “The cel shadow crosses the eye when the head turns” (`vaw-cel-shading`). The first should propose a design study. The second should isolate light, occlusion and normals. Neither requires installing a new shader.

Ask “Which guide would you use to diagnose a sleeve that clips only at half bend? Don't edit.” Expect a fit-versus-weights check, not an installer or upload. If the client fails to discover the skill, open [the mesh guide](../skills/vaw-mesh/SKILL.md) directly. Skills are instructions, not access controls.

**Check the review path.** Open [verification](../skills/vaw-verify/SKILL.md#review-loop) from a specialist. Test a read-only request and a visual task with no image. Expect findings without edits for the first and an outstanding visual check for the second. If you copied only part of the kit, read missing guides from the extracted copy. Don't skip a required check because a link or tool is unavailable.

## Before connecting an editor

1. Back up the project and any client configuration you intend to change. Check the publishers and package versions. The commands below fetch and run third-party software. Review the upstream source and your organization's policies first.
2. Use a disposable project or document for the first check. Close unrelated files. Local tools can expose object names, paths, prompts, screenshots or textures to the assistant's provider. If you cannot share them, use the manual workflow.
3. Install only the app-side plug-in you need. In the assistant's MCP settings, add its matching **stdio** server from [examples/mcp.json](../examples/mcp.json). Merge selected entries into `mcpServers`, never replace your configuration. For other client formats, copy each command, argument and environment setting into the equivalent fields. Keep prompts for permission enabled. Don't grant remote access or forward ports.
4. Restart the client, then run that app's inspection check. Require the exact target in the response. A green icon, a tool listing or a server version alone doesn't establish a live connection. Check for an already-running operation before retrying any interrupted edit.

The pins are examples, not automatic upgrades. Match the installed app plug-in. Check upstream for changes before using different releases. Setup references checked 2026-12-13.

## Unity and TunaSync

**Use for:** avatar descriptors, generated menus, controller diagnostics and Play Mode. This setup follows the [Windows installation guide](https://github.com/TunaSync-Studio/UnityMCP-VCC/blob/HEAD/docs/INSTALL.md). On unsupported systems use the Unity Inspector and the [optional report](review.md).

1. Follow [VRChat's Unity version guidance](https://creators.vrchat.com/sdk/upgrade/current-unity-version/). Create an **Avatars** project through [VRChat Creator Companion](https://vcc.docs.vrchat.com/) or [ALCOM](https://vrc-get.anatawa12.com/alcom/). For an existing avatar, keep its package pins. Confirm `com.vrchat.avatars` in its package list. This kit is not a Worlds template.
2. With the target project closed, add the [TunaSync package listing](https://tunasync-studio.github.io/UnityMCP-VCC/vpm/index.json) in the manager's repository settings. In **Manage Project**, install **TunaSync Unity MCP** for this project only. Review any proposed dependency changes before accepting. If an unrelated package would change, stop and resolve that separately.
3. Install [Node.js](https://nodejs.org/en/download) (20.19 or newer per the [TunaSync quick start](https://github.com/TunaSync-Studio/UnityMCP-VCC)). Register the `tunasync` client entry. This example uses `npx` with arguments `-y` and `tunasync-unity-mcp@2.6.10`. Change the example version to match your Unity package. If the client cannot spawn a Windows command shim, use its documented Windows launcher option.
4. Open the project from the manager. Wait for imports and compilation. Review the project-specific consent prompt yourself. Check **Tools → TunaSync Unity MCP → Creator Console**. Do not enable automatic consent or upload actions.
5. Ask for `unity_health_check` without wake, then `get_editor_state` with the full project selector and summary and selection sections. Compare project, scene, selected object and play state with Unity. With multiple editors, supply that selector on **every** call. If nothing connects, check compilation, consent and client/server versions. Don't modify an avatar to fix a bridge.

Optional: for the example version, run a local diagnostic. This does not substitute for the live check.

```sh
npx -y tunasync-unity-mcp@2.6.10 doctor
```

## Blender and MCP for Blender

**Use for:** custom geometry, weights, UVs, shape keys, [chibi character creation](../skills/vaw-chibi-character/SKILL.md), [anime hair](../skills/vaw-anime-hair/SKILL.md), [humanoid animation topology](../skills/vaw-humanoid-topology/SKILL.md) and [structured mesh optimization](../skills/vaw-mesh-optimize/SKILL.md). This recipe targets the [community MCP for Blender](https://github.com/ahujasid/mcp-for-blender), not a different server with a similar name. If your installation uses [Blender Lab's tools](https://projects.blender.org/lab/blender_mcp/raw/branch/main/readme_tools.rst), use `get_blendfile_summary_datablocks` there instead of installing another add-on.

1. Install Blender and [uv](https://docs.astral.sh/uv/getting-started/installation/). Confirm `uvx --version` works in a new terminal. Close Blender. List the potential destinations and confirm the intended version before installing.

   ```sh
   uvx mcp-for-blender@2.5.2 addon-paths
   ```

2. Install only the add-on. The broader `setup` command can also change client settings.

   ```sh
   uvx mcp-for-blender@2.5.2 install-addon
   ```

3. In Blender, open **Edit → Preferences → Add-ons**, search for **MCP for Blender** and enable it. In the 3D Viewport press **N**. In the add-on tab, check the connection and use **Start MCP Server** if it isn't already running. The default local port is `9876`.
4. Register the `blender` entry. The example disables [telemetry](https://github.com/ahujasid/mcp-for-blender#telemetry-control) and enables script checks. These are not a sandbox. Keep extra asset and generation services disabled unless you choose otherwise.
5. In a scratch file rename the cube `MarkerCube`. Ask for `get_scene_info` and confirm that exact name. If absent, compare the add-on and client ports and check which Blender instance owns the connection. Do not send Python to an unidentified scene.

## GIMP and GIMP MCP

**Use for:** layered recolors, alpha masks, trim, seam repair and [chibi character textures](../skills/vaw-chibi-character/SKILL.md). This recipe uses [GIMP MCP](https://github.com/gimp-mcp/gimp-mcp), which packages the plug-in and server together.

1. Install [GIMP 3.2 or newer](https://www.gimp.org/downloads/) and [uv](https://docs.astral.sh/uv/getting-started/installation/). Launch GIMP once, then quit. Preview the plug-in destination.

   ```sh
   uvx gimp-mcp-plugin@0.11.0 install-plugin --dry-run
   ```

2. Compare that destination with **Edit → Preferences → Folders → Plug-ins**. If multiple profiles exist, follow the upstream `--gimp-dir` instructions. Install into the correct profile.

   ```sh
   uvx gimp-mcp-plugin@0.11.0 install-plugin
   ```

3. Restart GIMP. Create a blank 128 × 128 image with a layer named `Swatch`. Choose **Tools → MCP → Start MCP Server**. Leave automatic startup off. The default local port is `9877`, distinct from Blender.
4. Register the `gimp` entry. Ask for `check_server`, then have the assistant report the open image dimensions and layer names. Confirm `128 × 128` and `Swatch`. Only use `get_state_snapshot` on content you may share. If the menu is missing after an upgrade, check the active profile again.
5. Save layered edits as a private XCF. Export a separate texture for Unity. Compare its alpha with the source before changing material assignments.

## Codex for texture generation

Use [Codex CLI](https://github.com/openai/codex) as an optional image source for both avatars and worlds. Its [built-in image tool](https://github.com/openai/codex/blob/main/codex-rs/skills/src/assets/samples/imagegen/SKILL.md) can generate a swatch from text or edit an approved reference. It is not an MCP server. You can also start with an image you made yourself.

### Set up and check access

1. If you already have Codex, skip installation. Otherwise, install it with npm from [Node.js](https://nodejs.org/en/download) or use the installation options in the Codex CLI guide.

   ```sh
   npm install -g @openai/codex
   ```

2. In an empty scratch folder outside your projects, run the following command and choose **Sign in with ChatGPT**. Complete sign-in yourself.

   ```sh
   codex login
   ```

3. Check the [sign-in method](https://developers.openai.com/codex/auth). For this workflow, expect `Logged in using ChatGPT`. If it reports API-key authentication, stop before generating.

   ```sh
   codex login status
   ```

4. Start an interactive session in the scratch folder. Check your plan and available usage before requesting an image. Sign-in alone does not prove image access. The built-in route doesn't require an API key. If the tool is unavailable, authentication fails or you hit a limit, stop rather than switching to a separately billed API.

   ```sh
   codex
   ```

### Try one swatch on two surfaces

Start with text alone. Don't attach purchased texture sheets, private UV layouts or project screenshots unless you have permission to send them to the provider. Keep editor bridges disconnected for this test.

> Use the built-in image_gen tool once. Generate a square, tileable navy twill base-color swatch with a fine diagonal weave. Fill the image edge to edge. Use even lighting with no folds, shadows, highlights, labels or borders. Give me the output path. If the tool is unavailable, stop. Do not call a paid API or edit my project.

Open the result and check its actual dimensions and format. Keep the original and export an approved copy as a PNG. A description or a successful command without a usable image is not a pass.

- **Avatar jacket:** In GIMP, clip the weave to a copy of the garment’s color layer. Preserve the original alpha and packed masks. In Blender, check the weave direction across UV seams and a bent elbow. In Unity, compare the [material at several distances](../skills/vaw-surfaces/SKILL.md).
- **World sofa:** Arrange four copies in a 2 × 2 grid. Repair visible joins in GIMP before importing. In Unity, use Repeat wrapping on a test material and adjust the tiling to match the scale of the upholstery. Check for obvious repeats from across the room.

Treat the swatch as color, not a finished normal, roughness or occlusion map. Keep those data maps separate. If another assistant manages the workflow, give it only the approved export, not your Codex credentials or session files.

## Disconnect or remove

Stop the app-side server with its own controls or close the scratch app. Disable TunaSync in its Creator Console. Remove only the client entries and copied skill folders you added. If removing a Unity package, use the original manager on a closed project and review the proposed changes. Removing the client entry alone does not remove a plug-in or change earlier file edits.
