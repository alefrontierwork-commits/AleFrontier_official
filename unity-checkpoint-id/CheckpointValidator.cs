using System;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointValidator : MonoBehaviour
{
    [SerializeField] private Checkpoint[] checkpoints;

    private void Awake()
    {
        if (checkpoints == null || checkpoints.Length == 0)
        {
            Debug.LogError("No checkpoints assigned.", this);
            return;
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        bool valid = true;

        for (int i = 0; i < checkpoints.Length; i++)
        {
            Checkpoint cp = checkpoints[i];

            if (cp == null)
            {
                Debug.LogError($"Element {i} is not assigned.", this);
                valid = false;
            }
            else if (string.IsNullOrWhiteSpace(cp.Id))
            {
                Debug.LogError($"Empty checkpoint ID on {cp.name}.", cp);
                valid = false;
            }
            else if (cp.Id != cp.Id.Trim())
            {
                Debug.LogError($"Extra spaces in the ID on {cp.name}.", cp);
                valid = false;
            }
            else if (!ids.Add(cp.Id))
            {
                Debug.LogError($"Duplicate checkpoint ID \"{cp.Id}\" on {cp.name}.", cp);
                valid = false;
            }
        }

        if (valid)
        {
            Debug.Log($"Checkpoint IDs valid: {ids.Count}");
        }
    }
}
