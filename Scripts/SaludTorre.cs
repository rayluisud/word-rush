using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SaludTorre : MonoBehaviour
{
    public int saludBase = 100;
    public int saludMaxima;
    public int saludActual;
    public Slider barraSalud;

    [Header("Ajustes del Escudo")]
    private bool escudoActivo = false;
    public GameObject efectoVisualEscudo; // Arrastra una esfera azul aquí

    void Start()
    {
        // Aplicamos bono de vida de la tienda
        int bonoVida = GameData.Instance.mejorasVidaCompradas * 25;
        saludMaxima = saludBase + bonoVida;
        saludActual = saludMaxima;
        ActualizarBarra();

        if (efectoVisualEscudo != null)
            efectoVisualEscudo.SetActive(false);
    }

    public void ActivarEscudo()
    {
        if (!escudoActivo)
            StartCoroutine(DuracionEscudo());
    }

    IEnumerator DuracionEscudo()
    {
        escudoActivo = true;

        if (efectoVisualEscudo != null)
            efectoVisualEscudo.SetActive(true);

        // Duración: 5s base + 2s por nivel
        float tiempo = 5f + (GameData.Instance.nivelEscudo * 2f);
        yield return new WaitForSeconds(tiempo);

        escudoActivo = false;

        if (efectoVisualEscudo != null)
            efectoVisualEscudo.SetActive(false);
    }

    public void RecibirDaño(int cantidad)
    {
        if (escudoActivo) return; // Inmune mientras el escudo esté activo

        saludActual -= cantidad;

        // Evitar valores negativos
        if (saludActual < 0)
            saludActual = 0;

        ActualizarBarra();
    }

    void ActualizarBarra()
    {
        if (barraSalud != null)
        {
            barraSalud.maxValue = saludMaxima;
            barraSalud.value = saludActual;
        }
    }
}
