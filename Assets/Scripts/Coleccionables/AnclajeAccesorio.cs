using System;
using UnityEngine;

namespace LeavingTheLockup.Coleccionables
{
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
            public float altura;
            public float giro;
            public bool mirarIzquierda;
            [Range(0, 8)] public int corteDeTorso;
        }

        [SerializeField] private AccesorioCosmetico accesorio;
        [SerializeField] private AccesorioCosmetico[] accesoriosAlternativos;
        [SerializeField] private SpriteRenderer personaje;
        [SerializeField] private SpriteRenderer accesorioVisible;
        [SerializeField] private Pose[] poses;
        [SerializeField] private Transform hombros;
        [SerializeField] private Transform pelvis;
        [SerializeField] private Transform guanteCercano;
        [SerializeField] private Transform guanteLejano;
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
                !personaje.sprite || !equipado.SpriteEquipado)
                return;

            if (hombros && pelvis)
            {
                DibujarTorsoArticulado();
                return;
            }
            if (poses == null)
                return;

            foreach (var pose in poses)
            {
                if (pose.anchoCabeza <= 0 || !Coincide(pose, personaje.sprite))
                    continue;

                DibujarPose(pose);
                break;
            }
        }

        private void DibujarTorsoArticulado()
        {
            Transform destino = accesorioVisible.transform;
            var espacio = destino.parent;
            Vector3 cuello = espacio.InverseTransformPoint(hombros.position);
            Vector3 cadera = espacio.InverseTransformPoint(pelvis.position);
            Vector3 eje = cuello - cadera;
            if (eje.sqrMagnitude <= .0001f)
                return;

            Sprite arte = equipado.CorteDeTorso(CorteArticulado(espacio, cuello, eje.normalized));
            destino.localPosition = Vector3.Lerp(cadera, cuello, .49f) + Vector3.back * .012f;
            destino.localRotation = Quaternion.FromToRotation(Vector3.up, eje);
            destino.localScale = new Vector3(eje.magnitude * .79f * equipado.AnchoRelativo / arte.bounds.size.x,
                eje.magnitude * .94f / arte.bounds.size.y, 1);
            ConfigurarRender(arte, false);
        }

        private int CorteArticulado(Transform espacio, Vector3 cuello, Vector3 arriba)
        {
            var derecha = new Vector3(arriba.y, -arriba.x, 0);
            int izquierda = 0;
            int derecho = 0;
            MedirManga(guanteCercano, espacio, cuello, arriba, derecha, ref izquierda, ref derecho);
            MedirManga(guanteLejano, espacio, cuello, arriba, derecha, ref izquierda, ref derecho);
            return izquierda * 3 + derecho;
        }

        private static void MedirManga(Transform guante, Transform espacio, Vector3 cuello, Vector3 arriba,
            Vector3 derecha, ref int izquierda, ref int derecho)
        {
            if (!guante)
                return;

            var direccion = (espacio.InverseTransformPoint(guante.position) - cuello).normalized;
            float lateral = Vector3.Dot(direccion, derecha);
            float vertical = Vector3.Dot(direccion, arriba);
            int apertura = vertical > -.43f ? 2 : Mathf.Abs(lateral) > .42f ? 1 : 0;

            if (lateral < 0)
                izquierda = Mathf.Max(izquierda, apertura);
            else
                derecho = Mathf.Max(derecho, apertura);
        }

        private static bool Coincide(Pose pose, Sprite sprite)
        {
            return pose.fotograma
                ? pose.fotograma == sprite
                : pose.textura == sprite.texture && pose.recorte == sprite.rect;
        }

        private void DibujarPose(Pose pose)
        {
            Sprite arte = pose.altura > 0 ? equipado.CorteDeTorso(pose.corteDeTorso) : equipado.SpriteEquipado;
            float signoX = personaje.flipX ? -1 : 1;
            float signoY = personaje.flipY ? -1 : 1;
            var posicion = pose.corona + equipado.AjusteRelativo * pose.anchoCabeza;
            var espacio = personaje.transform;
            var destino = accesorioVisible.transform;
            destino.position = espacio.TransformPoint(new Vector3(posicion.x * signoX, posicion.y * signoY, 0));
            destino.position += Vector3.back * .012f;
            destino.rotation = espacio.rotation * Quaternion.Euler(0, 0, pose.giro * signoX * signoY);
            float ancho = pose.anchoCabeza * equipado.AnchoRelativo / arte.bounds.size.x;
            float alto = pose.altura > 0 ? pose.altura / arte.bounds.size.y : ancho;
            destino.localScale = new Vector3(ancho, alto, ancho);
            ConfigurarRender(arte, pose.mirarIzquierda ^ personaje.flipX);
        }

        private void ConfigurarRender(Sprite arte, bool girar)
        {
            accesorioVisible.sprite = arte;
            accesorioVisible.flipX = girar;
            accesorioVisible.flipY = personaje.flipY;
            accesorioVisible.sortingLayerID = personaje.sortingLayerID;
            accesorioVisible.sortingOrder = personaje.sortingOrder;
            accesorioVisible.maskInteraction = personaje.maskInteraction;
            accesorioVisible.color = personaje.color;
            accesorioVisible.enabled = true;
        }
    }
}
