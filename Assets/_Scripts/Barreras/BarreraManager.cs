using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarreraManager : MonoBehaviour
{
    [Header("Configuración de la Barrera")]
    [Tooltip("Cantidad de bloques en la barrera.")]
    public int bloques = 0;

    [Tooltip("Cambio de color cada cierto tiempo.")]
    public float cambioColorCada = 0f;

    [Tooltip("Indica si la barrera es trampa.")]
    public bool esTrampa = false;

    [Tooltip("Cantidad de bloques trampa en la barrera.")]
    public int cantidadTrampas = 0;

    [Tooltip("Indica si la barrera es negra.")]
    public bool esNegra = false;

    private BloqueBarrera[] bloquesGenerados; //Array para almacenar los bloques generados.
    private PlayerController.ColorJugador[] coloresDisponibles; //Array de colores disponibles.

    public void GenerarBloques(GameObject prefabBloque, SpriteRenderer fondo)
    {
        float altoFondo = fondo.bounds.size.y; //Obtener el alto del fondo.
        float alturaBloque = altoFondo / bloques; //Calcular la altura de cada bloque.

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

            if (esNegra)
            {
                nuevoColor = PlayerController.ColorJugador.Negro;
            }
            else
            {
                do
                {
                    nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)]; //Elegir un color aleatorio de los disponibles.
                } while (nuevoColor == colorAnterior); //Asegurarse de que el nuevo color sea diferente al anterior.   
            }

            colorAnterior = nuevoColor; //Actualizar el color anterior.

            Vector3 pos = new Vector3(transform.position.x, fondo.bounds.min.y + (i * alturaBloque) + (alturaBloque / 2), 0);
            GameObject bloque = Instantiate(prefabBloque, pos, Quaternion.identity, this.transform); //Instanciar el bloque barrera.
            bloque.transform.localScale = new Vector3(1f, alturaBloque, 1f); //Escalar el bloque barrera a la altura calculada.

            BloqueBarrera bloqueScript = bloque.GetComponent<BloqueBarrera>();
            bloqueScript.ConfigurarColor(nuevoColor); //Configurar el color del bloque barrera.
            bloquesGenerados[i] = bloqueScript; //Almacenar el bloque en el array.
        }
        StartCoroutine(CambiarColores()); //Iniciar la corrutina para cambiar el color de los bloques.
    }

    IEnumerator CambiarColores()
    {
        if (esNegra)
            yield break;

        while (true)
        {
            yield return new WaitForSeconds(cambioColorCada); //Esperar el intervalo de tiempo antes de cambiar el color nuevamente.

            PlayerController.ColorJugador[] coloresPlaneados = new PlayerController.ColorJugador[bloquesGenerados.Length];

            //Seleccionar múltiples trampas si corresponde.
            HashSet<int> indicesTrampas = new HashSet<int>();

            if (esTrampa)
            {
                int trampasAColocar = Mathf.Min(cantidadTrampas, bloquesGenerados.Length);
                while (indicesTrampas.Count < trampasAColocar)
                {
                    indicesTrampas.Add(Random.Range(0, bloquesGenerados.Length));
                }
            }

            //Generar colores falsos para trampa.
            for (int i = 0; i < bloquesGenerados.Length; i++)
            {
                var bloque = bloquesGenerados[i]; //Obtener el bloque barrera actual.
                var colorActual = bloque.ColorActual; //Obtener el color actual del bloque.

                PlayerController.ColorJugador nuevoColor; //Variable para almacenar el nuevo color.
                int intentos = 0; //Contador de intentos para evitar ciclos infinitos.

                do
                {
                    nuevoColor = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)]; //Elegir un nuevo color aleatorio.
                    intentos++; //Incrementar el contador de intentos.

                } while ((nuevoColor == colorActual || (i > 0 && nuevoColor == coloresPlaneados[i - 1])) && intentos < 10);

                coloresPlaneados[i] = nuevoColor; //Almacenar el nuevo color en el array.
            }

            //Ajustar color real para trampa con bloques adyacentes.
            if (indicesTrampas.Count > 0)
            {
                foreach (int i in indicesTrampas)
                {
                    //Color inicial falso.
                    PlayerController.ColorJugador colorFalso = coloresPlaneados[i];
                    PlayerController.ColorJugador colorReal;
                    int intentosReales = 0; //Contador de intentos para el color real.

                    do
                    {
                        colorReal = coloresDisponibles[Random.Range(0, coloresDisponibles.Length)];
                        intentosReales++;
                    } while ((colorReal == colorFalso) ||
                    (i > 0 && colorReal == coloresPlaneados[i - 1]) ||
                    (i < coloresPlaneados.Length - 1 && colorReal == coloresPlaneados[i + 1]) && intentosReales < 20);

                    coloresPlaneados[i] = colorReal; //Actualizar el color planeado al color real.

                    StartCoroutine(CambiarColorTrampa(bloquesGenerados[i], colorFalso, colorReal, cambioColorCada));
                }

                for (int i = 0; i < bloquesGenerados.Length; i++)
                {
                    if (!indicesTrampas.Contains(i))
                    {
                        bloquesGenerados[i].ConfigurarColor(coloresPlaneados[i]); //Configurar el nuevo color del bloque barrera.
                    }
                }
            }
            else
            {
                for (int i = 0; i < bloquesGenerados.Length; i++)
                {
                    bloquesGenerados[i].ConfigurarColor(coloresPlaneados[i]); //Configurar el nuevo color del bloque barrera.
                }
            }
        }
    }

    IEnumerator CambiarColorTrampa(BloqueBarrera bloque, PlayerController.ColorJugador colorFalso, PlayerController.ColorJugador colorReal, float tiempoTotal)
    {
        float mitad = tiempoTotal / 2f; //Dividir el tiempo total en dos mitades.

        //Transición al color falso durante la primera mitad.
        yield return bloque.CambiarColorSuavemente(colorFalso, 0.25f); //Transición rápida.
        yield return new WaitForSeconds(mitad - 0.25f); //Mantener el color falso.

        //Transición al color real durante la segunda mitad.
        yield return bloque.CambiarColorSuavemente(colorReal, 0.25f); //Transición rápida.
        yield return new WaitForSeconds(mitad - 0.25f); //Mantener el color real.
    }

    public void ActivarBarreraNormal()
    {
        if (!esNegra) return; //Si ya está activa, no hacer nada.

        esNegra = false;

        //Iniciar la corrutina que cambia colores.
        StartCoroutine(CambiarColores());

        //Cambiar todos los bloques negros a colores normales inicialmente.
        List<PlayerController.ColorJugador> listaColores = new List<PlayerController.ColorJugador>
        ((PlayerController.ColorJugador[])System.Enum.GetValues(typeof(PlayerController.ColorJugador)));

        listaColores.Remove(PlayerController.ColorJugador.Blanco); //Excluir el color blanco.
        listaColores.Remove(PlayerController.ColorJugador.Negro); //Excluir el color negro.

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
    }
}
