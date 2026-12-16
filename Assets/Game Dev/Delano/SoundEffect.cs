using UnityEngine;


[CreateAssetMenu(fileName = "New Sound Effect", menuName = "Audio/Sound Effect")]
public class SoundEffect : ScriptableObject
{
 
    public AudioClip[] clips;

    [Range(0f, 1f)] public float volume = 1f;

    [Tooltip("Random Pitch")]
    [Range(0.1f, 3f)] public float minPitch = 0.95f;
    [Range(0.1f, 3f)] public float maxPitch = 1.05f;

    [Tooltip("0= 2d, 1=3D")]
    [Range(0f, 1f)] public float spatialBlend = 1f;

    [System.NonSerialized] int lastIndex = -1;

    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Length == 0) return null;
        if (clips.Length == 1) return clips[0];

        //Prevents playing the same clip twice in a roww
        int index;
        do { index = Random.Range(0, clips.Length); } while (index == lastIndex);
        lastIndex = index;
        return clips[index];
    }

    public float GetRandomPitch() => Random.Range(minPitch, maxPitch);

    public void Play()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(this);
    }

    public void PlayAt(Vector3 position)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(this, position);
    }
}
