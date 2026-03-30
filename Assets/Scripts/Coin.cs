using UnityEngine;

public class Coin : MonoBehaviour
{
    private new Collider2D collider;
    private Animator animator;

    void OnTriggerEnter2D(Collider2D c)
    {
        collider.enabled = false;
        animator.SetTrigger("Done");
        Destroy(gameObject, 1);

        c.GetComponent<Player>().AddCoin(1);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }
}
