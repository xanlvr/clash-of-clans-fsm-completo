using UnityEngine;

public class TeamA_Unit_DestroyerFSM_Death : Unit_Abstract<TeamA_Unit_DestroyerManager>
{
    public override void EnterState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer morreu!");
        manager.gameObject.SetActive(false);
    }

    public override void UpdateState(TeamA_Unit_DestroyerManager manager)
    {
        // Não faz nada enquanto está morto
    }

    public override void ExitState(TeamA_Unit_DestroyerManager manager)
    {
        // Debug.Log("Destroyer ressuscitou (não deveria acontecer)");
    }
}
