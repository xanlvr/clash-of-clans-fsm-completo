using UnityEngine;

public class TeamA_Unit_DestroyerFSM_Move : Unit_Abstract<TeamA_Unit_DestroyerManager>
{
    public override void EnterState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer: Movendo em direção à torre!");
    }

    public override void UpdateState(TeamA_Unit_DestroyerManager manager)
    {
        // Se perdeu o alvo, volta para SEARCH
        if (manager.currentTarget == null)
        {
            manager.SetState(manager.SearchState);
            return;
        }

        float distanceToTarget = Vector3.Distance(
            manager.transform.position,
            manager.currentTarget.position
        );

        // Se chegou perto, muda para ATTACK
        if (distanceToTarget <= Team_Base.destroyerAttackRange)
        {
            manager.SetState(manager.AttackState);
            return;
        }

        // Move em direção ao alvo
        Vector3 direction = (manager.currentTarget.position - manager.transform.position).normalized;
        manager.transform.position += direction * Team_Base.destroyerMoveSpeed * Time.deltaTime;
    }

    public override void ExitState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer: Saindo de MOVE");
    }
}
