# Make a reversible accessory toggle

**Result:** a small cube appears when you switch on **Marker** and disappears when you switch it off. Start on a disposable avatar copy with a working descriptor. The example uses Unity's Animation and Animator windows and the Avatars SDK. No assistant, Blender, bridge or store asset required.

## Keep the trial private

If you have no test avatar, start with the Avatars SDK samples in Unity or follow [VRChat's avatar guide](https://creators.vrchat.com/avatars/creating-your-first-avatar/). Test locally. Never publish someone else's example or reuse their upload identity.

Duplicate the scene or prefab variant. Keep one test root active. A duplicated scene **still references the same assets**. Use a new folder for the controller, clips, menu and parameters. If a builder already supplies the target control, don't add a second one. Use the [Modular Avatar toggle tutorial](https://modular-avatar.nadena.dev/docs/tutorials/object_toggle) or the installed builder's equivalent and skip to the tests.

## Define the switch

| Condition | `Gear/Marker` | Cube active | Expected state |
| --- | --- | --- | --- |
| New session or reset | False | No | Hidden |
| Choose Marker | True | Yes | Shown |
| Choose Marker again | False | No | Hidden |

This is a root-relative test, not a wearable attachment. You can later parent a real prop to a verified socket, but create the clips **after** choosing the final parent.

1. On the test root create a cube named `Marker`. Scale it down and place it in view beside the avatar, not inside it. Remove the cube's default Box Collider. Prevent name collisions with siblings.
2. In the descriptor inspect **Playable Layers → FX**. If the project already uses a custom FX controller, duplicate it and assign the copy on the test avatar. Keep the existing layers. For the SDK default, start from a duplicate of the SDK's example FX controller where appropriate, not a blank controller that silently removes defaults. If other layers need changes, return to the start and choose a simpler sample.
3. In the private controller, add a Bool parameter named `Gear/Marker` with default false. Add a dedicated override layer with weight 1. Match the surrounding Write Defaults convention. Don't convert the whole controller.
4. Create two Animation Clips, `Hidden` and `Shown`. Bind them **relative to the descriptor root**, not relative to the cube. One way is to duplicate the test root as a temporary authoring rig and assign the private controller to its Animator for recording only. In the Animation window choose the root, create or select each clip and key **Marker → Game Object → Is Active**. Set constant keys at frames 0 and 1, false in Hidden and true in Shown. If recording adds extra states to a different layer, remove only those new states. Exit recording and discard the authoring rig. Do not leave an extra Animator on the avatar.
5. In your new layer put the clips on two states. Make **Hidden** the default. Add **Hidden → Shown** when `Gear/Marker` is true and the reverse transition when false. For both, turn off **Has Exit Time** and set transition duration to zero. Set the cube inactive on the actual test copy.
6. In **Expressions**, create private copies of any assigned menu and parameters, or create the assets using [VRChat's menu guide](https://creators.vrchat.com/avatars/expression-menu-and-controls/). Preserve existing entries. Add `Gear/Marker` as a Bool, default false, **Saved** off. Enable **Synced** if observers should see the switch. Add a **Toggle** named **Marker** using this parameter and value 1 on a page with space. If you edit a shared submenu, duplicate that submenu too and reconnect it. Confirm the avatar uses the new assets.

## Try to break it

- Inspect the active test copy. Both clips should bind to `Marker`, not the avatar root. Toggle on, off, on, then reset. Try switching while walking and using a hand gesture. The rest of the avatar should not change.
- Use your project's avatar emulator or the SDK's local **Build & Test** with the creator's permission. Unity Play Mode by itself is not a VRChat menu simulator. Check the cold start separately from a session with saved controls.
- If the menu changes but the cube doesn't, inspect the processed FX layer weight, parameter spelling and binding path. If it only turns on, inspect the reverse condition and the explicit off key. If another avatar changes, stop and restore the shared asset.
- **Rollback:** revert the test instance or reopen the untouched scene. Confirm the previous controller, menu and parameters are assigned. Keep any shared resources. Remove only trial files you created and no longer reference.

For a wearable prop with physics, use the [lantern example](../examples/lantern.md) before extending this switch.

![A jacket, its articulated cord and the switch linking visibility and motion](../art/workshop.svg)
