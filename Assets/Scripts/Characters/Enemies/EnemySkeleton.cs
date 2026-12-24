using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class EnemySkeleton : Enemy
{
    public int  count = 0;
    public bool _isChildren;

    public static event Action OnChildrenDie;
    public override void OnNetworkSpawn()
    {
        _agent = GetComponent<NavMeshAgent>();
        _playerScript = GetComponent<Player>();//Tomamos el Transform del objeto PLAYER.
        _agent.speed = _speed;//Cambiamos la velocidad del agente.

        if (!IsOwner) return;
        _currentHealth.Value = _maxHealth;
    }

    public override void OnNetworkDespawn()
    {
        OnChildrenDie?.Invoke();
    }

    public void SetIsChildren() 
    {
        _isChildren = true;
    }

    public override void MoveEnemy()
    {
         Target();

        if (_newTarget != null) {
            if (distanceToPlayer < 4 || distanceToPlayer > detectionRadius)
            {
                _agent.isStopped = true;

                Vector3 direction = (_player.position - transform.position);
                direction.y = 0;

                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 360f * Time.deltaTime);
            }
            else
            {
                _agent.isStopped = false;
                _agent.SetDestination(_newTarget.position);
            }
        }
    }
    private IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(1.5f);

        _isCooldown = false;

        Debug.Log($"Pasaron 2 segs.");
    }
    public override void AttackEnemy()
    {
        if (_isAttacking || _isCooldown) return;

        if (!Physics.Raycast(_rangeCheck.position,transform.forward,out _hit,rangeDistance, hitLayer))return;
        _isAttacking = true;
        _isCooldown = true;
        count++;
        Debug.Log($"Cantidad de veces en ataque: "+count);

        StartCoroutine(Cooldown());
        Debug.DrawLine(_rangeCheck.position, _hit.point, Color.red); //Dibuja en la escena el rayo de deteccion.
    }
    

}
