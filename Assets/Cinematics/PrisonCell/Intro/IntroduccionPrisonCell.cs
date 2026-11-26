using System.Collections;
using UnityEngine;

public sealed class IntroduccionPrisonCell : MonoBehaviour
{
    [SerializeField] private Animator personaje;
    [SerializeField] private GameObject panelDecisiones;
    [SerializeField, Min(0f)] private float pausaAlLlegar = 0.35f;

    private IEnumerator Start()
    {
        panelDecisiones.SetActive(false);
        int caminata = Animator.StringToHash("Base Layer.caminando");
        yield return new WaitUntil(() =>
        {
            if (!personaje.isInitialized)
                return false;

            AnimatorStateInfo estado = personaje.GetCurrentAnimatorStateInfo(0);
            return estado.fullPathHash == caminata && estado.normalizedTime >= 1f;
        });

        yield return new WaitForSeconds(pausaAlLlegar);
        panelDecisiones.SetActive(true);
    }
}
