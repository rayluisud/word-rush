using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Economía")]
    public int monedas = 0;

    [Header("Niveles de Mejora")]
    public int nivelBallesta = 1; // 1: Básica, 2: Doble, 3: Perforante
    public int mejorasVidaCompradas = 0;
    public int nivelEscudo = 0; // Nivel del escudo arcano
    public int nivelLluvia = 0; // Nivel de la lluvia de flechas

    [Header("Progreso de Sesión (No Permanente)")]
    public int nivelMaximoAlcanzado = 1; // Controla qué nivel se puede jugar

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
