using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModel: MonoBehaviour
{
    public int maxHealth;
    public float maxEnergy;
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
    
    public static PlayerModel instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

        _health = new Observer<int>(maxHealth);
        _energy = new Observer<float>(0);
    }
    
}
