using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZonaActivacion : MonoBehaviour
{
    [Header("Componentes Generales de la Zona de Activación.")]
    [Tooltip("Tiempo necesario para cargar la zona.")]
    public float tiempoCarga = 2f;

    [Tooltip("Verifica si está activada la zona.")]
    public bool estaActiva = false;

    [Header("Colores de la Zona de Activación.")]
    [Tooltip("SpriteRenderer de la zona para el cambio de color.")]
    public SpriteRenderer zonaRenderer;

    private Coroutine cargaCoroutine;
    private Coroutine cargaIncorrectaCoroutine;
    private Vector3 escalaOriginal;
    private PlayerController.ColorJugador colorObjetivo;

    void Start()
    {
        escalaOriginal = transform.localScale;
        ElegirNuevoColor();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !estaActiva)
        {
            PlayerController jugador = other.GetComponent<PlayerController>();

            if (jugador != null && jugador.colorActual == colorObjetivo)
            {
                if (cargaCoroutine != null) StopCoroutine(cargaCoroutine);

                //Si el color coincide, iniciar la carga.
                cargaCoroutine = StartCoroutine(CargarZona());

                if (cargaIncorrectaCoroutine != null)
                {
                    StopCoroutine(cargaIncorrectaCoroutine);
                    transform.localScale = escalaOriginal;
                }
            }
            else
            {
                if (cargaIncorrectaCoroutine == null)
                    cargaIncorrectaCoroutine = StartCoroutine(CargaIncorrecta());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !estaActiva)
        {
            //Cancelar la carga si el jugador se va antes.
            if (cargaCoroutine != null)
            {
                StopCoroutine(cargaCoroutine);
                cargaCoroutine = null;
            }

            if (cargaIncorrectaCoroutine != null)
            {
                StopCoroutine(cargaIncorrectaCoroutine);
                cargaIncorrectaCoroutine = null;
                transform.localScale = escalaOriginal;
            }

            //Volver al color objetivo.
            if (zonaRenderer != null)
                zonaRenderer.color = ObtenerColor(colorObjetivo);
        }
    }

    private IEnumerator CargarZona()
    {
        float tiempo = 0f;

        Color colorInicial = ObtenerColor(colorObjetivo); //Color objetivo actual.
        Color colorFinal = Color.white; //Color blanco al cargar.

        while (tiempo < tiempoCarga)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / tiempoCarga);

            if (zonaRenderer != null)
                zonaRenderer.color = Color.Lerp(colorInicial, colorFinal, t);


            yield return null;
        }

        //Activar definitivamente la zona.
        estaActiva = true;

        if (zonaRenderer != null)
            zonaRenderer.color = Color.white;

        //Notificar al puzzle.
        FindObjectOfType<ControlPuzzle>().NotificarZonaActivada(this);
    }

    private IEnumerator CargaIncorrecta()
    {
        float intensidadTemblor = 0.05f;
        Vector3 escalaBase = escalaOriginal;

        while (true)
        {
            float t = Mathf.PingPong(Time.time * 5f, 1f);

            if (zonaRenderer != null)
                zonaRenderer.color = Color.Lerp(ObtenerColor(colorObjetivo), Color.gray, t);

            float offset = Mathf.Sin(Time.time * 20f) * intensidadTemblor;
            transform.localScale = escalaBase * (1f + offset);

            yield return null;
        }
    }

    public void Resetear()
    {
        estaActiva = false;
        ElegirNuevoColor();

        if (cargaCoroutine != null) StopCoroutine(cargaCoroutine);

        if (cargaIncorrectaCoroutine != null)
        {
            StopCoroutine(cargaIncorrectaCoroutine);
            transform.localScale = escalaOriginal;
            cargaIncorrectaCoroutine = null;
        }
    }

    private void ElegirNuevoColor()
    {
        //Elegir aleatoriamente entre los colores.
        int randomIndex = Random.Range(0, 4);

        colorObjetivo = (PlayerController.ColorJugador)randomIndex;

        if (zonaRenderer != null)
            zonaRenderer.color = ObtenerColor(colorObjetivo);
    }

    private Color ObtenerColor(PlayerController.ColorJugador color)
    {
        switch (color)
        {
            case PlayerController.ColorJugador.Rojo:
                return Color.red;
            case PlayerController.ColorJugador.Azul:
                return Color.blue;
            case PlayerController.ColorJugador.Verde:
                return Color.green;
            case PlayerController.ColorJugador.Amarillo:
                return Color.yellow;
            default:
                return Color.white;
        }
    }
}
