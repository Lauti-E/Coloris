using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergiaUIManager : MonoBehaviour
{
    public UnityEngine.UI.Image barraEnergia;
    public PlayerController jugador;

    public float energiaActual;
    public float energiaMaxima;

    [Header("Vidas")]
    public List<UnityEngine.UI.Image> iconosVida;

    void Update()
    {
        barraEnergia.fillAmount = energiaActual / energiaMaxima;

        if (energiaActual <= 0)
        {
            energiaActual = 0;
        }
    }

    public void ActualizarContadorIntentos(int cantidad)
    {
        //Activar/Desactivar imágenes de vidas según los intentos restantes.
        for (int i = 0; i < iconosVida.Count; i++)
        {
            iconosVida[i].color = i < cantidad ? Color.white : Color.gray;
        }
    }
}
