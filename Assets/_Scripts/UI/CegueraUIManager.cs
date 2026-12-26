using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CegueraUIManager : MonoBehaviour
{
    public Image pantallaCeguera;

    public float duracionCeguera = 2f;
    public float alphaMax = 2f;

    public void ActivarCeguera()
    {
        StopAllCoroutines();
        StartCoroutine(EfectoCeguera());
    }

    private IEnumerator EfectoCeguera()
    {
        float tiempo = 0f;

        while (tiempo < 0.2f)
        {
            tiempo += Time.deltaTime;

            float alpha = Mathf.Lerp(0, alphaMax, tiempo / 0.2f);

            pantallaCeguera.color = new Color(0, 0, 0, alpha);

            yield return null;
        }

        //Mantener la ceguera por la duración establecida.
        yield return new WaitForSeconds(duracionCeguera);

        //Bajar opacidad suavemente.
        tiempo = 0f;

        while (tiempo < 0.5f)
        {
            tiempo += Time.deltaTime;

            float alpha = Mathf.Lerp(alphaMax, 0, tiempo / 0.5f);
            pantallaCeguera.color = new Color(0, 0, 0, alpha);

            yield return null;
        }
    }
}
