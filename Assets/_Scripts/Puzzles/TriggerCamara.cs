using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCamara : MonoBehaviour
{
    public enum TipoTrigger { Bloqueo, Desbloqueo }
    public TipoTrigger tipo;

    public Transform posicionBloqueo; //Solo para bloqueo.

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        CameraController cam = Camera.main.GetComponent<CameraController>();

        if (cam == null) return;

        if(tipo == TipoTrigger.Bloqueo && posicionBloqueo != null)
        {
            cam.BloquearCamara(posicionBloqueo.position);
        }
        else if(tipo == TipoTrigger.Desbloqueo)
        {
            cam.DesbloquearCamara();
        }
    }
}
