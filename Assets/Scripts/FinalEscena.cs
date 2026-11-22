
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalEscena : MonoBehaviour
{
    [SerializeField] private string siguienteEscena = "PasilloDia";

    public void CambiarEscena()
    {
        SceneManager.LoadScene(siguienteEscena);
    }
}
