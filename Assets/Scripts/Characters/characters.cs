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
    [SerializeField]private int _maxHealth;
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

    public void TakeDamage(int amount) // Usamos este metodo en public para que pueda ser llamado y bajar vida.
    {
        if (!IsOwner) return;

        int counter = 0;
        _currentHealth.Value -= amount; // Se resta el daño de la cantidad de vida actual.
        _isDamaged = true;
        //Debug.Log("Vida actual: " + _currentHealth); // Mostramos en consola cuánta vida queda.
        if (_currentHealth.Value <= 0) // Cuando la vida menor o igual a cero morimos.
        {
            QuestsManager questManager = _player.GetComponentInParent<QuestsManager>();

            if (questManager != null)
            {
                questManager.UpdateObjectiveRpc(tag);
            }
            _isDie = true;

            if (tag == "Player") return;
            OnReturnExp?.Invoke(_xpReward);
            counter++;
        }
        Debug.Log($"Devolvemos {_xpReward} de parte de: {this.gameObject}. Contidad de veces: {counter}");
    }

    protected abstract void Die();
}
