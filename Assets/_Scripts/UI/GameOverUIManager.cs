using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUIManager : MonoBehaviour
{
    public GameObject panelGameOver;

    public void MostrarGameOver()
    {
        panelGameOver.SetActive(true);
        Time.timeScale = 0f; //Pausar el juego.
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f; //Reanudar tiempo.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
