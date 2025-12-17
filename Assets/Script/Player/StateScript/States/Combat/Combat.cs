using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Combat : State
{
    public Combat(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }
    public override void SetUp()
    {
        children["normalAttack"] = new NormalAttack(cxt,playerSM);
        children["comboAttack"] = new ComboAttack(cxt,playerSM);
        children["upAttack"] = new UpAttack(cxt,playerSM);
        children["downAttack"] = new DownAttack(cxt,playerSM);
    }

    public override void OnEnter()
    {
        base.OnEnter();
        cxt.StartAttackCooling();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();        
    }
}
