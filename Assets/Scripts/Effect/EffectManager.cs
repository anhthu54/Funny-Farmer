using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using NaughtyAttributes;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager instance;
    [SerializeField] private ParticleSystem coinPS;
    [SerializeField] private Transform coinUI;
    public int moveSpeed;
    private Camera mainCamera;
    private int coinAmount;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            mainCamera = Camera.main;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlaySellEffect()
    {
        PlayCoinParticles(20);
    }
    private void PlayCoinParticles(int amount)
    {
        ParticleSystem.Burst burst = coinPS.emission.GetBurst(0);
        burst.count = amount;
        coinPS.emission.SetBurst(0, burst);
        coinAmount = amount;
        ParticleSystem.MainModule main = coinPS.main;
        main.gravityModifier = 1;

        coinPS.Play();
        StartCoroutine(PlayCoinParticlesCoroutine());
    }
    private IEnumerator PlayCoinParticlesCoroutine()
    {
        yield return new WaitForSeconds(1);
        ParticleSystem.MainModule main = coinPS.main;
        main.gravityModifier = 0;
        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[coinAmount];
        Vector3 direction = (coinUI.position - mainCamera.transform.position).normalized;
        Vector3 targetPos = mainCamera.transform.position + direction * Vector3.Distance(mainCamera.transform.position,coinPS.transform.position);
        while (coinPS.isPlaying)
        {
            coinPS.GetParticles(particles);
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].position = Vector3.MoveTowards(particles[i].position,targetPos, moveSpeed * Time.deltaTime);
            }
            coinPS.SetParticles(particles);
            yield return null;
        }
    }
}
