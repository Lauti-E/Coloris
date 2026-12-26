using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarreraHorizontal : MonoBehaviour
{
    [Header("Configuración General")]
    public int bloques = 5; //Cantidad de bloques por barrera.
    public float largoTotal = 10f; //Largo total de la barrera.
    public float intervaloCambioColor = 3f; //Intervalo de tiempo para cambiar el color de los bloques.
    public bool esTrampa = false; //Indica si la barrera es una trampa.

    public GameObject prefabBloque; //Prefab del bloque barrera.

    private BloqueBarrera[] bloquesGenerados; //Array para almacenar los bloques generados.
    private PlayerController.ColorJugador[] coloresDisponibles; //Array de colores disponibles.

    void Start()
    {
        GenerarBloques(); //Generar los bloques de barrera al iniciar.
        StartCoroutine(CambiarColores()); //Iniciar la corrutina para cambiar el color de los bloques.
    }

    void GenerarBloques()
    {
        float anchoBloque = largoTotal / bloques; //Calcular el ancho de cada bloque.

        //Obtener los colores disponibles (excluyendo blanco y negro).
        List<PlayerController.ColorJugador> listaColores = new List<PlayerController.ColorJugador>
        ((PlayerController.ColorJugador[])System.Enum.GetValues(typeof(PlayerController.ColorJugador)));

        listaColores.Remove(PlayerController.ColorJugador.Blanco); //Excluir el color blanco.
        listaColores.Remove(PlayerController.ColorJugador.Negro); //Excluir el color negro.
        coloresDisponibles = listaColores.ToArray(); //Convertir la lista a un array.

        bloquesGenerados = new BloqueBarrera[bloques]; //Inicializar el array de bloques generados.

        PlayerController.ColorJugador colorAnterior = PlayerController.ColorJugador.Blanco; //Color anterior para evitar repeticiones.

        for (int i = 0; i < bloques; i++)
        {
            PlayerController.ColorJugador nuevoColor;

            do
            {
                nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)]; //Elegir un color aleatorio de los disponibles.
            } while (nuevoColor == colorAnterior); //Asegurarse de que el nuevo color sea diferente al anterior.

            colorAnterior = nuevoColor; //Actualizar el color anterior.

            Vector3 pos = new Vector3(transform.position.x + (i * anchoBloque) + (anchoBloque / 2), transform.position.y, 0);
            GameObject bloque = Instantiate(prefabBloque, pos, Quaternion.identity, this.transform); //Instanciar el bloque barrera.
            bloque.transform.localScale = new Vector3(anchoBloque, 1f, 1f); //Escalar el bloque barrera al ancho calculado.

            BloqueBarrera bloqueScript = bloque.GetComponent<BloqueBarrera>();
            bloqueScript.ConfigurarColor(nuevoColor); //Configurar el color del bloque barrera.
            bloquesGenerados[i] = bloqueScript; //Almacenar el bloque en el array.
        }
    }

    IEnumerator CambiarColores()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloCambioColor); //Esperar el intervalo de tiempo antes de cambiar el color nuevamente.

            PlayerController.ColorJugador[] coloresPlaneados = new PlayerController.ColorJugador[bloquesGenerados.Length];

            int indiceBloqueTrampa = esTrampa ? Random.Range(0, bloquesGenerados.Length) : -1; //Índice del bloque trampa, si es que hay uno.

            for (int i = 0; i < bloquesGenerados.Length; i++)
            {
                var bloque = bloquesGenerados[i]; //Obtener el bloque barrera actual.
                var colorActual = bloque.ColorActual; //Obtener el color actual del bloque.

                PlayerController.ColorJugador nuevoColor; //Variable para almacenar el nuevo color.

                int intentos = 0; //Contador de intentos para evitar ciclos infinitos.

                do
                {
                    nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)]; //Elegir un nuevo color aleatorio.
                    intentos++;
                } while ((nuevoColor == colorActual || (i > 0 && nuevoColor == coloresPlaneados[i - 1])) && intentos < 10);

                coloresPlaneados[i] = nuevoColor; //Almacenar el nuevo color en el array de colores planeados.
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
                } while ((colorReal == colorFalso) ||
                    (indiceBloqueTrampa > 0 && colorReal == coloresPlaneados[indiceBloqueTrampa - 1]) ||
                    (indiceBloqueTrampa < bloquesGenerados.Length - 1 && colorReal == coloresPlaneados[indiceBloqueTrampa + 1]) &&
                    intentos < 10);

                coloresPlaneados[indiceBloqueTrampa] = colorReal; //Asignar el color real al bloque trampa.

                for (int i = 0; i < bloques; i++)
                {
                    if (i == indiceBloqueTrampa)
                        StartCoroutine(CambiarColorTrampa(bloquesGenerados[i], colorFalso, colorReal, intervaloCambioColor));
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
}
