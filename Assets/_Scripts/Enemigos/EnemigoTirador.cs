using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemigoTirador : MonoBehaviour
{
    [Header("Componentes Generales del Tirador.")]
    [Tooltip("Rango de detección.")]
    public float rangoDeteccion = 8f;

    [Tooltip("Cadencia de disparo.")]
    public float cadenciaDisparo = 1f;

    [Tooltip("Prefab del proyectil.")]
    public GameObject prefabProyectil;

    [Tooltip("Punto de disparo.")]
    public Transform puntoDisparo;

    [Tooltip("Referencia al jugador.")]
    public Transform objetivo;

    [Tooltip("Capas que bloquean la visión del enemigo.")]
    public LayerMask capaObstaculos;

    private float tiempoProximoDisparo;

    void Update()
    {
        if (objetivo != null)
        {
            float distancia = Vector2.Distance(transform.position, objetivo.position);

            if (distancia <= rangoDeteccion)
            {
                //Raycast para verificar si hay visión clara del jugador.
                Vector2 dir = (objetivo.position - puntoDisparo.position).normalized;
                RaycastHit2D hit = Physics2D.Raycast(puntoDisparo.position, dir, distancia, capaObstaculos);

                //Si NO golpea ningún obstáculo, significa que el jugador está visible.
                if (hit.collider == null)
                {
                    if (Time.time >= tiempoProximoDisparo)
                    {
                        Disparar();
                        tiempoProximoDisparo = Time.time + cadenciaDisparo;
                    }
                }
            }
        }
    }

    void Disparar()
    {
        //Instanciar el proyectil.
        GameObject proyectil = Instantiate(prefabProyectil, puntoDisparo.position, Quaternion.identity);

        //Calculamos dirección hacia el jugador.
        Vector2 dir = (objetivo.position - puntoDisparo.position).normalized;

        //Le pasamos la dirección al script del proyectil.
        proyectil.GetComponent<Proyectil>().Inicializar(dir);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}
