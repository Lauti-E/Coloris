using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meta : MonoBehaviour
{
    public float duracionColor = 1.5f;

    private SpriteRenderer spr;
    public VictoriaUIManager victoriaUIManager;

    private Color[] colores = new Color[] {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow
    };

    private int indiceActual = 0;

    void Start()
    {
        spr = GetComponent<SpriteRenderer>();

        if (spr == null)
        {
            Debug.LogWarning("Este objeto necesita un SpriteRenderer.");
            return;
        }

        StartCoroutine(CambiarColorCiclo());
    }

    IEnumerator CambiarColorCiclo()
    {
        while (true)
        {
            Color colorInicial = spr.color;
            Color colorObjetivo = colores[indiceActual];

            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime / duracionColor;
                spr.color = Color.Lerp(colorInicial, colorObjetivo, t);

                yield return null;
            }

            indiceActual = (indiceActual + 1) % colores.Length;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            if (victoriaUIManager != null)
            {
                victoriaUIManager.MostrarVictoria();
            }
        }
    }
}
