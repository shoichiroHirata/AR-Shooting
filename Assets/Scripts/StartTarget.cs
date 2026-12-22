using UnityEngine;
using UnityEngine.SceneManagement;

public class StartTarget : MonoBehaviour
{

    [SerializeField]
    private AudioClip startSE;

    private AudioSource audioSource;
    private Renderer targetRenderer;

    private int remainingovject  = 0;
    private bool isStarting = false;

    private void Start()
    {
        targetRenderer = GetComponent<Renderer>();

        audioSource = GetComponent<AudioSource>();

        remainingovject = GameObject.FindGameObjectsWithTag("Target").Length;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (isStarting)
            return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            isStarting = true;

            if (startSE != null && audioSource != null)
            {
                audioSource.PlayOneShot(startSE);
            }
            Invoke(nameof(StartGame), 1.0f);
        }
        if(remainingovject <= 0)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    private void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}