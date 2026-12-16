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
    protected NetworkVariable<int> _maxHealth = new NetworkVariable<int>();
    [SerializeField] protected int _currentHealth = 100; // Permite controlar la vida del player.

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
        return _currentHealth;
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
        _currentHealth = _currentHealth + amount;

        if (_isDie && _currentHealth >= _maxHealth.Value) 
        {
            _isDie = true;
        }
    }

    public void TakeDamage(int amount) // Usamos este metodo en public para que pueda ser llamado y bajar vida.
    {
        int counter = 0;
        _currentHealth -= amount; // Se resta el daño de la cantidad de vida actual.
        _isDamaged = true;
        //Debug.Log("Vida actual: " + _currentHealth); // Mostramos en consola cuánta vida queda.
        if (_currentHealth <= 0) // Cuando la vida menor o igual a cero morimos.
        {
            OnReturnCharacterTag?.Invoke(tag);
            _isDie = true;

            if (tag == "Player") return;
            OnReturnExp?.Invoke(_xpReward);
            counter++;
        }
        Debug.Log($"Devolvemos {_xpReward} de parte de: {this.gameObject}. Contidad de veces: {counter}");
    }

    protected abstract void Die();
}
