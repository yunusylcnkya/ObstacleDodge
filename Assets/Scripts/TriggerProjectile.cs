using UnityEngine;

public class TriggerProjectile : MonoBehaviour
{
    [SerializeField] private GameObject[] _projectiles;

    void Start()
    {
        foreach (GameObject projectile in _projectiles)
        {
            projectile.SetActive(false);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            foreach (GameObject projectile in _projectiles)
            {
                projectile.SetActive(true);
            }
            Destroy(gameObject);
        }
    }
}
