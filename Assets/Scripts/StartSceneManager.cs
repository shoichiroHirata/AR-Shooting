using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    [SerializeField]
    private AudioClip startSE;

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private float startDelay = 1.0f;

    private bool isStarting = false;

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
