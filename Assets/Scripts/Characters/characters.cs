using UnityEngine;
using Unity.Netcode;
using System;

public abstract class characters : NetworkBehaviour, IDamageable
{
    //Atributos de los personajes
    public bool _inMove { get; protected set; }
    public bool _isDamaged { get; protected set; }
    public bool _isDie;
    public int _speed = 4;
    [SerializeField] private QuestsManager _questsManager;
    protected Transform _player;//Este se reemplaza por ---> Una variable nueva.
    [SerializeField]protected int _maxHealth;
    protected NetworkVariable<int> _currentHealth = new NetworkVariable<int>(0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);
    [SerializeField] protected Animator _animator;



    public static event Action<string> OnReturnCharacterTag;
    public static event Action<int> OnReturnExp;

    [Header("Exp Reward")]
    [SerializeField] protected int _xpReward = 20;

    public void SetDamaged()
    {
        _isDamaged = false;
    }
    public int getlives()//Metodo GET para enviar el valor actual de "_currentHealth"
    {
        return _currentHealth.Value;
    }

    public bool GetStateDie() 
    {
        return _isDie;
    }
    public void SetStateDie(bool state)
    {
        _isDie = state;
    }

    public void setlives(int amount)//Metodo SET para actualizar el valor de "_currentHealth"
    {
        _currentHealth.Value += amount;

        if (_currentHealth.Value > _maxHealth) 
        {
            _currentHealth.Value = 100;
        }
    }

    public abstract void TakeDamage(int amount, NetworkObject playerObject); // Usamos este metodo en public para que pueda ser llamado y bajar vida.


    protected abstract void Die();
}
