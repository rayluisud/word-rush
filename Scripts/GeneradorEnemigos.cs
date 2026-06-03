using UnityEngine;

public class GeneradorEnemigos : MonoBehaviour
{
    public GameObject enemigoPrefab; // Arrastra la esfera azul aquí
    public float tiempoEntreEnemigos = 4f;

    void Start()
    {
        // Llama a la función "CrearEnemigo" repetidamente
        InvokeRepeating("CrearEnemigo", 1f, tiempoEntreEnemigos);
    }

    void CrearEnemigo()
    {
        // Crea al enemigo en la posición del generador
        Instantiate(enemigoPrefab, transform.position, Quaternion.identity);
    }
}
