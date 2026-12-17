using UnityEngine;
using System;

public class PlayerBombs : MonoBehaviour
{
    public Bomb bombPrefab;
    private int bombs;
    private Collider2D[] myColliders;
    public event Action<int> OnAddBombs;
    public event Action<int> OnBombsInit;

    public int Bombs => bombs;

    private void Awake()
    {
        myColliders = GetComponents<Collider2D>();
    }

    private void Start()
    {
        bombs = 0;
        OnBombsInit?.Invoke(bombs);
    }

    public void AddBombs(int amount)
    {
        bombs += amount;
        OnAddBombs?.Invoke(bombs);
    }

    private void OnBomb()
    {
        if (bombs <= 0) return;

        Bomb bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
        AddBombs(-1);
        Collider2D bombCollider = bomb.GetComponent<Collider2D>();
        foreach (Collider2D playerCollider in myColliders)
        {
            Physics2D.IgnoreCollision(bombCollider, playerCollider);
        }
    }

}
