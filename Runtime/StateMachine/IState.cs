using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IState
{
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void UpdateState() { }
    public virtual void FixedUpdateState() { }
}
public interface IState<SM, S> : IState
    where SM : IStateMachine<SM, S>
    where S : IState<SM, S>
{
    public SM StateMachine { get; set; }

    public void SetStateInternal(S state)
    {
        StateMachine.SetStateInternal(state);
    }


    bool Equals(S other);
}
