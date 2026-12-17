using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float fuseTime = 2f;
    public float radius = 1.5f;
    public int damage = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke(nameof(Explode), fuseTime);
    }

    private void Explode()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        bool playerHit = false;
        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out BreakableWall wall))
            {
                wall.Break();
            }
            else if(!playerHit && hit.TryGetComponent(out PlayerHealth health))
            {
                health.AddHealth(-damage);
                playerHit = true;
            }
        }

        Destroy(gameObject);
    }
}
