using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelControl
{
    private PlayerModel model;

    public ModelControl(PlayerModel model)
    {
        this.model = model;
    }

    public void TakeDamage(float damage)
    {
        model.HealthValue -= (int)damage;
    }

    public void Heal(float value)
    {
        model.HealthValue += (int)value;
    }

    public void ReduceEnergy(float value)
    {
        model.EnergyValue -= value;
    }

    public void AddEnergy(float value)
    {
        model.EnergyValue += value;
        Debug.Log(model.EnergyValue);
    }
}
