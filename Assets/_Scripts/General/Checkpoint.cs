using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Sprite sprInactivo; //Aro hueco.
    public Sprite sprActivo; //Círculo.

    private SpriteRenderer spr;
    private bool activado = false;

    void Awake()
    {
        spr = GetComponent<SpriteRenderer>();
        spr.sprite = sprInactivo;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activado) return;

        PlayerController jugador = other.GetComponent<PlayerController>();

        if (jugador != null)
        {
            jugador.ActualizarCheckpoint(transform.position);

            spr.sprite = sprActivo;
            activado = true;
        }
    }
}
