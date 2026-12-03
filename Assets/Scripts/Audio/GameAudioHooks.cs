using UnityEngine;

public static class GameAudioHooks
{
    // preparado para sonidos y musica
    public static void PlaySfx(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
            source.PlayOneShot(clip);
        }
    }

    // preparado para sonidos y musica
    public static void PlayMusic(AudioSource source, AudioClip clip, bool loop = true)
    {
        if (source != null && clip != null)
        {
            source.clip = clip;
            source.loop = loop;
            source.Play();
        }
    }
}
