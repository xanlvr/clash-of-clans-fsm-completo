using UnityEngine;

public abstract class Team_Base : MonoBehaviour
{
    // DESTROYER
    public const int destroyerMaxHealth = 50;
    public const int destroyerAttackDamage = 15;
    public const float destroyerMoveSpeed = 4f;
    public const float destroyerAttackRange = 2.5f;
    public const float destroyerAttackInterval = 2f;
    public const float destroyerSearchRay = 10f;

    // FIGHTER
    public const int fighterMaxHealth = 30;
    public const int fighterAttackDamage = 8;
    public const float fighterMoveSpeed = 5f;
    public const float fighterAttackRange = 2f;
    public const float fighterAttackInterval = 1.5f;
    public const float fighterSearchRay = 15f;
}
