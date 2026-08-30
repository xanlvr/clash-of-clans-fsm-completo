using UnityEngine;

public class TeamA_Unit_DestroyerFSM_Search : Unit_Abstract<TeamA_Unit_DestroyerManager>
{
    public override void EnterState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer: Procurando a torre...");
    }

    public override void UpdateState(TeamA_Unit_DestroyerManager manager)
    {
        // Procura SOMENTE por torres inimigas
        RaycastHit[] hits = Physics.SphereCastAll(
            manager.transform.position,
            Team_Base.destroyerSearchRay,
            Vector3.forward,
            0f
        );

        foreach (RaycastHit hit in hits)
        {
            // Procura APENAS por torre
            if (hit.collider.CompareTag("EnemyTower"))
            {
                manager.currentTarget = hit.collider.transform;
                manager.SetState(manager.MoveState);
                return;
            }
        }
    }

    public override void ExitState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer: Saindo de SEARCH");
    }
}
