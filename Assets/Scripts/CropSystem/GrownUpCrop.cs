using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrownUpCrop : Crop
{
    [SerializeField] private ParticleSystem cropEffect;

    public override void PlayEffect()
    {
        cropEffect.gameObject.SetActive(true);
        cropEffect.transform.parent = null;
        cropEffect.Play();
    }
}
