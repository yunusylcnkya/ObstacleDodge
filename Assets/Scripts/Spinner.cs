using UnityEngine;

/*
BU SCRIPT NE YAPIYOR?
---------------------
Bu kod, bir objeyi X, Y ve Z eksenlerinde döndürür.
- Obje sürekli dönüyor
- Hangi eksende ne kadar hızla döneceğini ayarlayabilirsin
*/

public class Spinner : MonoBehaviour
{
    [SerializeField] private float _xSpinnigSpeed = 2f; // X ekseni dönüş hızı
    [SerializeField] private float _ySpinnigSpeed = 2f; // Y ekseni dönüş hızı
    [SerializeField] private float _zSpinnigSpeed = 2f; // Z ekseni dönüş hızı

    void Start()
    {
        // Başlangıçta ekstra işlem yok
    }

    void Update()
    {
        // Her frame objeyi belirtilen hızlarla döndür
        transform.Rotate(
            _xSpinnigSpeed * Time.deltaTime,
            _ySpinnigSpeed * Time.deltaTime,
            _zSpinnigSpeed * Time.deltaTime
        );
    }
}
