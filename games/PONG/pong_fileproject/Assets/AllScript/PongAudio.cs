using UnityEngine;

public sealed class PongAudio : MonoBehaviour
{
    private AudioSource _source;
    private AudioClip _button;
    private AudioClip _countdown;
    private AudioClip _paddle;
    private AudioClip _wall;
    private AudioClip _score;
    private AudioClip _victory;
    private GameManager _manager;

    private void Awake()
    {
        _source = gameObject.AddComponent<AudioSource>();
        _manager = GetComponent<GameManager>();
        _source.playOnAwake = false;
        _source.spatialBlend = 0f;

        _button = CreateTone("UI Button", 520f, 0.055f, 0.16f, false);
        _countdown = CreateTone("Countdown", 660f, 0.09f, 0.18f, false);
        _paddle = CreateTone("Paddle Hit", 880f, 0.045f, 0.22f, true);
        _wall = CreateTone("Wall Hit", 360f, 0.04f, 0.14f, true);
        _score = CreateTone("Score", 240f, 0.18f, 0.2f, false);
        _victory = CreateSweep("Victory", 440f, 880f, 0.55f, 0.22f);
    }

    public void PlayButton() { Play(_button); }
    public void PlayCountdown() { Play(_countdown); }
    public void PlayPaddle() { Play(_paddle); }
    public void PlayWall() { Play(_wall); }
    public void PlayScore() { Play(_score); }
    public void PlayVictory() { Play(_victory); }

    private void Play(AudioClip clip)
    {
        if (clip != null)
        {
            if (_manager != null && _manager.Preferences != null) _source.volume = _manager.Preferences.SfxVolume;
            _source.PlayOneShot(clip);
        }
    }

    private static AudioClip CreateTone(string clipName, float frequency, float duration, float amplitude, bool square)
    {
        const int sampleRate = 44100;
        var sampleCount = Mathf.CeilToInt(duration * sampleRate);
        var samples = new float[sampleCount];
        for (var i = 0; i < sampleCount; i++)
        {
            var t = i / (float)sampleRate;
            var envelope = 1f - i / (float)sampleCount;
            var wave = Mathf.Sin(2f * Mathf.PI * frequency * t);
            if (square)
            {
                wave = wave >= 0f ? 1f : -1f;
            }

            samples[i] = wave * amplitude * envelope;
        }

        var clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateSweep(string clipName, float startFrequency, float endFrequency, float duration, float amplitude)
    {
        const int sampleRate = 44100;
        var sampleCount = Mathf.CeilToInt(duration * sampleRate);
        var samples = new float[sampleCount];
        var phase = 0f;
        for (var i = 0; i < sampleCount; i++)
        {
            var progress = i / (float)sampleCount;
            var frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
            phase += 2f * Mathf.PI * frequency / sampleRate;
            var envelope = Mathf.Sin(progress * Mathf.PI);
            samples[i] = Mathf.Sin(phase) * amplitude * envelope;
        }

        var clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
