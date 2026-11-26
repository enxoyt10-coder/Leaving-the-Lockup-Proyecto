using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LeavingTheLockup.Coleccionables
{
    public sealed class PanelColeccionables : MonoBehaviour
    {
        [Serializable]
        private sealed class Tarjeta
        {
            public AccesorioCosmetico accesorio;
            public Image icono;
            public TMP_Text nombre;
            public TMP_Text estado;
            public TMP_Text textoAccion;
            public Button accion;
            public GameObject candado;
        }

        [SerializeField] private GameObject panel;
        [SerializeField] private Button abrir;
        [SerializeField] private Button cerrar;
        [SerializeField] private CanvasGroup menuPrincipal;
        [SerializeField] private SpriteRenderer tituloMenu;
        [SerializeField] private Tarjeta[] tarjetas;
        private bool tituloVisible;

        private void Awake()
        {
            cerrar.onClick.AddListener(Cerrar);
            foreach (var tarjeta in tarjetas)
                tarjeta.accion.onClick.AddListener(() => ProgresoColeccionables.AlternarEquipamiento(tarjeta.accesorio));
            panel.SetActive(false);
        }

        private void OnEnable() => ProgresoColeccionables.Cambio += Actualizar;
        private void OnDisable() => ProgresoColeccionables.Cambio -= Actualizar;

        public void Abrir()
        {
            panel.SetActive(true);
            menuPrincipal.interactable = false;
            menuPrincipal.blocksRaycasts = false;
            if (tituloMenu)
            {
                tituloVisible = tituloMenu.enabled;
                tituloMenu.enabled = false;
            }
            Actualizar();
            if (EventSystem.current)
                EventSystem.current.SetSelectedGameObject(cerrar.gameObject);
        }

        public void Cerrar()
        {
            panel.SetActive(false);
            menuPrincipal.interactable = true;
            menuPrincipal.blocksRaycasts = true;
            if (tituloMenu)
                tituloMenu.enabled = tituloVisible;
            if (EventSystem.current)
                EventSystem.current.SetSelectedGameObject(abrir.gameObject);
        }

        private void Actualizar()
        {
            foreach (var tarjeta in tarjetas)
            {
                bool disponible = ProgresoColeccionables.Desbloqueado(tarjeta.accesorio);
                bool equipado = ProgresoColeccionables.Equipado(tarjeta.accesorio);
                tarjeta.nombre.text = tarjeta.accesorio.Nombre;
                tarjeta.icono.sprite = tarjeta.accesorio.ImagenInventario;
                tarjeta.icono.color = disponible ? Color.white : new Color(.24f, .29f, .39f, .7f);
                tarjeta.estado.text = equipado ? "Equipado" : disponible ? "Desbloqueado" : "Por descubrir";
                tarjeta.estado.color = equipado ? new Color(.53f, .90f, .72f) : new Color(.92f, .79f, .54f);
                tarjeta.accion.interactable = disponible;
                tarjeta.textoAccion.text = equipado ? "Quitar" : "Equipar";
                tarjeta.candado.SetActive(!disponible);
            }
        }
    }
}
