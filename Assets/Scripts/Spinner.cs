using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] private float _xSpinnigSpeed = 2f;
    [SerializeField] private float _ySpinnigSpeed = 2f;
    [SerializeField] private float _zSpinnigSpeed = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(_xSpinnigSpeed * Time.deltaTime, _ySpinnigSpeed * Time.deltaTime, _zSpinnigSpeed * Time.deltaTime);
    }
}
