using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

namespace PlumberQuest.Core;

public class AudioManager
{
    private readonly Dictionary<string, SoundEffect> _sfx = new();
    private float _musicVolume = 0.7f;
    private float _sfxVolume = 1.0f;
    private Song? _currentSong;

    public float MusicVolume
    {
        get => _musicVolume;
        set { _musicVolume = value; MediaPlayer.Volume = value; }
    }

    public float SfxVolume
    {
        get => _sfxVolume;
        set => _sfxVolume = value;
    }

    public void LoadContent(ContentManager content)
    {
        // Sound effects will be loaded on demand per scene
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = _musicVolume;
    }

    public void LoadSfx(ContentManager content, string name, string assetPath)
    {
        if (!_sfx.ContainsKey(name))
        {
            try
            {
                _sfx[name] = content.Load<SoundEffect>(assetPath);
            }
            catch { /* asset not yet available */ }
        }
    }

    public void PlaySfx(string name)
    {
        if (_sfx.TryGetValue(name, out var sfx))
        {
            sfx.Play(_sfxVolume, 0f, 0f);
        }
    }

    public void PlayMusic(ContentManager content, string assetPath)
    {
        try
        {
            var song = content.Load<Song>(assetPath);
            if (_currentSong != song)
            {
                _currentSong = song;
                MediaPlayer.Play(song);
            }
        }
        catch { /* asset not yet available */ }
    }

    public void StopMusic()
    {
        MediaPlayer.Stop();
        _currentSong = null;
    }

    public void PauseMusic() => MediaPlayer.Pause();
    public void ResumeMusic() => MediaPlayer.Resume();
}
