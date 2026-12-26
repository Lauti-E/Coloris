using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorBarreras : MonoBehaviour
{
    public GameObject prefabBloqueBarrera; //Prefab del bloque barrera.
    public SpriteRenderer fondo; //SpriteRenderer del fondo donde se generarán los bloques.

    void Start()
    {
        foreach (Transform hijo in transform)
        {
            BarreraManager barrera = hijo.GetComponent<BarreraManager>();

            if (barrera != null)
            {
                barrera.GenerarBloques(prefabBloqueBarrera, fondo); //Generar bloques de barrera en el hijo.
            }
        }
    }
}
