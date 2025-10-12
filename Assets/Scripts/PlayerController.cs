using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    private CharacterController _controller;
    private PlayerInput _playerInput;

    private InputAction _moveAction;
    private InputAction _lookAction;
    private InputAction _jumpAction;
    private InputAction _dashAction;
    private InputAction _aimAction;

    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private Vector3 _playerGravity;

    
    [SerializeField] private float _movementSpeed = 5f;
    [SerializeField] private float _smoothTime = 0.2f;

    
    [SerializeField] private float _jumpHeight = 2f;
    [SerializeField] private float _dashForce = 8f;

    
    [SerializeField] private float _gravity = -9.81f;

    
    [SerializeField] private Transform _sensor;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _sensorRadius = 0.2f;

    private float _turnSmoothVelocity;
    private Transform _mainCamera;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();

        if (_playerInput == null)
        {
            Debug.LogError("⚠️ No se encontró PlayerInput. Asegúrate de agregarlo al objeto del jugador.");
            enabled = false;
            return;
        }

        // Obtener el mapa de acciones "Player"
        var playerMap = _playerInput.actions.FindActionMap("Player", true);

        // Asignar acciones
        _moveAction = playerMap.FindAction("Move", true);
        _lookAction = playerMap.FindAction("Look", true);
        _jumpAction = playerMap.FindAction("Jump", false);
        _dashAction = playerMap.FindAction("Dash", false);
        _aimAction = playerMap.FindAction("Aim", false);

        _mainCamera = Camera.main.transform;
    }

    private void Update()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();
        _lookInput = _lookAction.ReadValue<Vector2>();

        if (_aimAction != null && _aimAction.IsInProgress())
            AimMovement();
        else
            Movement();

        if (_jumpAction != null && _jumpAction.WasPressedThisFrame() && IsGrounded())
            Jump();

        if (_dashAction != null && _dashAction.WasPressedThisFrame())
            Dash();

        ApplyGravity();
    }

    
    private void Movement()
    {
        Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y);

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + _mainCamera.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, _smoothTime);
            transform.rotation = Quaternion.Euler(0, angle, 0);

            Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
            _controller.Move(moveDir.normalized * _movementSpeed * Time.deltaTime);
        }
    }

    
    private void AimMovement()
    {
        Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y);

        float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, _mainCamera.eulerAngles.y, ref _turnSmoothVelocity, _smoothTime);
        transform.rotation = Quaternion.Euler(0, smoothAngle, 0);

        if (direction.magnitude >= 0.1f)
        {
            Vector3 moveDir = Quaternion.Euler(0, _mainCamera.eulerAngles.y, 0) * direction;
            _controller.Move(moveDir.normalized * _movementSpeed * Time.deltaTime);
        }
    }

    
    private void Jump()
    {
        _playerGravity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
    }


    private void Dash()
    {
        Vector3 dashDir = transform.forward * _dashForce;
        _controller.Move(dashDir * Time.deltaTime);
    }

    
    private void ApplyGravity()
    {
        if (IsGrounded() && _playerGravity.y < 0)
            _playerGravity.y = -2f;

        _playerGravity.y += _gravity * Time.deltaTime;
        _controller.Move(_playerGravity * Time.deltaTime);
    }

    
    private bool IsGrounded()
    {
        return Physics.CheckSphere(_sensor.position, _sensorRadius, _groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (_sensor != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_sensor.position, _sensorRadius);
        }
    }
}
