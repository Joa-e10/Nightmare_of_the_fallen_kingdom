using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class EnemyEye : Enemy
{
    public override void OnNetworkSpawn()
    {
        _currentHealth.Value = 50;
        _agent = GetComponent<NavMeshAgent>();
        //_playerScript = GetComponent<Player>();//Tomamos el Transform del objeto PLAYER.
        _agent.speed = _speed;//Cambiamos la velocidad del agente.
    }

    public override void MoveEnemy()
    {
        Target();

        if (_newTarget != null)
        {
            if (distanceToPlayer < 4 || distanceToPlayer > detectionRadius)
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
        else 
        {
            _agent.isStopped = true;
            _inMove = false;
        }
    }
    private IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(2f);
        _isCooldown = false;
        _isAttacking = false;

        Debug.Log($"Pasaron 2 segs.");
    }
    public override void AttackEnemy()
    {
        if (_isAttacking || _isCooldown) return;
        if (Physics.Raycast(_rangeCheck.position, transform.forward, out _hit, rangeDistance, hitLayer)) 
        {
            _isAttacking = true;
            _animator.SetTrigger("isAttacking");
            _isCooldown = true;

            Debug.Log($"Cantidad de veces en ataque: ");

            StartCoroutine(Cooldown());
        }
        Debug.DrawLine(_rangeCheck.position, _hit.point, Color.red); //Dibuja en la escena el rayo de deteccion.
    }

    public void OnUpdateAnimations()
    {
        _animator.SetBool("isMove", _inMove);
        _animator.SetBool("isDamaged", _isDamaged);
        _animator.SetBool("isDie", _isDie);
    }
    private void FixedUpdate()
    {
      MoveEnemy();
      AttackEnemy();
      OnUpdateAnimations();
    }
}
