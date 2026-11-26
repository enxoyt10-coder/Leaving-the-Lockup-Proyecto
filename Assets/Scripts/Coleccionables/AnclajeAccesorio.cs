using System;
using UnityEngine;

namespace LeavingTheLockup.Coleccionables
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(100)]
    public sealed class AnclajeAccesorio : MonoBehaviour
    {
        [Serializable]
        private struct Pose
        {
            public Sprite fotograma;
            public Texture2D textura;
            public Rect recorte;
            public Vector2 corona;
            public float anchoCabeza;
            public float giro;
            public bool mirarIzquierda;
        }

        [SerializeField] private AccesorioCosmetico accesorio;
        [SerializeField] private AccesorioCosmetico[] accesoriosAlternativos;
        [SerializeField] private SpriteRenderer personaje;
        [SerializeField] private SpriteRenderer accesorioVisible;
        [SerializeField] private Pose[] poses;
        private AccesorioCosmetico equipado;

        private void OnEnable()
        {
            ProgresoColeccionables.Cambio += ActualizarEquipamiento;
            ActualizarEquipamiento();
        }

        private void OnDisable()
        {
            ProgresoColeccionables.Cambio -= ActualizarEquipamiento;
            if (accesorioVisible)
                accesorioVisible.enabled = false;
        }

        private void ActualizarEquipamiento()
        {
            equipado = ProgresoColeccionables.Equipado(accesorio) ? accesorio : null;
            if (!equipado && accesoriosAlternativos != null)
            {
                foreach (var alternativa in accesoriosAlternativos)
                {
                    if (!ProgresoColeccionables.Equipado(alternativa))
                        continue;

                    equipado = alternativa;
                    break;
                }
            }
            Dibujar();
        }

        private void LateUpdate() => Dibujar();

        private void Dibujar()
        {
            if (!accesorioVisible)
                return;

            accesorioVisible.enabled = false;
            if (!equipado || !personaje || !personaje.enabled || personaje.forceRenderingOff ||
                !personaje.sprite || !equipado.SpriteEquipado || poses == null)
                return;

            foreach (var pose in poses)
            {
                if (pose.anchoCabeza <= 0 || !Coincide(pose, personaje.sprite))
                    continue;

                DibujarPose(pose);
                break;
            }
        }

        private static bool Coincide(Pose pose, Sprite sprite)
        {
            return pose.fotograma
                ? pose.fotograma == sprite
                : pose.textura == sprite.texture && pose.recorte == sprite.rect;
        }

        private void DibujarPose(Pose pose)
        {
            Sprite gorro = equipado.SpriteEquipado;
            float signoX = personaje.flipX ? -1 : 1;
            float signoY = personaje.flipY ? -1 : 1;
            var posicion = pose.corona + equipado.AjusteRelativo * pose.anchoCabeza;
            var espacio = personaje.transform;
            var destino = accesorioVisible.transform;
            destino.position = espacio.TransformPoint(new Vector3(posicion.x * signoX, posicion.y * signoY, 0));
            destino.position += Vector3.back * .012f;
            destino.rotation = espacio.rotation * Quaternion.Euler(0, 0, pose.giro * signoX * signoY);
            destino.localScale = Vector3.one * (pose.anchoCabeza * equipado.AnchoRelativo / gorro.bounds.size.x);
            accesorioVisible.sprite = gorro;
            accesorioVisible.flipX = pose.mirarIzquierda ^ personaje.flipX;
            accesorioVisible.flipY = personaje.flipY;
            accesorioVisible.sortingLayerID = personaje.sortingLayerID;
            accesorioVisible.sortingOrder = personaje.sortingOrder;
            accesorioVisible.maskInteraction = personaje.maskInteraction;
            accesorioVisible.color = personaje.color;
            accesorioVisible.enabled = true;
        }
    }
}
