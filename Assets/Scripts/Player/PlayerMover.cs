using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(InputReader))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    
    private CharacterController _characterController;
    private InputReader _inputReader;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _inputReader = GetComponent<InputReader>();
    }

    public void Move()
    {
        Vector3 moveDirection = _inputReader.Direction * _moveSpeed * Time.deltaTime;
        
        if (_characterController.isGrounded)
            _characterController.Move(moveDirection + Vector3.down);
        else
            _characterController.Move(_characterController.velocity + Physics.gravity * Time.deltaTime);
    }
}