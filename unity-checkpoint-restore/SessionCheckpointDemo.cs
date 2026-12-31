using UnityEngine;
using UnityEngine.SceneManagement;

public class SessionCheckpointDemo : MonoBehaviour
{
    private static string lastId;

    [SerializeField] private Transform player;
    [SerializeField] private Transform defaultSpawn;
    [SerializeField] private Checkpoint[] checkpoints;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        lastId = null;
    }

    private void Start()
    {
        Transform target = FindTarget();
        player.SetPositionAndRotation(target.position, target.rotation);
        Debug.Log($"Player placed at {target.name}, X = {target.position.x}");
    }

    private Transform FindTarget()
    {
        if (string.IsNullOrEmpty(lastId))
        {
            return defaultSpawn;
        }

        foreach (Checkpoint cp in checkpoints)
        {
            if (cp != null && cp.Id == lastId)
            {
                return cp.transform;
            }
        }

        Debug.LogWarning($"No checkpoint has the ID \"{lastId}\".", this);
        return defaultSpawn;
    }

    [ContextMenu("Reach B and Reload")]
    private void ReachBAndReload()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Press Play first.", this);
            return;
        }

        if (checkpoints.Length < 2 || checkpoints[1] == null)
        {
            Debug.LogError("Assign Checkpoint_B to Element 1.", this);
            return;
        }

        lastId = checkpoints[1].Id;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
