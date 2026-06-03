using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;

public class ControladorJuego : MonoBehaviour
{
    [Header("Ajustes de Progresión")]
    public int nivelActual = 1;

    [Header("Habilidades Activas")]
    public Button botonEscudo;
    public Button botonLluvia;
    public SaludTorre scriptSalud;

    [Header("UI y Textos")]
    public TextMeshProUGUI textoPregunta;
    public TextMeshProUGUI[] textosBotones;
    public TextMeshProUGUI textoProgreso;
    public TextMeshProUGUI textoMonedas;

    [Header("Ajustes del Nivel")]
    public int preguntasParaGanar = 15;
    private int preguntasAcertadas = 0;
    private bool nivelFinalizado = false;

    [Header("Referencias de Combate")]
    public GameObject flechaPrefab;
    public Transform puntaBallesta;
    public GameObject panelVictoria;

    private List<PreguntaData> bancoDePreguntas = new List<PreguntaData>();
    private PreguntaData preguntaActual;
    private float tiempoInicioPregunta;

    void Start()
    {
        preguntasAcertadas = 0;
        nivelFinalizado = false;
        ActualizarInterfazProgreso();
        ActualizarInterfazMonedas();
        ConfigurarBotonesHabilidades();

        // En lugar de llamar a las funciones directas, arrancamos la descarga del JSON
        StartCoroutine(CargarPreguntasWebGL());
    }

    void ConfigurarBotonesHabilidades()
    {
        if (GameData.Instance != null)
        {
            botonEscudo.gameObject.SetActive(GameData.Instance.nivelEscudo > 0);
            botonLluvia.gameObject.SetActive(GameData.Instance.nivelLluvia > 0);
        }
    }

    public void UsarEscudo()
    {
        if (scriptSalud != null) scriptSalud.ActivarEscudo();
        botonEscudo.interactable = false;
        Invoke("ReactivarEscudo", 20f);
    }

    public void UsarLluvia()
    {
        StartCoroutine(EfectoLluviaEpica());
        botonLluvia.interactable = false;
        Invoke("ReactivarLluvia", 30f);
    }

    IEnumerator EfectoLluviaEpica()
    {
        // Tres oleadas de flechas cayendo
        for (int oleada = 0; oleada < 3; oleada++)
        {
            GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
            foreach (GameObject e in enemigos)
            {
                if (e != null)
                {
                    // Matar al enemigo con pequeño retraso para que se vea el efecto primero
                    StartCoroutine(MatarConRetraso(e, 0.15f));

                    // 12 rayos por enemigo, área más amplia
                    for (int r = 0; r < 12; r++)
                    {
                        Vector3 offset = new Vector3(Random.Range(-2.5f, 2.5f), 0f, Random.Range(-2.5f, 2.5f));
                        Vector3 inicio = e.transform.position + offset + Vector3.up * 20f;
                        Vector3 fin = e.transform.position + offset - Vector3.up * 0.5f;
                        StartCoroutine(DibujarRayo(inicio, fin, 0.5f));
                    }
                }
            }
            yield return new WaitForSeconds(0.45f);
        }
    }

    IEnumerator MatarConRetraso(GameObject enemigo, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (enemigo != null) Destroy(enemigo);
    }

    IEnumerator DibujarRayo(Vector3 inicio, Vector3 fin, float duracion)
    {
        GameObject obj = new GameObject("Rayo");
        LineRenderer lr = obj.AddComponent<LineRenderer>();

        // Sprites/Default funciona en URP y HDRP sin configuración extra
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1f, 1f, 0.3f, 1f);   // Amarillo brillante arriba
        lr.endColor = new Color(0.5f, 0.8f, 1f, 1f);  // Azul claro abajo, opaco
        lr.startWidth = 0.25f;
        lr.endWidth = 0.1f;
        lr.positionCount = 2;
        lr.useWorldSpace = true;

