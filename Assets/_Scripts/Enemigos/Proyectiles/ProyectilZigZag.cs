using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProyectilZigZag : MonoBehaviour
{
    [Header("Componentes Generales del Proyectil.")]
    [Tooltip("Velocidad del proyectil.")]
    public float velocidad = 6f;

    [Tooltip("Duración del proyectil.")]
    public float duracion = 5f;

    [Tooltip("Oscilación del proyectil.")]
    public float oscilacion = 20f;

    [Tooltip("Rapidéz de oscilación.")]
    public float velOscilacion = 5f;

    [Tooltip("Penalización de energía al jugador.")]
    public float penalizacionEnergia = 20f;

    private Vector2 dir = Vector2.left;
    private float tiempoInicial;
    private Vector3 posInicial;

    void Start()
    {
        Destroy(gameObject, duracion);

        tiempoInicial = Time.time;
        posInicial = transform.position;
    }

    void Update()
    {
        float tiempo = Time.time - tiempoInicial;

        //Movimiento en X.
        Vector3 desplazamiento = dir * velocidad * Time.deltaTime;

        //Movimiento oscilante en Y.
        float offsetY = Mathf.Sin(tiempo * velOscilacion) * oscilacion * Time.deltaTime;

        transform.position += desplazamiento + new Vector3(0, offsetY, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            jugador.PerderEnergia(penalizacionEnergia);
            Destroy(gameObject);
        }

        if (other.CompareTag("Barrera"))
        {
            Destroy(gameObject);
        }
    }
}
