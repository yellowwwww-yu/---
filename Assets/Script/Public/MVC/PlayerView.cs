using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerView : MonoBehaviour
{
    private PlayerModel model;

    public void Bind(PlayerModel model)
    {
        this.model = model;
        model.Health.OnValueChanged += OnHealthChanged;
        model.Energy.OnValueChanged += OnEnergyChanged;
    }

    private void OnDestroy()
    {
        if (model!=null)
        {
            model.Health.OnValueChanged -= OnHealthChanged;
            model.Energy.OnValueChanged -= OnEnergyChanged;
        }
    }

    private void OnHealthChanged(float oldValue,float newValue)
    {
        
    }

    private void OnEnergyChanged(float oldValue,float newValue)
    {
        
    }
}
