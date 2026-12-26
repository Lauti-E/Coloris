using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemigoDerecha : MonoBehaviour
{
    [Header("Vida del Enemigo.")]
    [Tooltip("Cantidad de vida del enemigo.")]
    public float vida = 100f;

    [SerializeField]
    private float vidaMax;

    [Tooltip("Barra de vida del enemigo.")]
    public BarraVidaEnemigo barraVida;

    [Header("Movimiento Vertical Aleatorio")]
    [Tooltip("Límite inferior de movimiento.")]
    public float rangoMinY = -9.5f;

    [Tooltip("Límite superior de movimiento.")]
    public float rangoMaxY = 9.5f;

    [Tooltip("Tiempo entre cambios de posición.")]
    public float tiempoCambioY = 1f;

    [Tooltip("Velocidad de desplazamiento en Y.")]
    public float velY = 10f;

    [Header("Disparo")]
    [Tooltip("Prefab del proyectil normal.")]
    public GameObject prefabProyectilNormal;

    [Tooltip("Prefab del proyectil en Zig-Zag.")]
    public GameObject prefabProyectilZigZag;

    [Tooltip("Prefab del proyectil que rebota.")]
    public GameObject prefabProyectilRebotante;

    [Tooltip("Punto de disparo (posición desde donde salen los proyectiles).")]
    public Transform puntoDisparo;

    [Tooltip("Cadencia de disparo en segundos.")]
    public float cadenciaDisparo = 1.5f;

    [Tooltip("Cantidad de disparos normales antes de usar habilidad.")]
    public int disparosAntesHabilidad = 5;

    [Header("División del Enemigo.")]
    [Tooltip("Prefab del enemigo para generar clones.")]
    public GameObject prefabEnemigo;

    [Tooltip("Número máximo de veces que puede dividirse.")]
    public int numDivisiones = 1;

    [Tooltip("Escala del enemigo tras dividirse.")]
    public float factorEscalaDivision = 0.5f;

    [Header("Configuración de los Clones.")]
    [Tooltip("Separación vertical de los clones al dividirse.")]
    public float offsetY = 3f;

    [Tooltip("Cadencia de disparo de los clones.")]
    public float cadenciaDisparoClon = 1f;

    [Tooltip("Factor de escala de los proyectiles del clon.")]
    public float factorProyectilClon = 0.5f;

    [Tooltip("Posición X manual para los clones.")]
    public float posXClon1 = 173.775f;
    public float posXClon2 = 173.775f;

    [Tooltip("Indica si el enemigo es un clon.")]
    public bool esClon = false;

    [Header("Zona de Energía.")]
    [Tooltip("Prefab de la zona de energía que va a aparecer.")]
    public GameObject prefabZonaEnergia;

    [Tooltip("Posición donde se va a mostrar la zona de energía.")]
    public Vector3 posZonaEnergia;

    private float tiempoProximoDisparo;
    private float siguienteMovimiento;
    private float targetY;
    private int contadorDisparos = 0;
    private static int clonesVivos = 0;

    void Start()
    {
        vidaMax = vida;

        barraVida.ActualizarBarraVida(vida, vidaMax);

        siguienteMovimiento = Time.time + tiempoCambioY;
        targetY = transform.position.y;
    }

    void Update()
    {
        //Moverse hacia la posición Y objetivo.
        float y = Mathf.MoveTowards(transform.position.y, targetY, velY * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, y, transform.position.y);

        //Cada cierto tiempo, elegir un nuevo Y aleatorio dentro del rango.
        if (Time.time >= siguienteMovimiento)
        {
            targetY = Random.Range(rangoMinY, rangoMaxY);
            siguienteMovimiento = Time.time + tiempoCambioY;
        }

        //Disparo.
        if (Time.time >= tiempoProximoDisparo)
        {
            contadorDisparos++;

            if (!esClon)
            {
                if (contadorDisparos >= disparosAntesHabilidad)
                {
                    DispararHabilidad();
                    contadorDisparos = 0;
                }
                else
                {
                    DispararNormal();
                }
                tiempoProximoDisparo = Time.time + cadenciaDisparo;
            }
            else
            {
                DispararNormal();

                tiempoProximoDisparo = Time.time + cadenciaDisparoClon;
            }
        }
    }

    void DispararNormal()
    {
        GameObject proyectil = Instantiate(prefabProyectilNormal, puntoDisparo.position, Quaternion.identity);

        if (esClon)
        {
            proyectil.transform.localScale *= factorProyectilClon;
        }
    }

    void DispararHabilidad()
    {
        int habilidad = Random.Range(0, 2);

        if (habilidad == 0)
        {
            Instantiate(prefabProyectilZigZag, puntoDisparo.position, Quaternion.identity);
        }
        else
        {
            Instantiate(prefabProyectilRebotante, puntoDisparo.position, Quaternion.identity);
        }
    }

    public void RecibirDanio(float cantidad)
    {
        vida -= cantidad;

        barraVida.ActualizarBarraVida(vida, vidaMax);

        if (vida <= 0f)
        {
            Morir();
        }
    }

    private void Morir()
    {
        if (esClon)
        {
            clonesVivos--;

            //Si ya no quedan clones vivos, mostrar la zona de energía.
            if (clonesVivos <= 0 && prefabZonaEnergia != null)
            {
                Instantiate(prefabZonaEnergia, posZonaEnergia, Quaternion.identity);
                clonesVivos = 0;
            }
        }
        else
        {
            //Verificar si aún puede dividirse.
            if (numDivisiones > 0)
            {
                clonesVivos = 0;
                for (int i = 0; i < 2; i++)
                {
                    //Offset en Y para separar los clones.
                    Vector3 offset = new Vector3(0f, (i == 0 ? -1f : 1f) * offsetY, 0f);

                    //Crear clon en la posición actual + offset en Y.
                    GameObject clon = Instantiate(gameObject, transform.position + offset, Quaternion.identity);

                    EnemigoDerecha enemigoClon = clon.GetComponent<EnemigoDerecha>();

                    enemigoClon.esClon = true;

                    clonesVivos++;

                    //Ajustar el tiempo de disparo inicial para descoordinarlos.
                    enemigoClon.tiempoProximoDisparo = Time.time + Random.Range(0f, enemigoClon.cadenciaDisparoClon);

                    //Reducir tamaño.
                    clon.transform.localScale = transform.localScale * factorEscalaDivision;

                    //Reducir vida a la mitad.
                    enemigoClon.vida = vidaMax / 2f;

                    //Reducir número de divisiones posibles.
                    enemigoClon.numDivisiones = numDivisiones - 1;

                    //Rotar en 90 grados en Z.
                    clon.transform.Rotate(0f, 0f, 90f);

                    //Ajuste manual de la posición en X.
                    clon.transform.position = new Vector3(
                        (i == 0 ? posXClon1 : posXClon2),
                        clon.transform.position.y,
                        clon.transform.position.z
                    );
                }
            }   
        }

        //Destruir el enemigo actual.
        Destroy(gameObject);
    }
}
