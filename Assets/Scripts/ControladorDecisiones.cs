using UnityEngine;

public class ControladorDecisiones : MonoBehaviour
{
    [Header("Referencias")]
    public Animator animatorPersonaje;
    public GameObject uiDecisiones;

    // Función genérica para ejecutar cualquier opción
    public void ElegirOpcion(int numeroOpcion)
    {
        // 1. Ocultar el menú de decisiones
        if (uiDecisiones != null)
            uiDecisiones.SetActive(false);

        // 2. Activar el Trigger en el Animator (Opcion1, Opcion2, Opcion3, etc.)
        if (animatorPersonaje != null)
            animatorPersonaje.SetTrigger("Opcion" + numeroOpcion);
    }

    // Funciones individuales por si prefieres asignarlas directamente en los botones
    public void ElegirOpcion1() => ElegirOpcion(1);
    public void ElegirOpcion2() => ElegirOpcion(2);
    public void ElegirOpcion3() => ElegirOpcion(3);
    public void ElegirOpcion4() => ElegirOpcion(4);
    public void ElegirOpcion5() => ElegirOpcion(5);
}