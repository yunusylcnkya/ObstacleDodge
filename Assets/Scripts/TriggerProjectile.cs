using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod bir tetikleyici (trigger) görevi görür:

- Başta bağlı olan tüm projectile’leri kapatır (pasif yapar)
- Oyuncu tetikleyiciye çarptığında tüm projectile’leri aktif eder
- Sonra kendisini yok eder
*/

public class TriggerProjectile : MonoBehaviour
{
    [SerializeField] private GameObject[] _projectiles; // Tetiklendiğinde aktif olacak projeler

    void Start()
    {
        // Başlangıçta tüm projeleri kapat
        foreach (GameObject projectile in _projectiles)
        {
            projectile.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Eğer çarpan obje Player ise
        if (other.gameObject.tag == "Player")
        {
            // Tüm projeleri aktif et
            foreach (GameObject projectile in _projectiles)
            {
                projectile.SetActive(true);
            }
            // Bu trigger objesini yok et
            Destroy(gameObject);
        }
    }
}
