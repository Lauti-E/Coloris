using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarreraRebotante : MonoBehaviour
{
    public SpriteRenderer fondo; //Fondo para calcular límites.
    public float velocidad = 3f; //Velocidad de la barrera.

    private float minY;
    private float maxY;
    private int direccion = 1; //1 Sube, -1 Baja.

    void Start()
    {
        if (fondo != null)
        {
            Bounds bounds = fondo.bounds;
            float altoBarrera = GetComponent<SpriteRenderer>().bounds.size.y / 2f;

            minY = bounds.min.y + altoBarrera;
            maxY = bounds.max.y - altoBarrera;
        }
    }

    void Update()
    {
        transform.Translate(Vector2.up * direccion * velocidad * Time.deltaTime);

        //Cambiar la dirección en los límites.
        if (transform.position.y >= maxY)
        {
            direccion = -1;
        }
        else if (transform.position.y <= minY)
        {
            direccion = 1;
        }
    }
}
