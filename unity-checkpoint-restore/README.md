# Restore the Last Checkpoint After a Unity Scene Reload

Keep the last checkpoint's ID in a static field, reload the scene, and move the player marker back to that checkpoint.

## Files

- `CheckpointRestore.unity`: a finished scene with every object placed and connected
- `Checkpoint.cs`: stores one ID on a checkpoint object
- `SessionCheckpointDemo.cs`: remembers the last ID, reloads the scene, and places the player
- `.meta` files: keep the scripts connected to the scene, so copy them too

`Checkpoint.cs` is the same script as in [unity-checkpoint-id](../unity-checkpoint-id/). If your project already has it, don't copy it again, because two classes with the same name cause a compile error.

If you want to open the finished scene, use a project that doesn't have `Checkpoint.cs` yet. The scene is connected to the copy in this folder.

## Open the Finished Scene

1. Create a Unity 6 project with the **Universal 3D** template. The scene uses the Universal Render Pipeline.
2. Copy this whole folder into `Assets`, including the `.meta` files.
3. Open `CheckpointRestore`, press Play, and select `CheckpointManager`.
4. Right-click the title of the Session Checkpoint Demo component and choose **Reach B and Reload**.

## Build It Yourself

1. Copy the two scripts into the `Assets` folder of a Unity 6 project.
2. Create four empty objects and one cube:

   | Object | Type | Position X, Y, Z |
   | --- | --- | --- |
   | `Checkpoint_A` | Empty | 0, 0, 0 |
   | `Checkpoint_B` | Empty | 5, 0, 0 |
   | `DefaultSpawn` | Empty | -3, 0, 0 |
   | `CheckpointManager` | Empty | 0, 0, 0 |
   | `PlayerMarker` | Cube | 0, 0, 0 |

3. Choose **File > Save As...** and save the scene as `CheckpointRestore`. In a new project, Ctrl+S saves over `SampleScene` without asking for a name.
4. Add `Checkpoint` to both checkpoints. Set their IDs to `level01_entrance` for A and `level01_boss_gate` for B.
5. Add `SessionCheckpointDemo` to `CheckpointManager`. Drag `PlayerMarker` into **Player** and `DefaultSpawn` into **Default Spawn**.
6. Set the size of **Checkpoints** to 2. Drag `Checkpoint_A` into Element 0 and `Checkpoint_B` into Element 1, then save the scene.
7. Press Play and select `CheckpointManager`. Right-click the component title and choose **Reach B and Reload**.

## Expected Result

The Console should show these lines:

```text
Player placed at DefaultSpawn, X = -3
Player placed at Checkpoint_B, X = 5
```

Stop and press Play again. The player should start at `DefaultSpawn`, because `ResetSession` clears the old ID.

Unity 6000.7 may show two yellow warnings about the static `lastId` field. They don't affect this sample.

## Scope

- The ID lasts for one play session. This sample does not save it to a file.
- **Reach B and Reload** is an Inspector menu that stands in for reaching a checkpoint. There is no arrival detection.
- Only a cube was tested, not a `CharacterController` or `Rigidbody`.
- The scene was tested in Unity 6000.7.1f1 only. Older versions may not open it, but you can still build it yourself with the steps above.
- Before you build a game, add `CheckpointRestore` to the Scene List and clear `SampleScene`, or the game starts there.
