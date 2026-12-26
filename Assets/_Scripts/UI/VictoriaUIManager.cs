using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoriaUIManager : MonoBehaviour
{
    public GameObject panelVictoria;

    public void MostrarVictoria()
    {
        panelVictoria.SetActive(true);
        Time.timeScale = 0f; //Pausar el juego.
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f; //Reanudar el juego.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
