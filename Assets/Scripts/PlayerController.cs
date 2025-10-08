using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController _controller;

    private InputAction _moveAction;

    private Vector2 _moveInput;
    private InputAction _jumpAction;

    [SerializeField] private float _movementSpeed = 5;
    [SerializeField] private float _jumpHeight = 2;

    //gravedad

    [SerializeField] private float _gravity = -9.81f;
   
    [SerializeField] private Vector3 _playerGravity;

    //groundsensor

    [SerializeField] Transform _sensor;

    [SerializeField] LayerMask _groundLayer;

    [SerializeField] float _senesorRadius;

    void Awake()
    {
        _controller = GetComponent <CharacterController>();
        _moveAction = InputSystem.actions["Move"];
        _jumpAction = InputSystem.actions["Jump"];
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MovimientoCutre();

        if(_jumpAction.WasPressedThisFrame() && IsGrounded())
        {
            Jump();
        }
        Gravity();
    }

    void MovimientoCutre()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();

        Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y);

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; // para que el personaje gire la cabeza
        transform.rotation = Quaternion.Euler(0, targetAngle, 0);

        _controller.Move(direction.normalized * _movementSpeed * Time.deltaTime);
    }

    
    void Jump()
    {
        _playerGravity.y = Mathf.Sqrt(_jumpHeight * -2 * _gravity);

        _controller.Move(_playerGravity * Time.deltaTime);
    }
    
    void Gravity()
    {
        if(!IsGrounded())
        {
            _playerGravity.y += _gravity * Time.deltaTime;
        }
        else if(IsGrounded() && _playerGravity.y < _gravity)
        {
            _playerGravity.y = _gravity;
        }

        _controller.Move(_playerGravity * Time.deltaTime);
    }

    bool IsGrounded()
    {
        return Physics.CheckSphere(_sensor.position, _senesorRadius, _groundLayer);
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_sensor.position, _senesorRadius);
    }
}
