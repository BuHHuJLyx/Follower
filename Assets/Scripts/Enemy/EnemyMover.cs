using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 4f;
    
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Move(Vector3 direction)
    {
        Vector3 velocity = direction * _moveSpeed;

        velocity.y = _rigidbody.linearVelocity.y;
        
        _rigidbody.linearVelocity = velocity;
    }

    public void Stop()
    {
        _rigidbody.linearVelocity = Vector3.zero;
    }
}