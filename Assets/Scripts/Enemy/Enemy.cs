using UnityEngine;

[RequireComponent(typeof(EnemyMover))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _stopDistance = 2f;

    private EnemyMover _mover;
    
    private void Awake()
    {
        _mover = GetComponent<EnemyMover>();
    }

    private void FixedUpdate()
    {
        if (_target == null)
            return;
        
        Vector3 direction = _target.position - transform.position;
        direction.y = 0f;
        
        float distance = direction.magnitude;
        
        if (distance <= _stopDistance)
        {
            _mover.Stop();
            return;
        }
        
        _mover.Move(direction.normalized);
    }
}