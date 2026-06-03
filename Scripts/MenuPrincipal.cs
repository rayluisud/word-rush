using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class MenuPrincipal : MonoBehaviour
{
    // conectarse al botón "JUGAR" en el Inspector
    public void EmpezarJuego()
    {
        //  "SeleccionNiveles"
 
        SceneManager.LoadScene("SeleccionNiveles");
    }

    // conectarse al botón "SALIR" en el Inspector
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");

        Application.Quit();
    }
}
