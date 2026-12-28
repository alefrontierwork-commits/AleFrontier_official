# Unique Checkpoint IDs in a Unity Scene

Give each checkpoint a fixed ID and catch missing or duplicate IDs when Play mode starts.

## Files

- `Checkpoint.cs`: stores one ID on a checkpoint object
- `CheckpointValidator.cs`: checks every checkpoint in its list

## How to Use

1. Copy both scripts into the `Assets` folder of a Unity 6 project.
2. Create two empty objects named `Checkpoint_A` and `Checkpoint_B`, and add the `Checkpoint` component to each.
3. Set their IDs to `level01_entrance` and `level01_boss_gate`.
4. Create an empty object named `Validator`, add `CheckpointValidator`, and drag both checkpoints into its list.
5. Press Play.

The Console should show `Checkpoint IDs valid: 2`.

![Unity Console showing Checkpoint IDs valid: 2](images/step5-console-valid.png)

If two checkpoints share an ID, the Console shows an error instead.

![Unity Console showing a duplicate checkpoint ID error on Checkpoint_B](images/step6-duplicate-error.png)

## Scope

This sample covers IDs and validation only. It does not save to a file or move the player. The validator checks only the objects in its list.