        // Animar el rayo cayendo de arriba hacia abajo
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float p = t / duracion;
            lr.SetPosition(0, Vector3.Lerp(inicio, fin, Mathf.Clamp01(p - 0.15f)));
            lr.SetPosition(1, Vector3.Lerp(inicio, fin, Mathf.Clamp01(p + 0.15f)));
            yield return null;
        }

        Destroy(obj);
    }

    void ReactivarEscudo() => botonEscudo.interactable = true;
    void ReactivarLluvia() => botonLluvia.interactable = true;

    IEnumerator CargarPreguntasWebGL()
    {
        string nombreArchivo = "preguntas_nivel" + nivelActual + ".json";

        // En WebGL, usamos barras diagonales normales para URLs en lugar de Path.Combine
        string rutaArchivo = Application.streamingAssetsPath + "/" + nombreArchivo;

        // Hacemos una petición GET para leer el archivo
        UnityWebRequest request = UnityWebRequest.Get(rutaArchivo);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            // Si lo leyó bien, extraemos el texto
            string contenidoJson = request.downloadHandler.text;
            ListaPreguntasWrapper wrapper = JsonUtility.FromJson<ListaPreguntasWrapper>(contenidoJson);
            bancoDePreguntas = new List<PreguntaData>(wrapper.preguntas);

            // AHORA SÍ, ya que tenemos los datos, generamos la primera pregunta
            GenerarNuevaPregunta();
        }
        else
        {
            // Si algo falla, lo verás en la consola del navegador (F12)
            Debug.LogError("Error al cargar el JSON en WebGL: " + request.error);
        }
    }

    public void GenerarNuevaPregunta()
    {
        if (bancoDePreguntas.Count > 0 && !nivelFinalizado)
        {
            int indiceAleatorio = Random.Range(0, bancoDePreguntas.Count);
            preguntaActual = bancoDePreguntas[indiceAleatorio];
            textoPregunta.text = preguntaActual.enunciado;
            for (int i = 0; i < textosBotones.Length; i++)
                textosBotones[i].text = preguntaActual.opciones[i];
            bancoDePreguntas.RemoveAt(indiceAleatorio);
            tiempoInicioPregunta = Time.time;
        }
    }

    public void PresionaronBoton(int indiceBoton)
    {
        if (nivelFinalizado) return;
        if (indiceBoton == preguntaActual.indiceCorrecto)
        {
            int ganancia = 5;
            if (Time.time - tiempoInicioPregunta <= 5f) ganancia += 2;
            if (GameData.Instance != null) GameData.Instance.monedas += ganancia;

            ActualizarInterfazMonedas();
            preguntasAcertadas++;
            ActualizarInterfazProgreso();
            DispararConMejoras();

            if (preguntasAcertadas >= preguntasParaGanar) Victoria();
            else Invoke("GenerarNuevaPregunta", 1f);
        }
        else
        {
            textoPregunta.text = "<color=red>¡INCORRECTO!</color>";
            Invoke("RestaurarPregunta", 1f);
        }
    }

    void DispararConMejoras()
    {
        if (GameData.Instance == null) { InstanciarProyectil(); return; }

        int nivel = GameData.Instance.nivelBallesta;
        if (nivel == 2) StartCoroutine(RafagaDeFlechas(2));
        else InstanciarProyectil(); // nivel 1 = simple, nivel 3 = perforante (lógica en Proyectil)
    }

    IEnumerator RafagaDeFlechas(int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            InstanciarProyectil();
            yield return new WaitForSeconds(0.15f);
        }
    }

    void InstanciarProyectil()
    {
        GameObject target = GameObject.FindWithTag("Enemigo");
        if (target == null) return;

        // Apuntamos al CENTRO del goblin (mitad de su altura), no a sus pies
        // Esto corrige que la flecha pase por arriba en vista isométrica
        Vector3 centroEnemigo = target.transform.position + Vector3.up * 1f;
        Vector3 direccion = centroEnemigo - puntaBallesta.position; // Dirección 3D completa

        // Rotar visualmente la flecha para que apunte hacia abajo en ángulo
        Quaternion rotacion = direccion != Vector3.zero
            ? Quaternion.LookRotation(direccion)
            : puntaBallesta.rotation;

        GameObject f = Instantiate(flechaPrefab, puntaBallesta.position, rotacion);

        Proyectil scriptProyectil = f.GetComponent<Proyectil>();
        if (scriptProyectil != null)
        {
            int nivelActualBallesta = GameData.Instance != null ? GameData.Instance.nivelBallesta : 1;
            scriptProyectil.nivel = nivelActualBallesta;
            scriptProyectil.Inicializar(direccion);
        }
    }

    void RestaurarPregunta() { if (!nivelFinalizado) textoPregunta.text = preguntaActual.enunciado; }
    void ActualizarInterfazProgreso() { if (textoProgreso != null) textoProgreso.text = "Progreso: " + preguntasAcertadas + " / " + preguntasParaGanar; }
    void ActualizarInterfazMonedas() { if (textoMonedas != null && GameData.Instance != null) textoMonedas.text = "Monedas: " + GameData.Instance.monedas; }

    void Victoria()
    {
        nivelFinalizado = true;
        int proximoNivel = nivelActual + 1;
        if (GameData.Instance != null)
        {
            if (proximoNivel > GameData.Instance.nivelMaximoAlcanzado)
                GameData.Instance.nivelMaximoAlcanzado = proximoNivel;
            GameData.Instance.monedas += 50;
        }

        ActualizarInterfazMonedas();
        textoPregunta.text = "<color=green>¡NIVEL COMPLETADO! +50 Monedas</color>";
        foreach (var boton in textosBotones) boton.transform.parent.gameObject.SetActive(false);

        GameObject generador = GameObject.Find("Generador");
        if (generador != null) generador.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(true);

        Invoke("RegresarAlMenu", 4f);
    }

    void RegresarAlMenu() { SceneManager.LoadScene("Tienda"); }

    [System.Serializable] public class PreguntaData { public string enunciado; public string[] opciones; public int indiceCorrecto; }
    [System.Serializable] public class ListaPreguntasWrapper { public PreguntaData[] preguntas; }
}