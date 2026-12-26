using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarreraPersonalizadaV : MonoBehaviour
{
    [Header("Configuración General.")]
    public int bloques = 5;
    public float alturaTotal = 5f;
    public float intervalo = 3f;
    public bool esTrampa = false;
    public bool esNegra = false;

    public GameObject prefabBloque;

    private BloqueBarrera[] bloquesGenerados;
    private PlayerController.ColorJugador[] coloresDisponibles;

    void Start()
    {
        GenerarBloques();

        if (!esNegra)
            StartCoroutine(CambiarColores());
    }

    void GenerarBloques()
    {
        float altoBloque = alturaTotal / bloques;

        List<PlayerController.ColorJugador> listaColores = new List<PlayerController.ColorJugador>
        ((PlayerController.ColorJugador[])System.Enum.GetValues(typeof(PlayerController.ColorJugador)));

        listaColores.Remove(PlayerController.ColorJugador.Blanco);
        listaColores.Remove(PlayerController.ColorJugador.Negro);
        coloresDisponibles = listaColores.ToArray();

        bloquesGenerados = new BloqueBarrera[bloques];
        PlayerController.ColorJugador colorAnterior = PlayerController.ColorJugador.Blanco;

        for (int i = 0; i < bloques; i++)
        {
            PlayerController.ColorJugador nuevoColor;

            if (esNegra)
            {
                nuevoColor = PlayerController.ColorJugador.Negro;
            }
            else
            {
                do
                {
                    nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)];
                } while (nuevoColor == colorAnterior);
            }

            colorAnterior = nuevoColor;

            Vector3 pos = new Vector3(transform.position.x, transform.position.y + (i * altoBloque) + (altoBloque / 2), 0);
            GameObject bloque = Instantiate(prefabBloque, pos, Quaternion.identity, this.transform);
            bloque.transform.localScale = new Vector3(1f, altoBloque, 1f);

            BloqueBarrera bloqueScript = bloque.GetComponent<BloqueBarrera>();
            bloqueScript.ConfigurarColor(nuevoColor);
            bloquesGenerados[i] = bloqueScript;
        }
    }

    IEnumerator CambiarColores()
    {
        if (esNegra)
            yield break;

        while (true)
        {
            yield return new WaitForSeconds(intervalo); //Esperar el intervalo de tiempo antes de cambiar el color nuevamente.

            PlayerController.ColorJugador[] coloresPlaneados = new PlayerController.ColorJugador[bloquesGenerados.Length];

            int indiceBloqueTrampa = esTrampa ? Random.Range(0, bloquesGenerados.Length) : -1; //Índice del bloque trampa, si es que hay uno.

            PlayerController.ColorJugador colorAnterior = PlayerController.ColorJugador.Blanco;

            for (int i = 0; i < bloquesGenerados.Length; i++)
            {
                PlayerController.ColorJugador nuevoColor; //Variable para almacenar el nuevo color.
                int intentos = 0; //Contador de intentos para evitar ciclos infinitos.

                do
                {
                    nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)]; //Elegir un nuevo color aleatorio.
                    intentos++;
                } while ((nuevoColor == colorAnterior || nuevoColor == bloquesGenerados[i].ColorActual) && intentos < 10);

                coloresPlaneados[i] = nuevoColor; //Almacenar el nuevo color en el array de colores planeados.
                colorAnterior = nuevoColor;
            }

            if (indiceBloqueTrampa >= 0)
            {
                PlayerController.ColorJugador colorFalso = coloresPlaneados[indiceBloqueTrampa]; //Obtener el color planeado para el bloque trampa.
                PlayerController.ColorJugador colorReal; //Variable para almacenar el color real del bloque trampa.

                int intentos = 0; //Contador de intentos para evitar ciclos infinitos.

                do
                {
                    colorReal = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)];
                    intentos++;
                } while ((colorReal == colorFalso ||
                    (indiceBloqueTrampa > 0 && colorReal == coloresPlaneados[indiceBloqueTrampa - 1]) ||
                    (indiceBloqueTrampa < bloquesGenerados.Length - 1 && colorReal == coloresPlaneados[indiceBloqueTrampa + 1])) &&
                    intentos < 10);

                coloresPlaneados[indiceBloqueTrampa] = colorReal; //Asignar el color real al bloque trampa.

                for (int i = 0; i < bloques; i++)
                {
                    if (i == indiceBloqueTrampa)
                        StartCoroutine(CambiarColorTrampa(bloquesGenerados[i], colorFalso, colorReal, intervalo));
                    else
                        bloquesGenerados[i].ConfigurarColor(coloresPlaneados[i]); //Configurar el color del bloque barrera.
                }
            }
            else
            {
                for (int i = 0; i < bloquesGenerados.Length; i++)
                {
                    bloquesGenerados[i].ConfigurarColor(coloresPlaneados[i]); //Configurar el color del bloque barrera.
                }
            }
        }
    }

    IEnumerator CambiarColorTrampa(BloqueBarrera bloque, PlayerController.ColorJugador colorFalso, PlayerController.ColorJugador colorReal, float tiempo)
    {
        float mitad = tiempo / 2f; //Mitad del tiempo para la transición.

        yield return bloque.CambiarColorSuavemente(colorFalso, 0.25f);
        yield return new WaitForSeconds(mitad - 0.25f); //Esperar la mitad del tiempo menos el tiempo de cambio de color.
        yield return bloque.CambiarColorSuavemente(colorReal, 0.25f); //Cambiar al color real suavemente.
        yield return new WaitForSeconds(mitad - 0.25f); //Esperar la otra mitad del tiempo menos el tiempo de cambio de color.
    }

    public void ActivarBarreraNormal()
    {
        if (!esNegra) return;

        esNegra = false;

        List<PlayerController.ColorJugador> listaColores = new List<PlayerController.ColorJugador>
        ((PlayerController.ColorJugador[])System.Enum.GetValues(typeof(PlayerController.ColorJugador)));

        listaColores.Remove(PlayerController.ColorJugador.Blanco);
        listaColores.Remove(PlayerController.ColorJugador.Negro);

        PlayerController.ColorJugador colorAnterior = PlayerController.ColorJugador.Blanco;

        for (int i = 0; i < bloquesGenerados.Length; i++)
        {
            PlayerController.ColorJugador nuevoColor;

            do
            {
                nuevoColor = listaColores[Random.Range(0, listaColores.Count)];
            } while (nuevoColor == colorAnterior);

            colorAnterior = nuevoColor;

            bloquesGenerados[i].ConfigurarColor(nuevoColor);
        }

        StartCoroutine(CambiarColores());
    }
}
