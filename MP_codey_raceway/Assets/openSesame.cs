using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class openSesame : MonoBehaviour
{
    public checkpointCounter checkpoointTracker;
    void Update()
    {
        if (checkpoointTracker.triggeredCheckpoints == checkpoointTracker.numberOfCheckpoints)
        {
            Destroy(gameObject);
        }
    }
}
