using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SelectorNiveles : MonoBehaviour
{
    [Header("Referencias de la Interfaz")]
    public Image fotoNivelUI;
    public TextMeshProUGUI infoNivelUI;
    public GameObject botonIniciar;

    [Header("Botones Físicos (Para transparencia)")]
    public Button[] botonesDeNiveles;

    [Header("Configuración Nivel 1")]
    public Sprite imagenNivel1;
    [TextArea] public string descripcionNivel1;

    [Header("Configuración Nivel 2")]
    public Sprite imagenNivel2;
    [TextArea] public string descripcionNivel2;

    [Header("Configuración Nivel 3")]
    public Sprite imagenNivel3;
    [TextArea] public string descripcionNivel3;

    [Header("Configuración Nivel 4")]
    public Sprite imagenNivel4;
    [TextArea] public string descripcionNivel4;

    [Header("Configuración Nivel 5")]
    public Sprite imagenNivel5;
    [TextArea] public string descripcionNivel5;


    private string escenaACargar = "";
    private int nivelActualEnSesion;

    void Start()
    {
        // 1. Obtener el nivel desde el GameData (RAM)
        if (GameData.Instance != null)
        {
            nivelActualEnSesion = GameData.Instance.nivelMaximoAlcanzado;
        }
        else
        {
            nivelActualEnSesion = 1; // Por si acaso
        }

        Debug.Log("SISTEMA: El nivel máximo alcanzado es el " + nivelActualEnSesion);

        // 2. Hacer los botones TRANSPARENTES pero CLIQUEABLES
        for (int i = 0; i < botonesDeNiveles.Length; i++)
        {
            // Usamos un alpha casi invisible (0.01) para que Unity detecte el clic
            botonesDeNiveles[i].image.color = new Color(1, 1, 1, 0.01f);

            // Los botones siempre son interactuables para poder ver la info
            botonesDeNiveles[i].interactable = true;
        }

        // 3. Resetear la pantalla
        if (fotoNivelUI != null) fotoNivelUI.gameObject.SetActive(false);
        infoNivelUI.text = "Selecciona un nivel en la página derecha...";
        botonIniciar.SetActive(false);
    }

    public void SeleccionarNivel1()
    {
        // El Nivel 1 SIEMPRE pide nivel 1, así que nunca se bloquea
        ConfigurarVistaPrevia(imagenNivel1, descripcionNivel1, "SampleScene", 1);
    }

    public void SeleccionarNivel2()
    {
        ConfigurarVistaPrevia(imagenNivel2, descripcionNivel2, "Nivel2", 2);
    }

    public void SeleccionarNivel3()
    {
        ConfigurarVistaPrevia(imagenNivel3, descripcionNivel3, "Nivel3", 3);
    }

    public void SeleccionarNivel4()
    {
        ConfigurarVistaPrevia(imagenNivel4, descripcionNivel4, "Nivel4", 4);
    }

    public void SeleccionarNivel5()
    {
        ConfigurarVistaPrevia(imagenNivel5, descripcionNivel5, "Nivel5", 5);
    }


    void ConfigurarVistaPrevia(Sprite foto, string texto, string nombreEscena, int nivelRequerido)
    {
        fotoNivelUI.gameObject.SetActive(true);
        fotoNivelUI.sprite = foto;
        escenaACargar = nombreEscena;

        // LA REGLA DE ORO: Si mi nivel es mayor o igual al que pide el botón, entro.
        if (nivelActualEnSesion >= nivelRequerido)
        {
            infoNivelUI.text = texto;
            botonIniciar.SetActive(true);
        }
        else
        {
            infoNivelUI.text = "<color=red>CONTENIDO BLOQUEADO</color>\nDebes completar el nivel anterior para acceder.";
            botonIniciar.SetActive(false);
        }
    }

    public void BotonIniciarPresionado()
    {
        if (escenaACargar != "") SceneManager.LoadScene(escenaACargar);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuInicio");
    }
}
