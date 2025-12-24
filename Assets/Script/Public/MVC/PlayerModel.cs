using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModel
{
    public Observer<float> Health;
    public Observer<float> Energy;
    public PlayerModel(float health,float energy)
    {
        Health = new Observer<float>(health);
        Energy = new Observer<float>(energy);
    }
}
