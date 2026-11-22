
using UnityEngine;
using UnityEngine.SceneManagement;

public class ElegirRuta : MonoBehaviour
{
    public GameObject panelElegirRuta;

    public void MostrarRutas()
    {
        panelElegirRuta.SetActive(true);
    }

    public void IrDia()
    {
        SceneManager.LoadScene("PasilloDia");
    }

    public void IrNoche()
    {
        SceneManager.LoadScene("PasilloNoche");
    }
}
