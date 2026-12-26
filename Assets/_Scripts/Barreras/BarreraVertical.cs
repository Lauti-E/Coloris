using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarreraVertical : MonoBehaviour
{
    public float intervalo = 3f; //Intervalo de tiempo para cambiar el color del bloque.

    private BloqueBarrera[] bloquesGenerados;
    private PlayerController.ColorJugador[] coloresDisponibles;

    void Start()
    {
        bloquesGenerados = GetComponentsInChildren<BloqueBarrera>(); //Obtener todos los bloquesGenerados de barrera hijos.

        //Excluir el color blanco.
        List<PlayerController.ColorJugador> listaColores = new List<PlayerController.ColorJugador>
        ((PlayerController.ColorJugador[])System.Enum.GetValues(typeof(PlayerController.ColorJugador)));

        listaColores.Remove(PlayerController.ColorJugador.Blanco);
        coloresDisponibles = listaColores.ToArray(); //Convertir la lista a un array.

        StartCoroutine(CambiarColor()); //Iniciar la corrutina para cambiar el color de los bloquesGenerados.
    }

    IEnumerator CambiarColor()
    {
        while (true)
        {
            CambiarColores();

            yield return new WaitForSeconds(intervalo); //Esperar el intervalo de tiempo antes de cambiar el color nuevamente.
        }
    }

    void CambiarColores()
    {
        PlayerController.ColorJugador colorAnterior = PlayerController.ColorJugador.Blanco;

        foreach (var bloque in bloquesGenerados)
        {
            PlayerController.ColorJugador nuevoColor;

            int intentos = 0; //Evitar repetir el color anterior *entre bloquesGenerados consecutivos* Y el color actual del bloque.

            do
            {
                nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)]; //Elegir un color aleatorio de los disponibles.
                intentos++;
            }
            while ((nuevoColor == colorAnterior || nuevoColor == bloque.colorBloque) && intentos < 10); //Asegurarse de que el nuevo color sea diferente al anterior.

            colorAnterior = nuevoColor;

            bloque.ConfigurarColor(nuevoColor); //Configurar el color del bloque.
        }
    }
}
