
using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverMenu : MonoBehaviour
{
    public void RegresarMenu()
    {
        SceneManager.LoadScene("menuPrincipal");
    }

    public void IrAlMenu() => RegresarMenu();
}
