using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rayos : MonoBehaviour
{
    [Header("Componentes Generales de los Rayos.")]
    [Tooltip("Punto de inicio.")]
    public Transform puntoInicio;

    [Tooltip("Punto de final.")]
    public Transform puntoFin;

    [Tooltip("Referencia a LineRenderer.")]
    public LineRenderer lineRenderer;

    [Tooltip("Duración del rayo.")]
    public float duracion = 1f;

    [Tooltip("Daño del rayo.")]
    public float danioPorSegundo = 10f;

    [Tooltip("Radio de detección.")]
    public float radioDeteccion = 0.2f;

    private bool activo;

    public void Disparar()
    {
        if (!activo)
        {
            StartCoroutine(DisparoCoroutine());
        }
    }

    private IEnumerator DisparoCoroutine()
    {
        activo = true;

        float tiempo = 0f;
        lineRenderer.enabled = true;

        while (tiempo < duracion)
        {
            //Mostrar el rayo.
            lineRenderer.SetPosition(0, puntoInicio.position);
            lineRenderer.SetPosition(1, puntoFin.position);

            //Dirección y distancia del rayo.
            Vector2 direccion = (puntoFin.position - puntoInicio.position).normalized;
            float distancia = Vector2.Distance(puntoInicio.position, puntoFin.position);

            //Hacer un "rayo con grosor" para detectar colisión.
            RaycastHit2D[] hits = Physics2D.CircleCastAll(puntoInicio.position, radioDeteccion, direccion, distancia);

            foreach (RaycastHit2D hit in hits)
            {
                EnemigoDerecha enemigo = hit.collider.GetComponent<EnemigoDerecha>();

                if (enemigo != null)
                {
                    enemigo.RecibirDanio(danioPorSegundo * Time.deltaTime);
                }
            }

            tiempo += Time.deltaTime;

            yield return null;
        }

        lineRenderer.enabled = false;
        activo = false;
    }
}
