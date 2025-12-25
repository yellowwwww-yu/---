using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField]private GameObject heart;
    private List<HeartUI> hearts = new List<HeartUI>();

    public void Initialize(int MaxHealth)
    {
        if(hearts.Count == 0)
        {
            for(int i = 0; i<MaxHealth; i++)
            {
                GameObject heartObj = Instantiate(heart,this.transform);
                hearts.Add(heartObj.GetComponent<HeartUI>());
            }
        }
    }

    public void OnHealthChanged(int oldValue,int newValue)
    {
        if (newValue < oldValue)
        {
            for(int i = newValue; i<oldValue; i++)
            {
                hearts[i].Crushing();
            }
        }
        else
        {
            for(int i = oldValue; i<newValue; i++)
            {
                hearts[i].Recovery();
            }
        }
    }
}
