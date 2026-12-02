using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StreakEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem streakParticles;

    [Header("Streak Thresholds")]
    [SerializeField] private int minStreak = 3;
    [SerializeField] private int maxStreak = 13;

    [Header("Intensity Scaling")]
    [SerializeField] private float minEmissionRate = 10f;
    [SerializeField] private float maxEmissionRate = 80f;
    [SerializeField] private float minStartSpeed = 1f;
    [SerializeField] private float maxStartSpeed = 3.5f;

    private ParticleSystem.EmissionModule emissionModule;
    private ParticleSystem.MainModule mainModule;

    private void Awake()
    {
        if (streakParticles == null)
            streakParticles = GetComponent<ParticleSystem>();

        emissionModule = streakParticles.emission;
        mainModule = streakParticles.main;

        // Start with flames off
        emissionModule.rateOverTime = 0f;
    }

    // Call this method whenever your score streak changes
    public void UpdateStreak(int currentStreak)
    {
        if (currentStreak < minStreak)
        {
            emissionModule.rateOverTime = 0f;
            return;
        }

        // Calculate a 0.0 to 1.0 percentage based on current streak
        float intensity = Mathf.InverseLerp(minStreak, maxStreak, currentStreak);

        // Scale emission rate and speed
        emissionModule.rateOverTime = Mathf.Lerp(minEmissionRate, maxEmissionRate, intensity);
        mainModule.startSpeed = Mathf.Lerp(minStartSpeed, maxStartSpeed, intensity);
    }
}
