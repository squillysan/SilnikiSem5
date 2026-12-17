using UnityEngine;

public class BombPickup : MonoBehaviour
{
    public int amount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerBombs player))
        {
            player.AddBombs(amount);
            Destroy(gameObject);
        }
    }
}
