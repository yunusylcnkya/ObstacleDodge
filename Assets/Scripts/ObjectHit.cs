using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, bir obje oyuncuya çarptığında:

- Konsola "hitted" yazar
- Objeyi siyah renge boyar
- Objeyi "Hit" olarak işaretler (tag değiştirir)
*/

public class ObjectHit : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        // Eğer çarpan obje Player ise
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("hitted"); // Konsola yaz

            // Objeyi siyah yap
            GetComponent<MeshRenderer>().material.color = Color.black;

            // Objeyi "Hit" olarak işaretle
            gameObject.tag = "Hit";
        }
    }
}
