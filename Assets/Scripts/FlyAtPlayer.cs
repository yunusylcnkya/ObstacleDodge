using System;
using Unity.VisualScripting;
using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, bir objeyi (örneğin düşman veya mermi) 
oyuncuya doğru hareket ettirir ve oyuncuya ulaşınca yok eder.
*/

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform _player;   // Hedef oyuncu
    private Vector3 _playerPosition;       // Oyuncunun pozisyonu
    [SerializeField] private float _moveSpeed; // Objeyi ne kadar hızlı hareket ettireceğimiz

    void Start()
    {
        _playerPosition = _player.transform.position; // Oyuncunun başlangıç pozisyonunu al
    }

    // Oyuncuya ulaşıldığında objeyi yok eder
    private void DestroyWhenReached()
    {
        if (transform.position == _playerPosition)
        {
            Destroy(this.gameObject);
        }
    }

    void Update()
    {
        // Objeyi her frame oyuncuya doğru hareket ettir
        transform.position = Vector3.MoveTowards(transform.position, _playerPosition, _moveSpeed * Time.deltaTime);

        // Oyuncuya ulaşıldı mı kontrol et
        DestroyWhenReached();
    }
}
