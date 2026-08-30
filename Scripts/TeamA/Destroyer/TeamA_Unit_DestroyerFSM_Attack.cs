using UnityEngine;

public class TeamA_Unit_DestroyerFSM_Attack : Unit_Abstract<TeamA_Unit_DestroyerManager>
{
    private float timeSinceLastAttack = 0f;

    public override void EnterState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer: Atacando a torre!");
        timeSinceLastAttack = 0f;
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

        // Se saiu do range, volta para MOVE
        if (distanceToTarget > Team_Base.destroyerAttackRange)
        {
            manager.SetState(manager.MoveState);
            return;
        }

        // Incrementa tempo desde último ataque
        timeSinceLastAttack += Time.deltaTime;

        // Se passou o intervalo, ataca
        if (timeSinceLastAttack >= Team_Base.destroyerAttackInterval)
        {
            // Tenta atacar a torre
            if (manager.currentTarget.TryGetComponent<TeamA_Health>(out TeamA_Health towerHealth))
            {
                towerHealth.TakeDamage(Team_Base.destroyerAttackDamage);
                // Debug.Log($"Destroyer atacou a torre! Dano: {Team_Base.destroyerAttackDamage}");
            }

            timeSinceLastAttack = 0f;
        }
    }

    public override void ExitState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer: Saindo de ATTACK");
        timeSinceLastAttack = 0f;
    }
}
