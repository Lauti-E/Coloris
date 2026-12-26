using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorUIManager : MonoBehaviour
{
    public Image imagenRojo; //Imagen del circulo rojo.
    public Image imagenAzul; //Imagen del circulo azul.
    public Image imagenVerde; //Imagen del circulo verde.
    public Image imagenAmarillo; //Imagen del circulo amarillo.
    public Image imagenBlanco; //Imagen del circulo blanco.

    public Outline outlineRojo; //Borde para el color rojo.
    public Outline outlineAzul; //Borde para el color azul.
    public Outline outlineVerde; //Borde para el color verde.
    public Outline outlineAmarillo; //Borde para el color amarillo.
    public Outline outlineBlanco; //Borde para el color blanco.

    private Coroutine efectoBordeCoroutine; //Referencia a la coroutine del efecto de borde.

    private Color rojoBase = new Color(1f, 0f, 0f, 0.5f); //Color base para el rojo.
    private Color rojoBrillante = new Color(1f, 0f, 0f, 1f); //Color brillante para el rojo.

    private Color azulBase = new Color(0f, 0.5f, 1f, 0.5f); //Color base para el azul.
    private Color azulBrillante = new Color(0f, 0.5f, 1f, 1f); //Color brillante para el azul.

    private Color verdeBase = new Color(0f, 1f, 0.4f, 0.5f); //Color base para el verde.
    private Color verdeBrillante = new Color(0f, 1f, 0.4f, 1f); //Color brillante para el verde.

    private Color amarilloBase = new Color(1f, 1f, 0f, 0.5f); //Color base para el amarillo.
    private Color amarilloBrillante = new Color(1f, 1f, 0f, 1f); //Color brillante para el amarillo.

    private Color blancoBase = new Color(1f, 1f, 1f, 0.5f); //Color base para el blanco.
    private Color blancoBrillante = new Color(1f, 1f, 1f, 1f); //Color brillante para el blanco.

    public void ActualizarUI(PlayerController.ColorJugador colorActual)
    {
        //Detener animación previa del borde si existe.
        if (efectoBordeCoroutine != null)
        {
            StopCoroutine(efectoBordeCoroutine);
        }

        //Desactivar todos los bordes.
        outlineRojo.enabled = false;
        outlineAzul.enabled = false;
        outlineVerde.enabled = false;
        outlineAmarillo.enabled = false;
        outlineBlanco.enabled = false;

        //Activar y animar el borde correspondiente al color actual.
        Outline outlineActual = outlineBlanco; //Por defecto, usar el borde blanco.

        //Activar el borde correspondiente al color actual.
        switch (colorActual)
        {
            case PlayerController.ColorJugador.Rojo:
                outlineActual = outlineRojo;
                break;
            case PlayerController.ColorJugador.Azul:
                outlineActual = outlineAzul;
                break;
            case PlayerController.ColorJugador.Verde:
                outlineActual = outlineVerde;
                break;
            case PlayerController.ColorJugador.Amarillo:
                outlineActual = outlineAmarillo;
                break;
            case PlayerController.ColorJugador.Blanco:
                outlineActual = outlineBlanco;
                break;
        }

        if (outlineActual != null)
        {
            outlineActual.enabled = true;
            efectoBordeCoroutine = StartCoroutine(AnimarBorde(outlineActual));
        }

        //Reiniciar todos los colores a tenue.
        imagenRojo.color = rojoBase;
        imagenAzul.color = azulBase;
        imagenVerde.color = verdeBase;
        imagenAmarillo.color = amarilloBase;
        imagenBlanco.color = blancoBase;

        //Aplicar el color brillante al círculo correspondiente.
        switch (colorActual)
        {
            case PlayerController.ColorJugador.Rojo:
                imagenRojo.color = rojoBrillante;
                break;
            case PlayerController.ColorJugador.Azul:
                imagenAzul.color = azulBrillante;
                break;
            case PlayerController.ColorJugador.Verde:
                imagenVerde.color = verdeBrillante;
                break;
            case PlayerController.ColorJugador.Amarillo:
                imagenAmarillo.color = amarilloBrillante;
                break;
            case PlayerController.ColorJugador.Blanco:
                imagenBlanco.color = blancoBrillante;
                break;
        }
    }

    private IEnumerator AnimarBorde(Outline outline)
    {
        float tiempo = 0f; //Tiempo acumulado para la animación.
        float intensidad = 1f; //Intensidad inicial del borde.

        Color colorBase = Color.white; //Color base del borde.

        while (true)
        {
            float alfa = (Mathf.Sin(tiempo * 3f) + 1f) / 2f; //Valor entre 0 y 1 para la animación del borde.

            Color nuevoColor = colorBase; //Color base del borde.

            nuevoColor.a = Mathf.Lerp(0.1f, intensidad, alfa); //Pulso del borde.

            outline.effectColor = nuevoColor; //Actualizar el color del borde.

            tiempo += Time.deltaTime; //Incrementar el tiempo acumulado.
            yield return null; //Esperar al siguiente frame.
        }
    }
}
