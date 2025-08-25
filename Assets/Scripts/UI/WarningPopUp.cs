using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningPopUp : MonoBehaviour
{
    private Chunk chunk;
    void Start()
    {
        chunk = GetComponentInParent<Chunk>();
    }
    private void OnMouseDown()
    {
        DialogManager.instance.ShowBuyRoofDialog(chunk);
    }
}
