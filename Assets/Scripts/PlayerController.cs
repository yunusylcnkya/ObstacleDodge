using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, oyuncunun hareket etmesini sağlar:

- WASD veya ok tuşlarıyla hareket
- Başlangıçta oyun talimatlarını konsola yazdırır
*/

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _playerMoveSpeed; // Oyuncunun hızı

    void Start()
    {
        PrintInstruction(); // Oyuncuya konsolda talimat göster
    }

    void Update()
    {
        MovePlayer(); // Her frame oyuncuyu hareket ettir
    }

    // Oyuncuyu tuşlarla hareket ettiren fonksiyon
    private void MovePlayer()
    {
        // X ekseni için yatay hareket
        float xValue = Input.GetAxis("Horizontal") * _playerMoveSpeed * Time.deltaTime;

        // Z ekseni için dikey hareket
        float zValue = Input.GetAxis("Vertical") * _playerMoveSpeed * Time.deltaTime;

        // Oyuncuyu taşı
        transform.Translate(xValue, 0f, zValue);
    }

    // Konsola talimat yazdır
    void PrintInstruction()
    {
        Debug.Log("Welcome to game");   // Oyuna hoşgeldin mesajı
        Debug.Log("Move using wasd");   // Hareket talimatı
    }
}
