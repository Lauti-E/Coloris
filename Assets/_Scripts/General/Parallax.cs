using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float parallax = 0.5f; //Factor de parallax.

    private Vector3 posInicial; //Posición inicial del objeto.
    private Transform cam; //Transform de la cámara.
    private Vector3 ultimaPosCamara; //Última posición de la cámara.

    void Start()
    {
        cam = Camera.main.transform; //Obtenemos el transform de la cámara principal.
        posInicial = transform.position; //Guardamos la posición inicial del objeto.
        ultimaPosCamara = cam.position; //Guardamos la última posición de la cámara.
    }

    void LateUpdate()
    {
        Vector3 deltaCamara = cam.position - ultimaPosCamara; //Calculamos el desplazamiento de la cámara.

        //Mover la capa solo en X, proporcional al factor.
        transform.position += new Vector3(deltaCamara.x * parallax, 0f, 0f);

        ultimaPosCamara = cam.position; //Actualizamos la última posición de la cámara.
    }
}
