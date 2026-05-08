using System.Collections;
using UnityEngine;

public class UIFader : MonoBehaviour
{
    [SerializeField] CanvasGroup cg;
    Coroutine fade;

    float fadeDuration = 0.5f;
    private void Start()
    {
        if(cg == null) cg = GetComponent<CanvasGroup>();
        FadeOut();
    }

    void FadeIn()
    {
        fade = StartCoroutine(FadeRoutine(0, 1));
    }
    void FadeOut()
    {
        fade = StartCoroutine(FadeRoutine(1, 0));
    }


    IEnumerator FadeRoutine(float from, float to)
    {
        cg.gameObject.SetActive(true);
        float elapsed = 0f;
        cg.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            cg.alpha = Mathf.Lerp(from, to, t);

            yield return null;
        }

        cg.alpha = to;
        cg.gameObject.SetActive(false);
    }
}
