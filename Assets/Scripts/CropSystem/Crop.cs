using Unity.Mathematics;
using UnityEngine;

public abstract class Crop : MonoBehaviour
{
    [SerializeField] protected Transform cropRenderer;
    public void GrowUp(float a)
    {
        LeanTween.scale(cropRenderer.gameObject, cropRenderer.localScale *= a, 1f)
            .setEase(LeanTweenType.easeInOutBack);
    }

    public void ScaleDown()
    {
        LeanTween.scale(cropRenderer.gameObject, Vector3.zero, 0.5f).setOnComplete(DestroyCrop);
    }
    public virtual void PlayEffect(){}
    
    public void DeadEffect()
    {
        Material[] cropMaterial = cropRenderer.GetComponent<MeshRenderer>().materials;
        foreach (var mat in cropMaterial)
        {
            mat.color = Color.grey;
        }
        LeanTween.scale(cropRenderer.gameObject, Vector3.zero, 1.5f).setOnComplete(DestroyCrop);
    }
    private void DestroyCrop()
    {
        Destroy(gameObject);
    }
}
