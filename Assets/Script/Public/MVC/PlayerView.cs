using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerView : MonoBehaviour
{
    private PlayerModel model;
    [SerializeField]private HealthUI healthUI;
    [SerializeField]private EnergyUI energyUI;

    public void Bind(PlayerModel model)
    {
        this.model = model;
        model.Health.OnValueChanged += OnHealthChanged;
        model.Energy.OnValueChanged += OnEnergyChanged;
        Initialize();
    }

    private void OnDestroy()
    {
        if (model!=null)
        {
            model.Health.OnValueChanged -= OnHealthChanged;
            model.Energy.OnValueChanged -= OnEnergyChanged;
        }
    }

    private void Initialize()
    {
        healthUI.Initialize(model.maxHealth);
    }

    private void OnHealthChanged(int oldValue,int newValue)
    {
        // Debug.Log(newValue);
        healthUI.OnHealthChanged(oldValue,newValue);
    }

    private void OnEnergyChanged(float oldValue,float newValue)
    {
        float ratio = newValue/model.maxEnergy;
        float newPosY = -75 + 75*ratio;
        Debug.Log(newValue);
        energyUI.SetFillPos(newPosY);
        if (ratio > 0.3)
        {
            energyUI.OpenEyes();
        }
        else
        {
            energyUI.CloseEyes();
        }
    }
}
