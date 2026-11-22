
using UnityEngine;
using UnityEngine.SceneManagement;

public class PantallaDerrota : MonoBehaviour
{
    public GameObject panelDerrota;

    // Muestra la pantalla cuando el jugador pierde
    public void MostrarDerrota()
    {
        panelDerrota.SetActive(true);
    }

    // Reinicia el escenario actual
    public void Reintentar()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
