using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyShoot : Enemy
{
    [SerializeField]private GameObject _bulletEnemyPrefab;
    private bool _isShooting;
    [SerializeField] private Animator _animator;

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
    }
    public override void OnNetworkSpawn()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = _speed;//Cambiamos la velocidad del agente.
    }

    void Update()
    {
      MoveEnemy();
      OnUpdateAnimations();
      AttackEnemy();
    }

    public override void MoveEnemy()
    {

        Target();

        if (_newTarget != null)
        {
            if (distanceToPlayer < 7 || distanceToPlayer > detectionRadius)
            {
                _agent.isStopped = true;
                _inMove = false;
                Vector3 direction = (_player.position - transform.position);
                direction.y = 0;

                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 360f * Time.deltaTime);
            }
            else
            {
                _agent.isStopped = false;
                _inMove = true;
                _agent.SetDestination(_newTarget.position);
            }
        }
        Debug.Log("DetectionRadius: "+detectionRadius);
    }

    private IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(2.5f);

        _isCooldown = false;
        _isAttacking = false;

        Debug.Log($"Pasaron 2 segs.");
    }
    public override void AttackEnemy()
    {
        if (_isAttacking || _isCooldown) return;
        if (Physics.Raycast(_rangeCheck.position, transform.forward, out _hit, rangeDistance, hitLayer))
        {
            Debug.Log($"Estamos atacando");
            _isAttacking = true;
            _animator.SetTrigger("isAttacking");
            _isCooldown = true;
            StartCoroutine(Cooldown());
        }
            Debug.DrawLine(_rangeCheck.position, _hit.point, Color.red);
    }

    public void ProjectileLaunch() 
    {
        Vector3 direction = (_player.position - transform.position).normalized;
        GameObject generatedBullet = Instantiate(_bulletEnemyPrefab, _rangeCheck.position, _rangeCheck.rotation);
        BulletEnemy bulletComponent = generatedBullet.GetComponent<BulletEnemy>();
        bulletComponent.setDirectionBullet(direction);
        Debug.Log("Tenemos lanzado el proyect");
    }

    public void OnUpdateAnimations()
    {
        _animator.SetBool("isMove", _inMove);
        _animator.SetBool("isDamaged", _isDamaged);
        _animator.SetBool("isDie", _isDie);
    }
}
