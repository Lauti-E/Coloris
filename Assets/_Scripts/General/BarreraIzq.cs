using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarreraIzq : MonoBehaviour
{
    public float vel = 0f; //Velocidad a la que avanza la barrera.
    public Transform jugador;

    private bool puedeMoverse = true;
    private CameraController camara;

    void Start()
    {
        camara = Camera.main.GetComponent<CameraController>();
    }

    void Update()
    {
        //Si la cámara está bloqueada, no mover la barrera.
        if (puedeMoverse && (camara == null || !camara.EstaBloqueada()))
        {
            //Mover la barrera hacia la derecha.
            transform.position += Vector3.right * vel * Time.deltaTime;
        }
    }

    public void ReposicionarEnCheckpoint(float posCheckpointX, float distanciaIzq, float delay = 2f)
    {
        StartCoroutine(ReposicionarCoroutine(posCheckpointX, distanciaIzq, delay));
    }

    private IEnumerator ReposicionarCoroutine(float posX, float distIzq, float delay)
    {
        puedeMoverse = false;

        //Reposicionamos a la izquierda del checkpoint.
        float nuevaPosX = posX - distIzq;
        transform.position = new Vector3(nuevaPosX, transform.position.y, transform.position.z);

        //Esperamos un tiempo.
        yield return new WaitForSeconds(delay);

        puedeMoverse = true;
    }
}
