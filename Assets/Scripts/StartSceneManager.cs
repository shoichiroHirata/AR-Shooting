using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    public static StartSceneManager Instance { get; private set; }

    [SerializeField]
    private AudioClip startSE;

    [SerializeField]
    private AudioClip shootSE;

    [SerializeField]
    private AudioClip hitSE;

    [SerializeField]
    private AudioClip destroySE;

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private float startDelay = 1.0f;

    private bool isStarting = false;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PlayShootSE()
    {
        PlaySE(shootSE);
    }

    public void PlayHitSE()
    {
        PlaySE(hitSE);
    }

    public void PlayDestroySE()
    {
        PlaySE(destroySE);
    }

    private void PlaySE(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void Update()
    {
        if (isStarting)
        {
            return;
        }

        int remainingTargets =
            FindObjectsByType<Target>(FindObjectsSortMode.None).Length;

        if (remainingTargets > 0)
        {
            return;
        }

        isStarting = true;

        if (startSE != null && audioSource != null)
        {
            audioSource.PlayOneShot(startSE);
        }

        Invoke(nameof(StartGame), startDelay);
    }

    private void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}
