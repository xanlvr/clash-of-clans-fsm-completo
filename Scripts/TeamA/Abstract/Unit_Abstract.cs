using UnityEngine;

public abstract class Unit_Abstract<T> where T : Team_Base
{
    public abstract void EnterState(T manager);
    public abstract void UpdateState(T manager);
    public abstract void ExitState(T manager);
}
