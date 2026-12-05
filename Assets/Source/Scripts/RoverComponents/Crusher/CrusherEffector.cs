using System;
using System.Collections;
using UnityEngine;

public sealed class CrusherEffector : MonoBehaviour
{
    [Header ("SFX")]
    [SerializeField] private AudioSource _audioEffect;
    [SerializeField, Range(0f, 1f)] private float _maxVolume = 0.8f;
    [SerializeField] private float _fadeTime = 0.5f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem _mainDustEffect;
    [SerializeField] private ParticleSystem _additionalDustEffect;
    [SerializeField] private ParticleSystem _fragmentEffect;
    [SerializeField] private CrusherEffectSettings[] _effectSettings;

    private Coroutine VolumeCoroutine;

    public void Play(int tier)
    {
        int index = tier - 1;

        if (index < 0 || index >= _effectSettings.Length)
        {
            Stop();
            return;
        }

        ApplySettings(_effectSettings[index]);

        _mainDustEffect.Play(true);

        PlaySFX();
    }

    public void Stop()
    {
        _mainDustEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        StopSFX();
    }

    private void PlaySFX()
    {
        if (VolumeCoroutine != null)
        {
            StopCoroutine(VolumeCoroutine);
            VolumeCoroutine = null;
        }

        if (_audioEffect.isPlaying == false)
        {
            _audioEffect.volume = 0f;
            _audioEffect.Play();
        }

        VolumeCoroutine = StartCoroutine(FadeVolume(_audioEffect.volume, _maxVolume, null));
    }

    private void StopSFX()
    {
        if (VolumeCoroutine != null)
        {
            StopCoroutine(VolumeCoroutine);
            VolumeCoroutine = null;
        }

        VolumeCoroutine = StartCoroutine(FadeVolume(_audioEffect.volume, 0f, _audioEffect.Stop));
    }

    private void ApplySettings(CrusherEffectSettings settings)
    {
        var mainDustMain = _mainDustEffect.main;
        mainDustMain.startColor = settings.MainDustColor;

        var additionalDustMain = _additionalDustEffect.main;
        additionalDustMain.startColor = settings.AdditionalDustColor;

        var fragmentMain = _fragmentEffect.main;
        fragmentMain.startColor = settings.FragmentColor;

        var fragmentTrails = _fragmentEffect.trails;
        fragmentTrails.enabled = settings.IsTrailsEnabled;
    }

    private IEnumerator FadeVolume(float startVolume, float targetVolume, Action action)
    {
        _audioEffect.volume = startVolume;

        float elapsed = 0f;

        while (elapsed < _fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;

            _audioEffect.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / _fadeTime);

            yield return null;
        }

        action?.Invoke();

        _audioEffect.volume = targetVolume;
    }
}

[Serializable]
public class CrusherEffectSettings
{
    public ParticleSystem.MinMaxGradient MainDustColor;
    public ParticleSystem.MinMaxGradient AdditionalDustColor;
    public ParticleSystem.MinMaxGradient FragmentColor;
    public bool IsTrailsEnabled;
}