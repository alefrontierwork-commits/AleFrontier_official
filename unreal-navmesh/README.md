# Find a Broken NPC Patrol Route with NavMesh

Open or build a small test level, cut a patrol route with a wall, and see the break in the viewport. No code is needed.

## Files

- `NavMeshTest.uproject`: a minimal Unreal Engine 5.9 project that opens the level
- `Content/NavTest.umap`: the finished level in its normal state, with no obstacle
- `Config/DefaultEngine.ini`: the startup level and rendering settings

## How to Use

1. Download this repository and open `NavMeshTest.uproject` in Unreal Engine 5.9. Older versions can't open the level.
2. Click the viewport and press P to show the NavMesh in green.
3. Add a cube with the small cube values below and check the routes.
4. Change the cube to the wall values and check again.
5. Delete the wall. The green area becomes one again.

## Level Values

To build the level yourself, start from a Basic level and use these values.

| Object | Location (X, Y, Z) | Scale (X, Y, Z) |
| --- | --- | --- |
| Nav Mesh Bounds Volume | 0, 0, 100 | 15, 15, 3 |
| Patrol_A (Target Point) | -600, 0, 20 | 1, 1, 1 |
| Patrol_B (Target Point) | 600, 0, 20 | 1, 1, 1 |
| Patrol_C (Target Point) | 600, 600, 20 | 1, 1, 1 |
| Small cube | 0, 0, 50 | 1, 1, 1 |
| Wall (the same cube) | 0, 0, 100 | 1, 32, 2 |

The cube is not in the saved level. You add it in step 3.

## Expected Result

| Route | No obstacle | Small cube | Wall | Wall deleted |
| --- | --- | --- | --- | --- |
| A to B | Connected | Connected | Cut | Connected |
| B to C | Connected | Connected | Connected | Connected |
| C to A | Connected | Connected | Cut | Connected |

## Scope

This sample checks the NavMesh only. It does not move an NPC.
