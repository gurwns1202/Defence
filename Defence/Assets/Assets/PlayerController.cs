using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    
    private Rigidbody2D _rigidbody2d;
    
    private Vector2 _input =  Vector2.zero;
    private void Start()
    {
        _rigidbody2d = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rigidbody2d.linearVelocity = _input * _speed;
    }
    
    public void OnMove(InputAction.CallbackContext callback)
    {
        _input = callback.ReadValue<Vector2>();
    }

}
