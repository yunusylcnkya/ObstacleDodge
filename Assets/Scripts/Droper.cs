using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, bir objeyi belirli bir süre bekledikten sonra “düşürür” ve görünür yapar.

- Başlangıçta obje görünmez ve havada durur
- Belirli süre geçince obje görünür olur ve yere düşer
*/

public class Droper : MonoBehaviour
{
    [SerializeField] private float _waitingSecond = 2f; // Kaç saniye bekleyeceği

    private MeshRenderer _meshRenderer; // Objeyi görünür/kaybolur yapmak için
    private Rigidbody _rigidBody;       // Objenin fizik hareketleri için

    void Start()
    {
        _rigidBody = GetComponent<Rigidbody>(); // Rigidbody bul
        _meshRenderer = GetComponent<MeshRenderer>(); // Renderer bul
        _meshRenderer.enabled = false;          // Başlangıçta görünmez yap
        _rigidBody.useGravity = false;          // Başlangıçta yere düşmesin
    }

    void Update()
    {
        Debug.Log(Time.time); // Zamanı konsola yaz (isteğe bağlı)

        // Eğer bekleme süresi geçtiyse
        if (Time.time > _waitingSecond)
        {
            _meshRenderer.enabled = true;   // Objeyi görünür yap
            _rigidBody.useGravity = true;   // Artık yerçekimiyle düşsün
        }
    }
}
