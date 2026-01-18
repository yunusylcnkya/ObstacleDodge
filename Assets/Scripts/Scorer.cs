using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, oyuncunun kaç kere bir objeye çarptığını sayar ve
her çarpışmada konsola gösterir.
*/

public class Scorer : MonoBehaviour
{
    private int _hit; // Kaç kere çarpıldığını saklar

    void OnCollisionEnter(Collision collision)
    {
        // Eğer çarpılan obje daha önce "Hit" olarak işaretlenmemişse
        if (collision.gameObject.tag != "Hit")
        {
            _hit++; // Skoru 1 artır
            Debug.Log("you hitted " + _hit); // Konsola yaz
        }
    }
}
