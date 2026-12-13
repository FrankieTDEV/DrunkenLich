using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneSoundScript : MonoBehaviour
{
    private float alpha = 1f;

    private SpriteRenderer _spriteRenderer;
    private AudioSource _audioSource;

    [SerializeField] private AudioClip[] soundEffect;
    [SerializeField] private Sprite[] frame;
    [SerializeField] private float frameDuration = 2f;
    [SerializeField] private int nextSceneIndex = 1;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        StartCoroutine(Cutscene());
    }

    private IEnumerator Cutscene()
    {
        int count = Mathf.Min(frame.Length, 13);

        for (int i = 0; i < count; i++)
        {
            _spriteRenderer.sprite = frame[i];

            if (soundEffect != null && i < soundEffect.Length && soundEffect[i] != null)
            {
                _audioSource.PlayOneShot(soundEffect[i]);
            }

            yield return new WaitForSeconds(frameDuration);
        }

        yield return StartCoroutine(CutsceneEnd());
    }

    private IEnumerator CutsceneEnd()
    {
        while (alpha >= 0f)
        {
            _spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
            alpha -= 0.1f;
            yield return new WaitForSeconds(0.1f);
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}