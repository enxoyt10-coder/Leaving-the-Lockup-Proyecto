using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public sealed class OrdenSalidaCelda : MonoBehaviour
{
    [SerializeField] private int ordenInterior = 2;
    [SerializeField] private int ordenExterior = 5;
    [SerializeField, Range(0f, 1f)] private float salidaNormalizada = 53f / 104f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        spriteRenderer.sortingOrder = ordenInterior;
    }

    private void LateUpdate()
    {
        if (!animator.isInitialized)
            return;

        // Este Animator reproduce un único estado de introducción.
        float progreso = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        int orden = progreso >= salidaNormalizada ? ordenExterior : ordenInterior;
        if (spriteRenderer.sortingOrder != orden)
            spriteRenderer.sortingOrder = orden;
    }
}
