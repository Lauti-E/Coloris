using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZonaEnergia : MonoBehaviour
{
    public PlayerController.ColorJugador colorObjetivo; //Color objetivo aleatorio.
    public float tiempoRequerido = 2f; //Tiempo requerido para activar la zona de energía.
    public List<MonoBehaviour> barrerasAsociadas;

    private SpriteRenderer spr; //SpriteRenderer del objeto para cambiar el color de la zona de energía.
    private Coroutine cargaCoroutine; //Referencia a la coroutine de carga.
    private Coroutine restaurarColorCoroutine; //Referencia a la coroutine para restaurar el color del sprite.
    private PlayerController jugadorActual; //Referencia al jugador que está interactuando con la zona de energía.

    void Awake()
    {
        spr = GetComponent<SpriteRenderer>();

        //Elegir un color aleatorio (excluyendo el blanco).
        List<PlayerController.ColorJugador> colores = new List<PlayerController.ColorJugador>
        ((PlayerController.ColorJugador[])System.Enum.GetValues(typeof(PlayerController.ColorJugador)));

        colores.Remove(PlayerController.ColorJugador.Blanco);
        colores.Remove(PlayerController.ColorJugador.Negro);
        colores.Remove(PlayerController.ColorJugador.Naranja);
        colores.Remove(PlayerController.ColorJugador.Marron);
        colores.Remove(PlayerController.ColorJugador.Rosa);
        colores.Remove(PlayerController.ColorJugador.Cyan);

        colorObjetivo = colores[Random.Range(0, colores.Count)];

        ActualizarColorVisual(); //Actualizar el color visual del sprite al color objetivo.
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null && jugador.colorActual == colorObjetivo)
        {
            jugadorActual = jugador; //Guardar la referencia al jugador actual.

            cargaCoroutine = StartCoroutine(CargarZona()); //Iniciar la coroutine de carga.
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        //Si cambió de color mientras está en la zona, detener la carga.
        if (jugador != null && jugador == jugadorActual && jugador.colorActual != colorObjetivo)
        {
            CancelarCarga(); //Cancelar la carga si el color del jugador no coincide con el color objetivo.
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        //Si el jugador sale de la zona y no está activada, detener la carga.
        if (jugador != null && jugador == jugadorActual)
        {
            CancelarCarga(); //Cancelar la carga si el jugador sale de la zona.
        }
    }

    void ActivarZona()
    {
        if (spr != null)
        {
            spr.color = Color.white; //Cambiar el color del sprite a blanco.
        }

        Debug.Log("Zona de energía activada con el color: " + colorObjetivo);

        foreach (var barrera in barrerasAsociadas)
        {
            if (barrera is BarreraManager bm)
            {
                bm.ActivarBarreraNormal();
            }
            else if (barrera is BarreraPersonalizadaV bv)
            {
                bv.ActivarBarreraNormal();
            }
        }
    }

    void ActualizarColorVisual()
    {
        if (spr == null) return;

        switch (colorObjetivo)
        {
            case PlayerController.ColorJugador.Rojo:
                spr.color = Color.red; //Color rojo.
                break;
            case PlayerController.ColorJugador.Azul:
                spr.color = Color.blue; //Color azul.
                break;
            case PlayerController.ColorJugador.Verde:
                spr.color = Color.green; //Color verde.
                break;
            case PlayerController.ColorJugador.Amarillo:
                spr.color = Color.yellow; //Color amarillo.
                break;
        }
    }

    void CancelarCarga()
    {
        if (cargaCoroutine != null)
        {
            StopCoroutine(cargaCoroutine);
            cargaCoroutine = null;
        }

        jugadorActual = null; //Limpiar la referencia al jugador actual.

        if (spr != null)
        {
            Color colorActual = spr.color;
            Color colorInicial = ObtenerColorVisual(colorObjetivo); //Obtener el color visual inicial.

            if (restaurarColorCoroutine != null)
            {
                StopCoroutine(restaurarColorCoroutine); //Detener la coroutine de restauración si está en ejecución.
            }

            restaurarColorCoroutine = StartCoroutine(RestaurarColor(colorActual, colorInicial, 0.5f)); //Restaurar el color del sprite al color inicial.
        }

        Debug.Log("Carga cancelada en la zona de energía.");
    }

    IEnumerator CargarZona()
    {
        float tiempo = 0f;
        Color colorInicial = ObtenerColorVisual(colorObjetivo); //Obtener el color visual inicial.
        Color colorFinal = Color.white;

        while (tiempo < tiempoRequerido)
        {
            //Si el jugador actual es nulo o ha cambiado de color, cancelar la carga.
            if (jugadorActual == null || jugadorActual.colorActual != colorObjetivo)
            {
                CancelarCarga();
                yield break;
            }

            tiempo += Time.deltaTime; //Incrementar el tiempo de carga.
            float t = Mathf.Clamp01(tiempo / tiempoRequerido); //Normalizar el tiempo entre 0 y 1.

            //Interpolar el color del sprite desde el color inicial al color final.
            if (spr != null)
            {
                spr.color = Color.Lerp(colorInicial, colorFinal, t);
            }

            yield return null; //Esperar un frame antes de continuar.
        }

        ActivarZona(); //Activar la zona de energía al completar la carga.
    }

    IEnumerator RestaurarColor(Color desde, Color hasta, float duracion)
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            float t = tiempo / duracion;

            if (spr != null)
            {
                spr.color = Color.Lerp(desde, hasta, t);
            }
            yield return null;
        }

        if (spr != null)
        {
            spr.color = hasta; //Asegurarse de que el color final sea el correcto.
        }
    }

    Color ObtenerColorVisual(PlayerController.ColorJugador color)
    {
        switch (color)
        {
            case PlayerController.ColorJugador.Rojo:
                return new Color(1f, 0.4f, 0.4f, 1f); //Color rojo.
            case PlayerController.ColorJugador.Azul:
                return new Color(0.4f, 0.6f, 1f, 1f); //Color azul.
            case PlayerController.ColorJugador.Verde:
                return new Color(0.4f, 1f, 0.6f, 1f); //Color verde.
            case PlayerController.ColorJugador.Amarillo:
                return new Color(1f, 1f, 0.4f, 1f); //Color amarillo.
            default:
                return Color.white; // Blanco por defecto
        }
    }
}
