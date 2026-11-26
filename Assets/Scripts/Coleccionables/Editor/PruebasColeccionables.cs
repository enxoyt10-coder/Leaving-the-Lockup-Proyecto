using UnityEditor;
using UnityEngine;

namespace LeavingTheLockup.Coleccionables
{
    internal static class PruebasColeccionables
    {
        [MenuItem("Leaving the Lockup/Pruebas/Restablecer gorro de policía")]
        private static void RestablecerGorro()
        {
            const string ruta = "Assets/Art/Coleccionables/GorroPolicia.asset";
            var gorro = AssetDatabase.LoadAssetAtPath<AccesorioCosmetico>(ruta);
            if (!gorro || gorro.Id != "police_cap")
            {
                Debug.LogError("No se encontró la definición del gorro de policía en " + ruta);
                return;
            }

            ProgresoColeccionables.RestablecerParaPruebas(gorro);
            Debug.Log("Gorro de policía restablecido. Puedes volver a recogerlo en EntradaDia durante las decisiones.");
        }
    }
}
