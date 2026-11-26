using System;
using UnityEngine;

namespace LeavingTheLockup.Coleccionables
{
    public static class ProgresoColeccionables
    {
        private const string Prefijo = "LeavingTheLockup.Cosmeticos.v1.";
        public static event Action Cambio;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReiniciarEventos() => Cambio = null;

        public static bool Desbloqueado(AccesorioCosmetico accesorio) =>
            Valido(accesorio) && PlayerPrefs.GetInt(Prefijo + "Hallazgo." + accesorio.Id) == 1;

        public static bool Equipado(AccesorioCosmetico accesorio) =>
            Desbloqueado(accesorio) && PlayerPrefs.GetString(ClaveCategoria(accesorio)) == accesorio.Id;

        public static bool Desbloquear(AccesorioCosmetico accesorio)
        {
            if (!Valido(accesorio) || Desbloqueado(accesorio))
                return false;

            PlayerPrefs.SetInt(Prefijo + "Hallazgo." + accesorio.Id, 1);
            Guardar();
            return true;
        }

        public static bool AlternarEquipamiento(AccesorioCosmetico accesorio)
        {
            if (!Desbloqueado(accesorio))
                return false;

            var clave = ClaveCategoria(accesorio);
            if (Equipado(accesorio))
                PlayerPrefs.DeleteKey(clave);
            else
                PlayerPrefs.SetString(clave, accesorio.Id);
            Guardar();
            return true;
        }

#if UNITY_EDITOR
        public static void RestablecerParaPruebas(AccesorioCosmetico accesorio)
        {
            if (!Valido(accesorio))
                return;

            PlayerPrefs.DeleteKey(Prefijo + "Hallazgo." + accesorio.Id);
            var equipamiento = ClaveCategoria(accesorio);
            if (PlayerPrefs.GetString(equipamiento) == accesorio.Id)
                PlayerPrefs.DeleteKey(equipamiento);

            Guardar();
        }
#endif

        private static bool Valido(AccesorioCosmetico accesorio) =>
            accesorio && !string.IsNullOrWhiteSpace(accesorio.Id) && !string.IsNullOrWhiteSpace(accesorio.Categoria);

        private static string ClaveCategoria(AccesorioCosmetico accesorio) => Prefijo + "Equipado." + accesorio.Categoria;

        private static void Guardar()
        {
            PlayerPrefs.Save();
            Cambio?.Invoke();
        }
    }
}
