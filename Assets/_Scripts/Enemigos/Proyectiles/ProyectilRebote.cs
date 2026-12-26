using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProyectilRebote : MonoBehaviour
{
    [Header("Componentes Generales del Proyectil.")]
    [Tooltip("Velocidad en X.")]
    public float velX = 6f;

    [Tooltip("Velocidad en Y.")]
    public float velY = 15f;

    [Tooltip("Duración del proyectil.")]
    public float duracion = 8f;

    [Tooltip("Penalización de energía del jugador.")]
    public float penalizacionEnergia = 20f;

    [Header("Límites de Rebote.")]
    [Tooltip("Límite superior del rebote.")]
    public float limSuperior = 9.5f;

    [Tooltip("Límite inferior del rebote.")]
    public float limInferior = -9.5f;

    private Vector2 dir;

    void Start()
    {
        dir = new Vector2(-1, 1).normalized;
        Destroy(gameObject, duracion);
    }

    void Update()
    {
        //Movimiento.
        transform.Translate(new Vector2(dir.x * velX, dir.y * velY) * Time.deltaTime);

        //Rebote en los límites Y.
        if (transform.position.y >= limSuperior)
        {
            dir.y = -Mathf.Abs(dir.y); //Hacia abajo.
        }
        else if (transform.position.y <= limInferior)
        {
            dir.y = Mathf.Abs(dir.y); //Hacia arriba.
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //Si golpea al jugador.
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            jugador.PerderEnergia(penalizacionEnergia);
            Destroy(gameObject);
        }

        //Si golpea con una barrea.
        if (other.CompareTag("Barrera"))
        {
            Destroy(gameObject);
        }
    }
}
