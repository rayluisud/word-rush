using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    public float velocidad = 10f;
    private Transform objetivo;

    void Start()
    {
        // Buscamos la torre por su etiqueta
        objetivo = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (objetivo != null)
        {
            Vector3 posicionObjetivo = new Vector3(objetivo.position.x, transform.position.y, objetivo.position.z);

            transform.position = Vector3.MoveTowards(transform.position, posicionObjetivo, velocidad * Time.deltaTime);

            // 1. Gira para mirar al objetivo (apunta la flecha azul al objetivo)
            transform.LookAt(posicionObjetivo);

            // 2. CORRECCIÓN: Rota el objeto 180 grados sobre su propio eje Y 
            // para que la cara (que estaba atrás) ahora mire al frente.
            transform.Rotate(0, 180, 0);
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SaludTorre salud = other.GetComponent<SaludTorre>();
            if (salud != null)
            {
                salud.RecibirDaño(20);
            }
            Destroy(gameObject); // Esto hace que el enemigo desaparezca al chocar
        }
    }


}
