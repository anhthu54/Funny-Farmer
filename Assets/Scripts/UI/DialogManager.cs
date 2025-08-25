using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class DialogManager : MonoBehaviour
{
    public static DialogManager instance;
    [SerializeField] private GameObject buyRoofDialog;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void ShowBuyRoofDialog(Chunk currChunk)
    {
        buyRoofDialog.SetActive(true);
        buyRoofDialog.GetComponent<BuyRoofDialog>().chunk = currChunk;
        Time.timeScale = 0f;
    }
    public void HideBuyRoodDialog()
    {
        buyRoofDialog.SetActive(false);
        Time.timeScale = 1f;
    }
}
