using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // هذا السطر السحري يخلينا نستخدم السكربت من أي مكان
    public static AudioManager instance;

    [Header("مصدر الصوت")]
    public AudioSource musicSource; // للموسيقى
    public AudioSource sfxSource;   // للمؤثرات (ضرب، جمع، فوز)

    [Header("المقاطع الصوتية (Clips)")]
    public AudioClip backgroundMusic;
    public AudioClip keyCollectSound;
    public AudioClip breakWallSound;
    public AudioClip potionSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip enemyChaseSound; // صوت لما الوحش يشوفك

    private void Awake()
    {
        // إعداد الـ Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // عشان ما ينحذف الصوت لما تعيد المرحلة
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // تشغيل موسيقى الخلفية تلقائياً
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    // دالة لتشغيل أي مؤثر صوتي لمرة واحدة
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}