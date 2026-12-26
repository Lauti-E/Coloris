using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ceguera : MonoBehaviour
{
    public Transform jugador;
    public Camera camara;
    public Image gradiente;

    public float duracionOscuridad = 2f;

    private float tiempoRestante = 0f;

    void Update()
    {
        if (jugador == null || camara == null || gradiente == null)
            return;

        //Seguir al jugador en pantalla.
        Vector3 posPantalla = camara.WorldToScreenPoint(jugador.position);
        gradiente.rectTransform.position = posPantalla;

        //Manejar la duración de la oscuridad.
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
            gradiente.enabled = true;
        }
        else
        {
            gradiente.enabled = false;
        }
    }

    public void ActivarOscuridad()
    {
        tiempoRestante = duracionOscuridad;
    }
}
