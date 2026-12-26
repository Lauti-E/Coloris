using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proyectil : MonoBehaviour
{
    [Header("Componentes Generales del Proyectil.")]
    [Tooltip("Velocidad del proyectil.")]
    public float velocidad = 8f;

    [Tooltip("Duración del proyectil.")]
    public float duracion = 5f;

    [Tooltip("Tag que destruye al proyectil.")]
    public string tagBarrera = "Barrera";

    private Vector2 dirMov;

    public void Inicializar(Vector2 direccion)
    {
        dirMov = direccion;
        Destroy(gameObject, duracion);
    }

    void Update()
    {
        transform.Translate(dirMov * velocidad * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Impacto(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Impacto(collision.collider.gameObject);
    }

    private void Impacto(GameObject other)
    {
        //Destruirse al tocar barreras (por tag).
        if (other.CompareTag(tagBarrera))
        {
            Destroy(gameObject);
            return;
        }

        //Golpea al jugador, activa la ceguera y destruye el proyectil.
        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            FindObjectOfType<Ceguera>().ActivarOscuridad();

            Destroy(gameObject);
        }
    }

    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     PlayerController jugador = other.GetComponent<PlayerController>();
    //     BloqueBarrera barrera = other.GetComponent<BloqueBarrera>();

    //     //Si golpea al jugador.
    //     if (jugador != null)
    //     {
    //         FindObjectOfType<Ceguera>().ActivarOscuridad();

    //         Destroy(gameObject);
    //     }

    //     //Si golpea una barrera.
    //     if (barrera != null)
    //     {
    //         Destroy(gameObject);
    //     }
    // }
}
