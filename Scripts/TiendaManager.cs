using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TiendaManager : MonoBehaviour
{
    public TextMeshProUGUI textoMonedas;

    [Header("Textos de Precios")]
    public TextMeshProUGUI txtB2;
    public TextMeshProUGUI txtB3;
    public TextMeshProUGUI txtVida;
    public TextMeshProUGUI txtEscudo;
    public TextMeshProUGUI txtLluvia;

    [Header("Botones (Fila Superior)")]
    public Button btnB2;
    public Button btnB3;

    [Header("Botones (Fila Inferior)")]
    public Button btnVida;
    public Button btnEscudo;
    public Button btnLluvia;

    void Start() { ActualizarUI(); }

    public void ActualizarUI()
    {
        if (GameData.Instance == null) return;

        textoMonedas.text = GameData.Instance.monedas.ToString();

        // Lógica Ballesta - Bloque Independiente
        if (GameData.Instance.nivelBallesta == 1)
        {
            txtB2.text = "$100";
            txtB3.text = "BLOQUEADO";
            btnB2.interactable = (GameData.Instance.monedas >= 100);
            btnB3.interactable = false;
        }
        else if (GameData.Instance.nivelBallesta == 2)
        {
            txtB2.text = "COMPRADO";
            txtB3.text = "$150";
            btnB2.interactable = false;
            btnB3.interactable = (GameData.Instance.monedas >= 150);
        }
        else
        {
            txtB2.text = "COMPRADO";
            txtB3.text = "MÁXIMO";
            btnB2.interactable = false;
            btnB3.interactable = false;
        }

        // Lógica Progresivos - Costos dinámicos
        int cVida = 80 + (GameData.Instance.mejorasVidaCompradas * 40);
        int cEscudo = 120 + (GameData.Instance.nivelEscudo * 60);
        int cLluvia = 200 + (GameData.Instance.nivelLluvia * 100);

        txtVida.text = "$" + cVida;
        txtEscudo.text = "$" + cEscudo;
        txtLluvia.text = "$" + cLluvia;

        // Control de botones inferiores
        if (btnVida != null) btnVida.interactable = (GameData.Instance.monedas >= cVida);
        if (btnEscudo != null) btnEscudo.interactable = (GameData.Instance.monedas >= cEscudo);
        if (btnLluvia != null) btnLluvia.interactable = (GameData.Instance.monedas >= cLluvia);
    }

    public void ComprarBallesta2()
    {
        if (GameData.Instance.monedas >= 100 && GameData.Instance.nivelBallesta == 1)
        {
            Debug.Log("COMPRA: Ballesta 2");
            GameData.Instance.monedas -= 100;
            GameData.Instance.nivelBallesta = 2;
            ActualizarUI();
        }
    }

    public void ComprarBallesta3()
    {
        if (GameData.Instance.monedas >= 150 && GameData.Instance.nivelBallesta == 2)
        {
            Debug.Log("COMPRA: Ballesta 3 (Perforante)");
            GameData.Instance.monedas -= 150;
            GameData.Instance.nivelBallesta = 3;
            ActualizarUI();
        }
    }

    public void ComprarVidaProgresiva()
    {
        int costo = 80 + (GameData.Instance.mejorasVidaCompradas * 40);
        if (GameData.Instance.monedas >= costo)
        {
            GameData.Instance.monedas -= costo;
            GameData.Instance.mejorasVidaCompradas++;
            ActualizarUI();
        }
    }

    public void ComprarEscudoProgresivo()
    {
        int costo = 120 + (GameData.Instance.nivelEscudo * 60);
        if (GameData.Instance.monedas >= costo)
        {
            Debug.Log("COMPRA: Escudo Arcano");
            GameData.Instance.monedas -= costo;
            GameData.Instance.nivelEscudo++;
            ActualizarUI();
        }
    }

    public void ComprarLluviaProgresiva()
    {
        int costo = 200 + (GameData.Instance.nivelLluvia * 100);
        if (GameData.Instance.monedas >= costo)
        {
            GameData.Instance.monedas -= costo;
            GameData.Instance.nivelLluvia++;
            ActualizarUI();
        }
    }

    public void Salir() => SceneManager.LoadScene("SeleccionNiveles");
}