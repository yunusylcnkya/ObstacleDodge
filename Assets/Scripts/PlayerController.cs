using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _playerMoveSpeed;
    void Start()
    {
        PrintInstruction();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();

    }

    private void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * _playerMoveSpeed * Time.deltaTime;
        float zValue = Input.GetAxis("Vertical") * _playerMoveSpeed * Time.deltaTime;

        transform.Translate(xValue, 0f, zValue);
    }

    void PrintInstruction()
    {
        Debug.Log("Welcome to game");
        Debug.Log("Move using wasd");
    }
}
