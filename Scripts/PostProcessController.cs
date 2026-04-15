using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PostProcessController
{
    private readonly PostProcessVolume _volume;
    private readonly Dictionary<string, CancellationTokenSource> _activeTweens = new();

    private ChromaticAberration _chromaticAberration;
    private Vignette _vignette;
    private Bloom _bloom;
    private LensDistortion _lensDistortion;

    public PostProcessController(PostProcessVolume volume)
    {
        _volume = volume;
        CacheEffects();
    }

    private void CacheEffects()
    {
        _volume.profile.TryGetSettings(out _chromaticAberration);
        _volume.profile.TryGetSettings(out _vignette);
        _volume.profile.TryGetSettings(out _bloom);
        _volume.profile.TryGetSettings(out _lensDistortion);
    }

    // ── Chromatic Aberration ──────────────────────────────

    public Task SetChromaticIntensity(float target, float duration)
        => TweenFloat("chrom_intensity", _chromaticAberration.intensity, target, duration);

    // ── Vignette ─────────────────────────────────────────

    public Task SetVignetteIntensity(float target, float duration)
        => TweenFloat("vignette_intensity", _vignette.intensity, target, duration);

    public Task SetVignetteSmoothness(float target, float duration)
        => TweenFloat("vignette_smoothness", _vignette.smoothness, target, duration);

    public Task SetVignetteColor(Color target, float duration)
        => TweenColor("vignette_color", _vignette.color, target, duration);

    // ── Bloom ────────────────────────────────────────────

    public Task SetBloomIntensity(float target, float duration)
        => TweenFloat("bloom_intensity", _bloom.intensity, target, duration);

    public Task SetBloomThreshold(float target, float duration)
        => TweenFloat("bloom_threshold", _bloom.threshold, target, duration);

    public Task SetBloomDiffusion(float target, float duration)
        => TweenFloat("bloom_diffusion", _bloom.diffusion, target, duration);

    public Task SetBloomColor(Color target, float duration)
        => TweenColor("bloom_color", _bloom.color, target, duration);

    // ── Lens Distortion ──────────────────────────────────

    public Task SetLensDistortionIntensity(float target, float duration)
        => TweenFloat("lens_intensity", _lensDistortion.intensity, target, duration);

    public Task SetLensDistortionScale(float target, float duration)
        => TweenFloat("lens_scale", _lensDistortion.scale, target, duration);

    public Task SetLensDistortionXMultiplier(float target, float duration)
        => TweenFloat("lens_x", _lensDistortion.intensityX, target, duration);

    public Task SetLensDistortionYMultiplier(float target, float duration)
        => TweenFloat("lens_y", _lensDistortion.intensityY, target, duration);

    public Task SetLensCenterXMultiplier(float target, float duration)
        => TweenFloat("centerX", _lensDistortion.centerX, target, duration);

    // ── Мгновенная установка ─────────────────────────────

    public void SetImmediate(FloatParameter param, float value)
    {
        param.value = value;
    }

    public void SetImmediate(ColorParameter param, float value)
    {
        param.value = Color.Lerp(Color.black, Color.white, value);
    }

    // ── Core Tween ───────────────────────────────────────

    private async Task TweenFloat(string key, FloatParameter param, float target, float duration)
    {
        CancelTween(key);

        if (duration <= 0f)
        {
            param.value = target;
            return;
        }

        var cts = new CancellationTokenSource();
        _activeTweens[key] = cts;
        var token = cts.Token;

        float from = param.value;
        float elapsed = 0f;

        try
        {
            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                param.value = Mathf.Lerp(from, target, t);

                await Task.Yield();
            }

            param.value = target;
        }
        catch (OperationCanceledException) { }
        finally
        {
            if (_activeTweens.TryGetValue(key, out var stored) && stored == cts)
                _activeTweens.Remove(key);

            cts.Dispose();
        }
    }

    private async Task TweenColor(string key, ColorParameter param, Color target, float duration)
    {
        CancelTween(key);

        if (duration <= 0f)
        {
            param.value = target;
            return;
        }

        var cts = new CancellationTokenSource();
        _activeTweens[key] = cts;
        var token = cts.Token;

        Color from = param.value;
        float elapsed = 0f;

        try
        {
            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                param.value = Color.Lerp(from, target, t);

                await Task.Yield();
            }

            param.value = target;
        }
        catch (OperationCanceledException) { }
        finally
        {
            if (_activeTweens.TryGetValue(key, out var stored) && stored == cts)
                _activeTweens.Remove(key);

            cts.Dispose();
        }
    }

    private void CancelTween(string key)
    {
        if (_activeTweens.TryGetValue(key, out var existing))
        {
            existing.Cancel();
            existing.Dispose();
            _activeTweens.Remove(key);
        }
    }

    // ── Очистка ──────────────────────────────────────────

    public void Dispose()
    {
        foreach (var cts in _activeTweens.Values)
        {
            cts.Cancel();
            cts.Dispose();
        }
        _activeTweens.Clear();
    }
}