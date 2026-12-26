using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Configuración de Movimiento.")]
    [Tooltip("Velocidad de movimiento del juigador.")]
    public float velMov = 5f;

    [Header("Referencias a Componentes Generales.")]
    [Tooltip("Referencia al SpriteRenderer del fondo.")]
    public SpriteRenderer sprFondo;

    [Tooltip("Referencia a la Barrera Izquierda.")]
    public BarreraIzq barreraIzq;

    [Tooltip("Referencia al TrailRenderer del jugador.")]
    public TrailRenderer trail;

    [Tooltip("Referencia al UI de la barra de energía.")]
    public EnergiaUIManager energiaUIManager;

    [Tooltip("Referencia al controlador de fade.")]
    public FadeController fadeController;

    [Tooltip("Referencia al UI del GameOver.")]
    public GameOverUIManager gameOverUIManager;

    [Header("Referencias a Componentes del Jugador.")]
    private Rigidbody2D rb; //Rigidbody2D del jugador.
    private SpriteRenderer spr; //SpriteRenderer del jugador.

    public enum ColorJugador { Rojo, Azul, Verde, Amarillo, Naranja, Marron, Rosa, Cyan, Blanco, Negro }
    [Tooltip("Color actual del jugador.")]
    public ColorJugador colorActual;

    [Tooltip("Referencia al ColorUIManager para actualizar la UI del color.")]
    public ColorUIManager colorUIManager;

    [Header("Configuración de Coroutines.")]
    private Coroutine transicionColorCoroutine;
    private Coroutine transicionTrailCoroutine;
    private Coroutine transicionEmpujeCoroutine;

    [Header("Confguración de Movmiento en Pantalla.")]
    private float minX, maxX, minY, maxY; //Límites del movimiento del jugador.

    [Header("Parámetros de Energía y Penalizaciones.")]
    [Tooltip("Intervalo en segundos entre penalizaciones.")]
    public float intervaloPenalizacion = 0.5f;

    [Tooltip("Tiempo máximo permitido fuera de la cámara.")]
    public float tiempoEnBarrera = 2f;

    [Tooltip("Número máximo de intentos antes de Game Over.")]
    public int intentosMaximos = 3;

    private bool tocandoBarrera = false;
    private float tiempoContacto = 0f;
    private float tiempoUltimaPenalizacion = -10f;
    private int intentosRestantes;

    private Vector3 ultimoCheckpoint;

    [Header("Estados del Jugador.")]
    [Tooltip("Indica si el jugador está bloqueado para moverse.")]
    public bool estaBloquado = false;

    [Tooltip("Indca si el jugador puede cambiar de color.")]
    public bool puedeCambiarColor = true;

    [Header("Configuración del Trail Renderer.")]
    [Range(0f, 1f)]
    [Tooltip("Alpha del TrailRenderer.")]
    public float alphaTrail = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //Obtenemos el Rigidbody2D del jugador.
        spr = GetComponent<SpriteRenderer>(); //Obtenemos el SpriteRenderer del jugador.

        CambiarColor(ColorJugador.Blanco); //Inicializamos el color del jugador al color actual.

        //Inicializar checkpoint en posición de inicio si no se marca otro.
        ultimoCheckpoint = new Vector3(-5f, transform.position.y, transform.position.z);

        intentosRestantes = intentosMaximos;

        if (sprFondo != null)
        {
            Bounds bounds = sprFondo.bounds; //Obtenemos los límites del SpriteRenderer del fondo.

            Camera cam = Camera.main; //Obtenemos la cámara principal.

            float anchoCamara = cam.orthographicSize * 2f; //Calculamos el ancho de la cámara.
            float altoCamara = anchoCamara * cam.aspect; //Calculamos el alto de la cámara.

            float mitadAncho = GetComponent<SpriteRenderer>().bounds.size.x / 2f; //Mitad del ancho del SpriteRenderer del jugador.
            float mitadAlto = GetComponent<SpriteRenderer>().bounds.size.y / 2f; //Mitad del alto del SpriteRenderer del jugador.

            minX = bounds.min.x + mitadAncho; //Límite mínimo en X.
            maxX = bounds.max.x - mitadAncho; //Límite máximo en X.
            minY = bounds.min.y + mitadAlto; //Límite mínimo en Y.
            maxY = bounds.max.y - mitadAlto; //Límite máximo en Y.
        }

        if (energiaUIManager != null)
        {
            energiaUIManager.ActualizarContadorIntentos(intentosRestantes);
        }
    }

    void Update()
    {
        Mover(); //Llamamos al método de movimiento en cada frame.
        ChequearCambioColor(); //Llamamos al método para chequear el cambio de color.
        LimitarMovimiento(); //Llamamos al método para limitar el movimiento.
        VerificarContactoConBarrera(); //Llamamos al método para verificar si está en contacto con la barrera.
    }

    void Mover()
    {
        if (estaBloquado) return;

        float movX = Input.GetAxis("Horizontal"); //Obtenemos el input horizontal.
        float movY = Input.GetAxis("Vertical"); //Obtenemos el input vertical.

        Vector2 movimiento = new Vector2(movX, movY).normalized; //Creamos un vector de movimiento normalizado.
        rb.velocity = movimiento * velMov; //Asignamos la velocidad al Rigidbody2D.
    }

    void LimitarMovimiento()
    {
        CameraController cam = Camera.main.GetComponent<CameraController>();
        
        Vector3 pos = transform.position; //Obtenemos la posición actual del jugador.

        if (cam != null && cam.EstaBloqueada())
        {
            Bounds limites = cam.ObtenerLimitesVisibles();

            pos.x = Mathf.Clamp(pos.x, limites.min.x, limites.max.x);
            pos.y = Mathf.Clamp(pos.y, limites.min.y, limites.max.y);
        }
        else
        {
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
        }
        
        transform.position = pos; //Asignamos la posición limitada al jugador.
    }

    void ChequearCambioColor()
    {
        if (puedeCambiarColor)
        {
            //Si se presiona 1, cambiamos a rojo.
            if (Input.GetKeyDown(KeyCode.Alpha1)) CambiarColor(ColorJugador.Rojo);

            //Si se presiona 2, cambiamos a azul.
            if (Input.GetKeyDown(KeyCode.Alpha2)) CambiarColor(ColorJugador.Azul);

            //Si se presiona 3, cambiamos a verde.
            if (Input.GetKeyDown(KeyCode.Alpha3)) CambiarColor(ColorJugador.Verde);

            //Si se presiona 4, cambiamos a amarillo.
            if (Input.GetKeyDown(KeyCode.Alpha4)) CambiarColor(ColorJugador.Amarillo);

            //Si se presiona 5, cambiamos a blanco.
            if (Input.GetKeyDown(KeyCode.Alpha5)) CambiarColor(ColorJugador.Blanco);
        }
    }

    void CambiarColor(ColorJugador nuevoColor)
    {
        colorActual = nuevoColor; //Actualizamos el color actual del jugador.

        if (colorUIManager != null)
        {
            colorUIManager.ActualizarUI(colorActual); //Actualizamos la UI con el nuevo color.
        }

        Color colorFinal = ObtenerColor(colorActual); //Obtenemos el color final correspondiente al ColorJugador.

        //Transición suave del color del jugador.
        if (transicionColorCoroutine != null)
        {
            StopCoroutine(transicionColorCoroutine); //Detenemos la corutina anterior si existe.
        }

        transicionColorCoroutine = StartCoroutine(TransicionColor(colorFinal)); //Iniciamos una nueva corutina de transición.

        //También aplicamos el color al TrailRenderer si existe.
        if (trail != null)
        {
            if (transicionTrailCoroutine != null)
            {
                StopCoroutine(transicionTrailCoroutine); //Detenemos la corutina anterior del TrailRenderer si existe.
            }

            transicionTrailCoroutine = StartCoroutine(TransicionTrail(colorFinal, 0.5f)); //Iniciamos una nueva corutina de transición del TrailRenderer.
        }
    }

    Color ObtenerColor(ColorJugador color)
    {
        //Retorna el color correspondiente al ColorJugador.
        switch (color)
        {
            case ColorJugador.Rojo: return Color.red;
            case ColorJugador.Azul: return Color.blue;
            case ColorJugador.Verde: return Color.green;
            case ColorJugador.Amarillo: return Color.yellow;
            case ColorJugador.Blanco: return Color.white;
            case ColorJugador.Negro: return Color.black;
            default: return Color.white; //Por defecto, retornamos blanco.
        }
    }

    public void BloquearMovimiento(bool bloquear)
    {
        estaBloquado = bloquear;

        if (bloquear)
        {
            rb.velocity = Vector2.zero;
        }
    }

    public void Empujar(Vector2 direccion, float distancia, float duracion)
    {
        if (transicionEmpujeCoroutine != null)
        {
            StopCoroutine(transicionEmpujeCoroutine);
        }
        transicionEmpujeCoroutine = StartCoroutine(InterpolarEmpuje(direccion, distancia, duracion));
    }

    IEnumerator InterpolarEmpuje(Vector2 direccion, float distancia, float duracion)
    {
        Vector2 inicio = rb.position;
        Vector2 destino = inicio + direccion.normalized * distancia;

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.fixedDeltaTime;
            rb.MovePosition(Vector2.Lerp(inicio, destino, tiempo / duracion));

            yield return new WaitForFixedUpdate();
        }
    }

    public void CambiarColorDesdeBloque(ColorJugador nuevoColor)
    {
        CambiarColor(nuevoColor);

        StartCoroutine(ParpadeoColor(ObtenerColor(nuevoColor)));

        StartCoroutine(BloqueoTemporalColor(2f));
    }

    IEnumerator BloqueoTemporalColor(float dur)
    {
        puedeCambiarColor = false;

        yield return new WaitForSeconds(dur);

        puedeCambiarColor = true;
    }

    IEnumerator ParpadeoColor(Color colorFinal)
    {
        float dur = 2f;
        float velocidad = 5f;
        float tiempo = 0f;

        Color colorParpadeo = Color.white;

        while (tiempo < dur)
        {
            //Usamos PingPong para ir y venir entre blanco y el color final suavemente.
            float t = Mathf.PingPong(tiempo * velocidad, 1f);
            spr.color = Color.Lerp(colorFinal, colorParpadeo, t);

            tiempo += Time.deltaTime;

            yield return null;
        }
        spr.color = colorFinal;
    }

    IEnumerator TransicionColor(Color nuevoColor)
    {
        SpriteRenderer spr = GetComponent<SpriteRenderer>();
        Color colorInicial = spr.color;

        float duracion = 0.5f; //Duración de la transición en segundos.
        float tiempo = 0f; //Tiempo transcurrido.

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime; //Incrementamos el tiempo transcurrido.
            spr.color = Color.Lerp(colorInicial, nuevoColor, tiempo / duracion); //Interpolamos el color.

            yield return null; //Esperamos un frame.
        }

        spr.color = nuevoColor; //Aseguramos que el color final se aplique al final de la transición.
    }

    IEnumerator TransicionTrail(Color nuevoColor, float dur)
    {
        if (trail == null) yield break; //Si no hay TrailRenderer, salimos.

        Gradient gradInicial = trail.colorGradient; //Obtenemos el gradiente inicial del TrailRenderer.
        Color colorInicial = gradInicial.colorKeys[0].color; //Obtenemos el color inicial del gradiente.

        float tiempo = 0f;

        while (tiempo < dur)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / dur; //Calculamos el factor de interpolación.

            Color colorInterpolado = Color.Lerp(colorInicial, nuevoColor, t); //Interpolamos el color.

            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(colorInterpolado, 0f),
                    new GradientColorKey(colorInterpolado, 1f)
                },
            new GradientAlphaKey[] {
                new GradientAlphaKey(alphaTrail, 0f),
                new GradientAlphaKey(alphaTrail, 1f)
            }
            );

            trail.colorGradient = grad;

            yield return null; //Esperamos un frame antes de continuar.
        }

        //Asegurar que quede el color final.
        Gradient gradFinal = new Gradient();
        gradFinal.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(nuevoColor, 0f),
                new GradientColorKey(nuevoColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(alphaTrail, 0f),
                new GradientAlphaKey(alphaTrail, 1f)
            }
        );
        trail.colorGradient = gradFinal; //Asignamos el gradiente final al TrailRenderer.
    }

    public void PerderEnergia(float cantidad)
    {
        if (Time.time - tiempoUltimaPenalizacion >= intervaloPenalizacion)
        {
            EnergiaUIManager energiaManager = FindObjectOfType<EnergiaUIManager>();

            if (energiaManager != null)
            {
                energiaManager.energiaActual -= cantidad;

                energiaManager.energiaActual = Mathf.Clamp(energiaManager.energiaActual, 0f, energiaManager.energiaMaxima);

                if (energiaUIManager.energiaActual <= 0)
                {
                    intentosRestantes--;

                    energiaUIManager.ActualizarContadorIntentos(intentosRestantes);

                    if (intentosRestantes > 0)
                    {
                        energiaUIManager.energiaActual = energiaUIManager.energiaMaxima;
                    }
                    else
                    {
                        if (gameOverUIManager != null)
                        {
                            gameOverUIManager.MostrarGameOver();
                        }
                    }
                }
            }

            tiempoUltimaPenalizacion = Time.time;
        }
    }

    public void ActualizarCheckpoint(Vector3 nuevaPos)
    {
        ultimoCheckpoint = nuevaPos;
    }

    IEnumerator RespawnDesdeCheckpoint()
    {
        BloquearMovimiento(true);
        transform.position = ultimoCheckpoint;

        if (energiaUIManager != null)
        {
            energiaUIManager.energiaActual = energiaUIManager.energiaMaxima;
        }

        CameraController camara = Camera.main.GetComponent<CameraController>();
        camara.ForzarPosicion(transform.position);

        if (barreraIzq != null)
        {
            barreraIzq.ReposicionarEnCheckpoint(ultimoCheckpoint.x, 15f, 2f);
        }

        yield return new WaitForSeconds(1f);

        BloquearMovimiento(false);
    }

    void VerificarContactoConBarrera()
    {
        if (tocandoBarrera)
        {
            tiempoContacto += Time.deltaTime;

            if (tiempoContacto >= tiempoEnBarrera)
            {
                intentosRestantes--;

                if (energiaUIManager != null)
                {
                    energiaUIManager.ActualizarContadorIntentos(intentosRestantes);

                    if (intentosRestantes > 0)
                    {
                        StartCoroutine(RespawnDesdeCheckpoint());
                    }
                    else
                    {
                        if (gameOverUIManager != null)
                        {
                            gameOverUIManager.MostrarGameOver();
                        }
                    }

                    tiempoContacto = 0f;

                    tocandoBarrera = false;

                    if (fadeController != null)
                    {
                        fadeController.FadeTo(0f, 0.5f);
                    }
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BarreraIzq"))
        {
            tocandoBarrera = true;
            tiempoContacto = 0f;

            if (fadeController != null)
            {
                fadeController.FadeTo(1f, tiempoEnBarrera);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("BarreraIzq"))
        {
            tocandoBarrera = false;
            tiempoContacto = 0f;

            if (fadeController != null)
            {
                fadeController.FadeTo(0f, 0.5f);
            }
        }
    }
}
