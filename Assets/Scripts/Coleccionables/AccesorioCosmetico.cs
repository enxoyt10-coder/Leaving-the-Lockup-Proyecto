using UnityEngine;

namespace LeavingTheLockup.Coleccionables
{
    [CreateAssetMenu(menuName = "Leaving the Lockup/Accesorio cosmético")]
    public sealed class AccesorioCosmetico : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string nombre;
        [SerializeField, TextArea] private string descripcion;
        [SerializeField] private string escenaHallazgo;
        [SerializeField] private string categoria = "cabeza";
        [SerializeField] private Sprite imagenInventario;
        [SerializeField] private Sprite spriteEquipado;
        [SerializeField] private Sprite[] cortesDeTorso;
        [SerializeField, Min(.01f)] private float anchoRelativo = 1.1f;
        [SerializeField] private Vector2 ajusteRelativo;

        public string Id => id;
        public string Nombre => nombre;
        public string Descripcion => descripcion;
        public string EscenaHallazgo => escenaHallazgo;
        public string Categoria => categoria;
        public Sprite ImagenInventario => imagenInventario ? imagenInventario : spriteEquipado;
        public Sprite SpriteEquipado => spriteEquipado;
        public Sprite CorteDeTorso(int indice) =>
            cortesDeTorso != null && (uint)indice < (uint)cortesDeTorso.Length && cortesDeTorso[indice]
                ? cortesDeTorso[indice]
                : spriteEquipado;
        public float AnchoRelativo => anchoRelativo;
        public Vector2 AjusteRelativo => ajusteRelativo;
    }
}
