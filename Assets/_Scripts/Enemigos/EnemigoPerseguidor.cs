using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemigoPerseguidor : MonoBehaviour
{
    [Header("Componentes Generales del Perseguidor.")]
    [Tooltip("Velocidad del enemigo.")]
    public float velocidad = 5f;

    [Tooltip("Rango de detección del enemigo.")]
    public float rangoDeteccion = 5f;

    [Tooltip("Penalización de daño.")]
    public float penalizacionEnergia = 15f;

    [Tooltip("Tiempo de cambio de color.")]
    public float tiempoColorNegro = 2f;

    [Tooltip("Tiempo en que el enemigo se queda quieto después de golpear al jugador.")]
    public float tiempoEspera = 1f;

    [Tooltip("Referencia al Jugador.")]
    public Transform objetivo;

    private Rigidbody2D rb;
    private Vector2 posInicial;
    private bool enCooldown = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        posInicial = rb.position;
    }

    void FixedUpdate()
    {
        if (objetivo == null || enCooldown) return;

        //Calculamos distancia.
        float distancia = Vector2.Distance(transform.position, objetivo.position);

        //Raycast hacia el jugador.
        RaycastHit2D hit = Physics2D.Raycast(transform.position,
                                            (objetivo.position - transform.position).normalized,
                                            rangoDeteccion, LayerMask.GetMask("Barrera", "Player"));

        bool hayLineaVista = false;

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            //Si el primer objeto que toca el raycast es el jugador, hay visió directa.
            hayLineaVista = true;
        }

        //Si está en rango y hay visión, perseguir.
        if (distancia <= rangoDeteccion && hayLineaVista)
        {
            //Persigue al jugador.
            Vector2 dir = (objetivo.position - transform.position).normalized;
            Vector2 nuevaPos = rb.position + dir * velocidad * Time.fixedDeltaTime;

            rb.MovePosition(nuevaPos);
        }
        else
        {
            //Si no persigue, volver suavemente a la posición inicial.
            Vector2 dirInicio = (posInicial - rb.position).normalized;
            float distanciaInicio = Vector2.Distance(rb.position, posInicial);

            if (distanciaInicio > 0.05f) //Umbral para detenerse cerca de la posición inicial.
            {
                Vector2 nuevaPos = rb.position + dirInicio * velocidad * Time.fixedDeltaTime;
                rb.MovePosition(nuevaPos);
            }
            else
            {
                rb.velocity = Vector2.zero; //Detenerse al llegar.
            }
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        PlayerController jugador = other.gameObject.GetComponent<PlayerController>();

        if (jugador != null)
        {
            jugador.PerderEnergia(penalizacionEnergia);
            StartCoroutine(CambiarColorTemporal(jugador));

            StartCoroutine(Cooldown());
        }
    }

    private IEnumerator CambiarColorTemporal(PlayerController jugador)
    {
        jugador.puedeCambiarColor = false;
        jugador.CambiarColorDesdeBloque(PlayerController.ColorJugador.Negro);

        yield return new WaitForSeconds(tiempoColorNegro);

        jugador.CambiarColorDesdeBloque(PlayerController.ColorJugador.Blanco);
        jugador.puedeCambiarColor = true;
    }

    private IEnumerator Cooldown()
    {
        enCooldown = true;

        rb.velocity = Vector2.zero;

        yield return new WaitForSeconds(tiempoEspera);

        enCooldown = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}
