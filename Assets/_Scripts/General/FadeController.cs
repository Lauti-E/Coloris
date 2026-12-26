using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
    public Image fadeImage;

    private Coroutine fadeCoroutine;

    public void FadeTo(float objetivoAlpha, float duracion)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(Fade(objetivoAlpha, duracion));
    }

    private IEnumerator Fade(float objetivo, float duracion)
    {
        float inicioAlpha = fadeImage.color.a;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;

            float nuevoAlpha = Mathf.Lerp(inicioAlpha, objetivo, t);

            fadeImage.color = new Color(0f, 0f, 0f, nuevoAlpha);

            yield return null;
        }

        fadeImage.color = new Color(0f, 0f, 0f, objetivo);
    }
}
