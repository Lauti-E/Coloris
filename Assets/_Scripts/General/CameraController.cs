using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Componentes Generales de la cámara.")]
    [Tooltip("Objetivo a seguir (Luz).")]
    public Transform objetivo; //Objetivo a seguir (Luz).

    [Tooltip("Fondo del juego.")]
    public SpriteRenderer fondo; //Fondo del juego.

    [Tooltip("Tiempo de suavizado del movimiento de la cámara.")]
    public float smoothTime = 0.3f; //Tiempo de suavizado del movimiento de la cámara.

    [Header("Bloqueo de la Cámara.")]
    [Tooltip("Posición en X que se bloquea la cámara.")]
    public float bloqueoX = 162.05f;

    [Tooltip("Posición en Y que se bloquea la cámara.")]
    public float bloqueoY = 0f;

    [Tooltip("Posición fija de la cámara cuando se bloquea.")]
    public Vector3 posBloqueada;

    private bool estaBloquada = false;
    private bool moviendoABloqueo = false;

    private Vector3 vel = Vector3.zero; //Velocidad de la cámara.
    private float minX, maxX, minY, maxY; //Limites de la cámara.
    private float zOriginal; //Valor fijo en Z de la cámara.

    void Start()
    {
        zOriginal = transform.position.z;

        if (fondo != null)
        {
            CalcularLimites(); //Calculamos los límites de la cámara basados en el fondo.
        }
        else
        {
            Debug.LogWarning("No hay fondo asignado.");
        }
    }

    void LateUpdate()
    {
        Vector3 destino;

        if (moviendoABloqueo)
        {
            destino = new Vector3(bloqueoX, bloqueoY, zOriginal);

            //Interpolar suavemente hacia la posición bloqueada.
            Vector3 nuevaPos = Vector3.SmoothDamp(transform.position, destino, ref vel, smoothTime);

            //Si casi llega a la posición, considerar bloquearla.
            if (Vector3.Distance(transform.position, destino) < 0.05f)
            {
                nuevaPos = destino;

                moviendoABloqueo = false;
                estaBloquada = true;

                vel = Vector3.zero; //Resetear velocidad.
            }

            //Aplicar límites.
            nuevaPos.x = Mathf.Clamp(nuevaPos.x, minX, maxX);
            nuevaPos.y = Mathf.Clamp(nuevaPos.y, minY, maxY);

            transform.position = nuevaPos;
        }
        else if (!estaBloquada && objetivo != null)
        {
            //Posición deseada.
            destino = new Vector3(objetivo.position.x, objetivo.position.y, zOriginal);

            //Suavizado hacia la posición del objetivo.
            Vector3 nuevaPos = Vector3.SmoothDamp(transform.position, destino, ref vel, smoothTime);

            //Aplicar límites.
            nuevaPos.x = Mathf.Clamp(nuevaPos.x, minX, maxX);
            nuevaPos.y = Mathf.Clamp(nuevaPos.y, minY, maxY);

            transform.position = nuevaPos;
        }
    }

    void CalcularLimites()
    {
        Bounds bounds = fondo.bounds; //Obtenemos los límites del fondo.

        Camera cam = Camera.main; //Obtenemos la cámara principal.

        float alturaCamara = cam.orthographicSize * 2; //Altura de la cámara.
        float anchoCamara = alturaCamara * cam.aspect; //Ancho de la cámara.

        minX = bounds.min.x + anchoCamara / 2; //Límite mínimo en X.
        maxX = bounds.max.x - anchoCamara / 2; //Límite máximo en X.
        minY = bounds.min.y + alturaCamara / 2; //Límite mínimo en Y.
        maxY = bounds.max.y - alturaCamara / 2; //Límite máximo en Y.
    }

    public void ForzarPosicion(Vector3 pos)
    {
        Vector3 nuevaPos = new Vector3(
            Mathf.Clamp(pos.x, minX, maxX),
            Mathf.Clamp(pos.y, minY, maxY),
            zOriginal
        );

        transform.position = nuevaPos;
        vel = Vector3.zero;
    }

    public void BloquearCamara(Vector3 posicionBloqueada)
    {
        posBloqueada = new Vector3(posicionBloqueada.x, posicionBloqueada.y, zOriginal);

        moviendoABloqueo = true;
        estaBloquada = false;
    }

    public void DesbloquearCamara()
    {
        moviendoABloqueo = false;
        estaBloquada = false;
    }

    public bool EstaBloqueada()
    {
        return estaBloquada;
    }

    public Bounds ObtenerLimitesVisibles()
    {
        Camera cam = Camera.main;

        float alto = cam.orthographicSize * 2f;
        float ancho = alto * cam.aspect;

        Vector3 centro = transform.position;
        Vector3 size = new Vector3(ancho, alto, 0f);

        return new Bounds(centro, size);
    }
}
