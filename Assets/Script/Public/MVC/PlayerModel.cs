using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModel
{
    private int maxHealth;
    private float maxEnergy;
    private Observer<int> _health;
    private Observer<float> _energy;
    public Observer<int> Health
    {
        get{ return _health;}
    }
    public Observer<float> Energy
    {
        get{ return _energy;}
    }
    public int HealthValue
    {
        get
        {
            return _health.Value;
        }
        set
        {
            _health.Value = Mathf.Clamp(value,0,maxHealth);
        }
    }
    public float EnergyValue
    {
        get
        {
            return _energy.Value;
        }
        set
        {
            _energy.Value = Mathf.Clamp(value,0,maxEnergy);
        }
    }
    
    public PlayerModel(int MaxHealth,float MaxEnergy)
    {
        maxHealth = MaxHealth;
        maxEnergy = MaxEnergy;
        _health = new Observer<int>(MaxHealth);
        _energy = new Observer<float>(0);
    }
}
