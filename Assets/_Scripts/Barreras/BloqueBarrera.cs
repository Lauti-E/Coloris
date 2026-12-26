using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloqueBarrera : MonoBehaviour
{
    [Header("Componentes Generales.")]
    [Tooltip("Color del bloque.")]
    public PlayerController.ColorJugador colorBloque;

    [Tooltip("Propiedad para acceder al color actual del bloque.")]
    public PlayerController.ColorJugador ColorActual => colorBloque;

    [Tooltip("Cantidad de penalización de energía al jugador.")]
    public float penalizacionEnergia = 10f;

    private PlayerController luz; //Componente PlayerController de la escena, utilizado para verificar el color del jugador.
    private SpriteRenderer spr; //Componente SpriteRenderer del bloque, utilizado para cambiar el color.
    private BoxCollider2D col; //Componente BoxCollider2D del bloque, utilizado para detectar colisiones.

    void Start()
    {
        luz = FindObjectOfType<PlayerController>(); //Obtenemos el componente PlayerController de la escena.
    }

    void Awake()
    {
        spr = GetComponent<SpriteRenderer>(); //Obtenemos el componente SpriteRenderer del bloque.
        col = GetComponent<BoxCollider2D>(); //Obtenemos el componente BoxCollider2D del bloque.

        luz = FindObjectOfType<PlayerController>();
    }

    public void ConfigurarColor(PlayerController.ColorJugador nuevoColor)
    {
        colorBloque = nuevoColor; //Asignamos el nuevo color al bloque.

        StopAllCoroutines(); //Detenemos cualquier corutina de cambio de color en curso.
        StartCoroutine(TransicionColor(nuevoColor)); //Iniciamos la corutina para cambiar el color del bloque.
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            if (jugador.colorActual == colorBloque)
            {
                jugador.BloquearMovimiento(false);
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador == null)
            return;

            //Si el jugador está penalizado, no puede atravesar ningún bloque de barrera.
            if (!jugador.puedeCambiarColor || jugador.colorActual != colorBloque)
            {
                jugador.BloquearMovimiento(true);

                Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();

                if (rb != null)
                {
                    Vector2 dir = (jugador.transform.position - transform.position).normalized;

                    jugador.Empujar(dir, 0.5f, 0.5f); //Empujamos al jugador en la dirección opuesta al bloque.
                }

                jugador.PerderEnergia(penalizacionEnergia);
            }
            else
            {
                jugador.BloquearMovimiento(false); //Si el color del jugador coincide con el del bloque, permitimos el movimiento.
            }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            jugador.BloquearMovimiento(false);
        }
    }

    IEnumerator DesbloquearLuego(PlayerController jugador, float tiempo)
    {
        yield return new WaitForSeconds(tiempo);

        jugador.BloquearMovimiento(false);
    }

    IEnumerator TransicionColor(PlayerController.ColorJugador nuevoColor)
    {
        Color colorInicial = spr.color;
        Color colorFinal = ObtenerColor(nuevoColor);

        float duracion = 0.2f; //Duración de la transición en segundos.
        float tiempo = 0f; //Tiempo transcurrido.

        colorBloque = nuevoColor; //Actualizamos el color del bloque.

        while (tiempo < duracion)
        {
            spr.color = Color.Lerp(colorInicial, colorFinal, tiempo / duracion);
            tiempo += Time.deltaTime; //Incrementamos el tiempo transcurrido.

            if (luz != null)
            {
                Collider2D colJugador = luz.GetComponent<Collider2D>();
                Collider2D colBloque = GetComponent<Collider2D>();

                if (colJugador != null && colBloque != null && colBloque.IsTouching(colJugador))
                {
                    luz.CambiarColorDesdeBloque(colorBloque);
                }
            }

            yield return null; //Esperamos un frame antes de continuar.
        }

        spr.color = colorFinal; //Aseguramos que el color final se aplique al final de la transición.
    }

    Color ObtenerColor(PlayerController.ColorJugador color)
    {
        switch (color)
        {
            case PlayerController.ColorJugador.Rojo:
                return new Color(1f, 0.35f, 0.25f); //Rojo pastel.
            case PlayerController.ColorJugador.Azul:
                return new Color(0.45f, 0.48f, 1f); //Azul pastel.
            case PlayerController.ColorJugador.Verde:
                return new Color(0.50f, 1f, 0.50f); //Verde pastel.
            case PlayerController.ColorJugador.Amarillo:
                return new Color(1f, 1f, 0.55f); //Amarillo pastel.
            case PlayerController.ColorJugador.Naranja:
                return new Color(1f, 0.60f, 0.35f); //Naranja pastel.
            case PlayerController.ColorJugador.Marron:
                return new Color(0.60f, 0.38f, 0.22f); //Marrón pastel.
            case PlayerController.ColorJugador.Rosa:
                return new Color(1f, 0.50f, 0.70f); //Rosa pastel.
            case PlayerController.ColorJugador.Cyan:
                return new Color(0.55f, 1f, 1f); //Cyan pastel.
            case PlayerController.ColorJugador.Negro:
                return new Color(0.28f, 0.28f, 0.28f); //Negro suavizado.
            default:
                return Color.white; //Color por defecto si no coincide con ninguno.
        }
    }

    public IEnumerator CambiarColorSuavemente(PlayerController.ColorJugador nuevoColor, float duracion)
    {
        Color colorInicio = spr.color; //Color inicial del bloque.
        Color colorFinal = ObtenerColor(nuevoColor); //Color final del bloque.

        float tiempo = 0f; //Tiempo transcurrido.

        while (tiempo < duracion)
        {
            float t = tiempo / duracion; //Proporción del tiempo transcurrido.

            spr.color = Color.Lerp(colorInicio, colorFinal, t); //Interpolamos entre el color inicial y el final.

            tiempo += Time.deltaTime; //Incrementamos el tiempo transcurrido.

            yield return null; //Esperamos un frame antes de continuar.
        }

        spr.color = colorFinal; //Aseguramos que el color final se aplique al final de la transición.
        colorBloque = nuevoColor; //Actualizamos el color del bloque.
    }
}
