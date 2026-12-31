using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public abstract class Enemy : characters
{
    public List<Transform> ListContactPlayers1 = new List<Transform>();
    Collider[] hitColliders = new Collider[4];

    float distance1 = 20f;
    float distance2 = 20f;
    protected float _delay = 2;
    [SerializeField] protected GameObject _weaponMeele;
    protected NavMeshAgent _agent;

    public bool _isStoppedEnemy { get; protected set; }
    public float distanceToPlayer { get; protected set; }
    public float detectionRadius { get; protected set; } = 10f;
    public Vector3 _destinationMove { get; protected set; }
    public Transform _newTarget { get; protected set; }
    public bool _isAttacking { get; protected set; } = false;
    public bool _isCooldown { get; protected set; }
    protected Player _playerScript;
    [SerializeField]protected Transform _rangeCheck;
    protected Transform _rangeTarget;
    // protected Transform _convertToPosition;
    int _cantColliders;
    public float rangeDistance = 5f;
    protected RaycastHit _hit;
    public LayerMask hitLayer;

    public override void OnNetworkSpawn()
    {
        _agent = GetComponent<NavMeshAgent>();

        _agent.speed = _speed;//Cambiamos la velocidad del agente.

        if (!IsOwner) return;
        _currentHealth.Value = _maxHealth;
    }

    public abstract void MoveEnemy(); //Movimiento del enemigo.
    protected void SetAttacking()
    {
        _isAttacking = false;
    }
    public abstract void AttackEnemy(); //Ataque del enemigo.

    public void Target() 
    {
        distanceToPlayer = detectionRadius + 1;

            _cantColliders = Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, hitColliders, hitLayer);
            int indexp = 0;

            for (int i = 0; i < _cantColliders; i++)
            {
                _player = hitColliders[i].GetComponent<Transform>();

                if (_cantColliders != 1 && _cantColliders > 0)
                {

                    if (distance1 != distance2)
                    {


                        //_player = hitColliders[i].GetComponent<Transform>();
                        distance2 = Vector3.Distance(transform.position, _player.position);

                        if (distance1 < distance2)
                        {

                            _player = hitColliders[indexp].GetComponent<Transform>();

                            //distance2 = detectionRadius;
                            _newTarget = _player;
                            distance2 = detectionRadius;
                            distance1 = detectionRadius;
                        }
                        else
                        {
                            indexp = i;


                            _player = hitColliders[indexp].GetComponent<Transform>();
                            //distance1 = Vector3.Distance(transform.position, _player.position);
                            _newTarget = _player;
                            distance1 = detectionRadius;
                            distance2 = detectionRadius;
                        }
                    }
                    else
                    {


                        //_player = hitColliders[i].GetComponent<Transform>();
                        distance1 = Vector3.Distance(transform.position, _player.position);

                        //_newTarget = _player;

                        indexp = i;
                    }

                    distanceToPlayer = Vector3.Distance(transform.position, _newTarget.position);
                }
                else
                {
                    _newTarget = _player;

                    distanceToPlayer = Vector3.Distance(transform.position, _newTarget.position);
                    //Debug.Log("Colinsiones dentro: " + hitColliders[i]);
                }
            }

        
        // Debug.Log("Hay un total de: " + _cantColliders + " de players en la colision");
    }

    public override void TakeDamage(int amount, NetworkObject playerObject) // Usamos este metodo en public para que pueda ser llamado y bajar vida.
    {
        if (_isDie) return;

        NetworkObject currentPlayer = playerObject;

        UpdateCurrentHealthServerRpc(amount);
        _isDamaged = true;

        if (_currentHealth.Value <= 0) // Cuando la vida menor o igual a cero morimos.
        {
            QuestsManager questManager = currentPlayer.GetComponent<QuestsManager>();
            PlayerLevel levelManager = currentPlayer.GetComponent<PlayerLevel>();

            if (questManager != null && levelManager != null)
            {
                levelManager.AddXP(_xpReward);
                questManager.UpdateObjectiveRpc(tag);
                _isDie = true;
            }
        }
    }

    [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Everyone)]
    public void UpdateCurrentHealthServerRpc(int amount)
    {
      _currentHealth.Value -= amount; // Se resta el daño de la cantidad de vida actual.
    }

    protected override void Die()
    {
        DespawnEnemyServerRpc();
    }

    [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Everyone)]

    public void DespawnEnemyServerRpc()
    {
        GetComponent<NetworkObject>().Despawn(true);//Se destruye el item.
    }


    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}