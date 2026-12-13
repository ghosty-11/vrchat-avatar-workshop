# Worked example: a lantern that keeps moving

This is a fictional example, not a test result from a real project. The rig has no humanoid mapping. A lantern hangs from a socket on a rolling robot. It swings after the wearer hides it. Another effect uses the same collision surface.

## Brief

**Goal:** hide the lantern, stop only its chain and restore it on demand. The wheel animation and antenna must keep working. The character starts with the lantern hidden. Only a disposable instance and its private accessory controller are in scope.

**Observation:** the mesh disappears. The chain is a sibling, not a child of the disabled mesh. The collider is referenced by both chains. **Counterexample:** if both chains stop together, the switch probably owns too much.

| Control | Off | On | Owner |
| --- | --- | --- | --- |
| Accessory renderer | Hidden | Visible | Lantern switch |
| Lantern chain simulation | Disabled | Enabled | Lantern switch |
| Antenna simulation | Enabled | Enabled | Existing antenna system |
| Shared collider | Available | Available | Chassis |

## Proposed edit

Use the existing accessory switch. Add a binding for the lantern's dedicated physics component in **both** states. Do not disable the parent socket or shared collider. If the builder remaps the chain, follow the generated references rather than guessing a path. If turning simulation off leaves the lantern frozen askew when shown again, inspect reset behavior before changing any forces.

## Example review notes

| Check | Example outcome | Evidence to collect |
| --- | --- | --- |
| Cold start | Pass | Renderer and dedicated simulation both off |
| Roll, show, hide during swing, show again | Pass | Antenna keeps moving; lantern settles after reactivation |
| Reset | Pass | Hidden without a manual second click |
| Observer sees the same state | Not run | Requires a consenting second client |
| Mobile build | Not applicable | This example requests one desktop variant |

**Decision:** local review can proceed. Do not claim remote parity. To roll back, restore the previous controller assignment on the duplicate and verify the antenna again. Removing the shared collider would not be a valid rollback.
