using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Chunk"))
        {
            other.GetComponentInParent<Chunk>().TryUnlock();
        }
    }
}
