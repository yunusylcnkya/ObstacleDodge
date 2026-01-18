using UnityEngine;

public class Scorer : MonoBehaviour
{
    private int _hit;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit")
        {

            _hit++;
            Debug.Log("you hitted" + _hit);
        }

    }
}
