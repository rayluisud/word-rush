using UnityEngine;
using System.Collections.Generic;

public class Proyectil : MonoBehaviour
{
    public float velocidad = 20f;
    public int nivel = 1;

    private int enemigosAtravesados = 0;
    private List<GameObject> golpeados = new List<GameObject>();
    private Vector3 direccion;
    private bool inicializado = false;

    public void Inicializar(Vector3 dir)
    {
        direccion = dir.normalized; // Dirección 3D completa, con Y incluida
        inicializado = true;
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        if (!inicializado) return;

        transform.position += direccion * velocidad * Time.deltaTime;

        // Raycast en la dirección real del movimiento
        float paso = velocidad * Time.deltaTime;
        RaycastHit[] hits = Physics.RaycastAll(transform.position, direccion, paso + 0.5f);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Enemigo"))
            {
                GameObject enemigo = hit.collider.gameObject;
                if (golpeados.Contains(enemigo)) continue;

                golpeados.Add(enemigo);
                Destroy(enemigo);

                if (nivel < 3)
                {
                    Destroy(gameObject);
                    return;
                }
                else
                {
                    enemigosAtravesados++;
                    if (enemigosAtravesados >= 3)
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
            }
        }
    }
}