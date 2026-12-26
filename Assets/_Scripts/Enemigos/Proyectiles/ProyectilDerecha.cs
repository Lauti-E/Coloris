using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProyectilDerecha : MonoBehaviour
{
    [Header("Componentes Generales del Proyectil.")]
    [Tooltip("Velocidad del proyectil.")]
    public float velocidad = 6f;

    [Tooltip("Duración del proyectil.")]
    public float duracion = 5f;

    [Tooltip("Cantidad de energía que se le quita al jugador.")]
    public float penalizacionEnergia = 15f;

    private Vector2 dir; //Dirección del proyectil.

    void Start()
    {
        Destroy(gameObject, duracion); //Destruir automáticamnente después de un tiempo.
        dir = Vector2.left; //Hacia la izquierda.
    }

    void Update()
    {
        transform.Translate(dir * velocidad * Time.deltaTime, Space.World);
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

        //Destruir si choca con una barrera.
        if (other.CompareTag("Barrera"))
        {
            Destroy(gameObject);
        }
    }
}
