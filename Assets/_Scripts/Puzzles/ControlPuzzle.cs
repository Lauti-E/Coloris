using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPuzzle : MonoBehaviour
{
    [Header("Componentes Generales del Puzzle.")]
    [Tooltip("Zona de Activación 1.")]
    public ZonaActivacion zona1;

    [Tooltip("Zona de Activación 2.")]
    public ZonaActivacion zona2;

    [Tooltip("Tiempo límite entre activaciones.")]
    public float tiempoLimite = 6f;

    [Tooltip("Rayos que se disparan al completar el puzzle.")]
    public Rayos[] rayos;

    private bool primeraZonaActivada = false;
    private bool puzzleCompletado = false;
    private float tiempoRestante = 0f;

    void Update()
    {
        if (puzzleCompletado) return;

        if (primeraZonaActivada)
        {
            tiempoRestante -= Time.deltaTime;

            if (tiempoRestante <= 0f)
            {
                //Reiniciar zonas.
                zona1.Resetear();
                zona2.Resetear();

                primeraZonaActivada = false;
            }
        }
    }

    public void NotificarZonaActivada(ZonaActivacion zona)
    {
        if (puzzleCompletado) return;

        if (!primeraZonaActivada)
        {
            //Primer zona activada.
            primeraZonaActivada = true;
            tiempoRestante = tiempoLimite;
        }
        else
        {
            //Si ya había una activa, verificar si es la otra.
            if (zona1.estaActiva && zona2.estaActiva)
            {
                ActivarRayos();
            }
        }
    }

    private void ActivarRayos()
    {
        StartCoroutine(DispararRayosYReiniciar());
    }

    private IEnumerator DispararRayosYReiniciar()
    {
        //Disparar cada rayo.
        foreach (var rayo in rayos)
        {
            rayo.Disparar();
        }

        //Esperar a que todos los rayos terminen.
        float maxDuracion = 0f;

        foreach (var rayo in rayos)
        {
            if (rayo.duracion > maxDuracion)
                maxDuracion = rayo.duracion;
        }

        yield return new WaitForSeconds(maxDuracion);

        //Reiniciar zonas para poder activarlas nuevamente.
        zona1.Resetear();
        zona2.Resetear();

        primeraZonaActivada = false;
        puzzleCompletado = false;
    }
}
