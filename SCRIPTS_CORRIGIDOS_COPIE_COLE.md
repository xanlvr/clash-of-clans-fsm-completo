# ✅ TODOS OS SCRIPTS CORRIGIDOS - COPIE E COLE

---

## 📋 LISTA DE SCRIPTS

1. Unit_Abstract.cs
2. Team_Base.cs
3. TeamA_Unit_DestroyerFSM_Search.cs
4. TeamA_Unit_DestroyerFSM_Move.cs
5. TeamA_Unit_DestroyerFSM_Attack.cs
6. TeamA_Unit_DestroyerFSM_Death.cs
7. TeamA_Unit_FighterFSM_Search.cs
8. TeamA_Unit_FighterFSM_Move.cs
9. TeamA_Unit_FighterFSM_Attack.cs
10. TeamA_Unit_FighterFSM_Death.cs
11. TeamA_Unit_DestroyerManager.cs
12. TeamA_Unit_FighterManager.cs
13. TeamA_Health.cs

---

# 1️⃣ Unit_Abstract.cs

**Localização:** `Assets/Scripts/TeamA/Abstract/Unit_Abstract.cs`

```csharp
using UnityEngine;

public abstract class Unit_Abstract<T> where T : MonoBehaviour
{
    public abstract void EnterState(T manager);
    public abstract void UpdateState(T manager);
    public abstract void ExitState(T manager);
}
```

---

# 2️⃣ Team_Base.cs

**Localização:** `Assets/Scripts/TeamA/Abstract/Team_Base.cs`

```csharp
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
```

---

# 3️⃣ TeamA_Unit_DestroyerFSM_Search.cs

**Localização:** `Assets/Scripts/TeamA/Destroyer/TeamA_Unit_DestroyerFSM_Search.cs`

```csharp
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
```

---

# 4️⃣ TeamA_Unit_DestroyerFSM_Move.cs

**Localização:** `Assets/Scripts/TeamA/Destroyer/TeamA_Unit_DestroyerFSM_Move.cs`

```csharp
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
```

---

# 5️⃣ TeamA_Unit_DestroyerFSM_Attack.cs

**Localização:** `Assets/Scripts/TeamA/Destroyer/TeamA_Unit_DestroyerFSM_Attack.cs`

```csharp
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
```

---

# 6️⃣ TeamA_Unit_DestroyerFSM_Death.cs

**Localização:** `Assets/Scripts/TeamA/Destroyer/TeamA_Unit_DestroyerFSM_Death.cs`

```csharp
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
```

---

# 7️⃣ TeamA_Unit_FighterFSM_Search.cs

**Localização:** `Assets/Scripts/TeamA/Fighter/TeamA_Unit_FighterFSM_Search.cs`

```csharp
using UnityEngine;

public class TeamA_Unit_FighterFSM_Search : Unit_Abstract<TeamA_Unit_FighterManager>
{
    public override void EnterState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter: Procurando inimigos...");
    }

    public override void UpdateState(TeamA_Unit_FighterManager manager)
    {
        // Procura por QUALQUER inimigo (unidades OU torre)
        RaycastHit[] hits = Physics.SphereCastAll(
            manager.transform.position,
            Team_Base.fighterSearchRay,
            Vector3.forward,
            0f
        );

        foreach (RaycastHit hit in hits)
        {
            // Procura por unidades inimigas OU torre
            if (hit.collider.CompareTag("EnemyUnit") || hit.collider.CompareTag("EnemyTower"))
            {
                manager.currentTarget = hit.collider.transform;
                manager.SetState(manager.MoveState);
                return;
            }
        }
    }

    public override void ExitState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter: Saindo de SEARCH");
    }
}
```

---

# 8️⃣ TeamA_Unit_FighterFSM_Move.cs

**Localização:** `Assets/Scripts/TeamA/Fighter/TeamA_Unit_FighterFSM_Move.cs`

```csharp
using UnityEngine;

public class TeamA_Unit_FighterFSM_Move : Unit_Abstract<TeamA_Unit_FighterManager>
{
    public override void EnterState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter: Movendo em direção ao inimigo!");
    }

    public override void UpdateState(TeamA_Unit_FighterManager manager)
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
        if (distanceToTarget <= Team_Base.fighterAttackRange)
        {
            manager.SetState(manager.AttackState);
            return;
        }

        // Move em direção ao alvo
        Vector3 direction = (manager.currentTarget.position - manager.transform.position).normalized;
        manager.transform.position += direction * Team_Base.fighterMoveSpeed * Time.deltaTime;
    }

    public override void ExitState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter: Saindo de MOVE");
    }
}
```

---

# 9️⃣ TeamA_Unit_FighterFSM_Attack.cs

**Localização:** `Assets/Scripts/TeamA/Fighter/TeamA_Unit_FighterFSM_Attack.cs`

```csharp
using UnityEngine;

public class TeamA_Unit_FighterFSM_Attack : Unit_Abstract<TeamA_Unit_FighterManager>
{
    private float timeSinceLastAttack = 0f;

    public override void EnterState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter: Atacando!");
        timeSinceLastAttack = 0f;
    }

    public override void UpdateState(TeamA_Unit_FighterManager manager)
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
        if (distanceToTarget > Team_Base.fighterAttackRange)
        {
            manager.SetState(manager.MoveState);
            return;
        }

        // Incrementa tempo desde último ataque
        timeSinceLastAttack += Time.deltaTime;

        // Se passou o intervalo, ataca
        if (timeSinceLastAttack >= Team_Base.fighterAttackInterval)
        {
            // Tenta atacar unidade inimiga Fighter
            if (manager.currentTarget.TryGetComponent<TeamA_Unit_FighterManager>(out TeamA_Unit_FighterManager enemyFighter))
            {
                enemyFighter.UnitTakeDamage(Team_Base.fighterAttackDamage);
                // Debug.Log($"Fighter atacou outro Fighter! Dano: {Team_Base.fighterAttackDamage}");
            }
            // Tenta atacar Destroyer inimigo
            else if (manager.currentTarget.TryGetComponent<TeamA_Unit_DestroyerManager>(out TeamA_Unit_DestroyerManager enemyDestroyer))
            {
                enemyDestroyer.UnitTakeDamage(Team_Base.fighterAttackDamage);
                // Debug.Log($"Fighter atacou um Destroyer! Dano: {Team_Base.fighterAttackDamage}");
            }
            // Tenta atacar torre
            else if (manager.currentTarget.TryGetComponent<TeamA_Health>(out TeamA_Health towerHealth))
            {
                towerHealth.TakeDamage(Team_Base.fighterAttackDamage);
                // Debug.Log($"Fighter atacou a torre! Dano: {Team_Base.fighterAttackDamage}");
            }

            timeSinceLastAttack = 0f;
        }
    }

    public override void ExitState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter: Saindo de ATTACK");
        timeSinceLastAttack = 0f;
    }
}
```

---

# 🔟 TeamA_Unit_FighterFSM_Death.cs

**Localização:** `Assets/Scripts/TeamA/Fighter/TeamA_Unit_FighterFSM_Death.cs`

```csharp
using UnityEngine;

public class TeamA_Unit_FighterFSM_Death : Unit_Abstract<TeamA_Unit_FighterManager>
{
    public override void EnterState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter morreu!");
        manager.gameObject.SetActive(false);
    }

    public override void UpdateState(TeamA_Unit_FighterManager manager)
    {
        // Não faz nada enquanto está morto
    }

    public override void ExitState(TeamA_Unit_FighterManager manager)
    {
        // Debug.Log("Fighter ressuscitou (não deveria acontecer)");
    }
}
```

---

# 1️⃣1️⃣ TeamA_Unit_DestroyerManager.cs

**Localização:** `Assets/Scripts/TeamA/Managers/TeamA_Unit_DestroyerManager.cs`

```csharp
using UnityEngine;

public class TeamA_Unit_DestroyerManager : Team_Base
{
    // FSM States
    private Unit_Abstract<TeamA_Unit_DestroyerManager> currentState;
    public TeamA_Unit_DestroyerFSM_Search SearchState { get; private set; }
    public TeamA_Unit_DestroyerFSM_Move MoveState { get; private set; }
    public TeamA_Unit_DestroyerFSM_Attack AttackState { get; private set; }
    public TeamA_Unit_DestroyerFSM_Death DeathState { get; private set; }

    // Target
    public Transform currentTarget;

    // Health da unidade
    private int currentHealth;

    private void Awake()
    {
        // Inicializa os estados
        SearchState = new TeamA_Unit_DestroyerFSM_Search();
        MoveState = new TeamA_Unit_DestroyerFSM_Move();
        AttackState = new TeamA_Unit_DestroyerFSM_Attack();
        DeathState = new TeamA_Unit_DestroyerFSM_Death();

        // Começa no estado de SEARCH
        currentState = SearchState;

        // Inicializa a vida
        currentHealth = Team_Base.destroyerMaxHealth;
    }

    private void Start()
    {
        currentState.EnterState(this);
    }

    private void Update()
    {
        // Verifica se está morto
        if (currentHealth <= 0)
        {
            if (currentState != DeathState)
            {
                currentState.ExitState(this);
                currentState = DeathState;
                currentState.EnterState(this);
            }
            return;
        }

        // Atualiza o estado atual
        currentState.UpdateState(this);
    }

    // Método para mudar de estado
    public void SetState(Unit_Abstract<TeamA_Unit_DestroyerManager> newState)
    {
        currentState.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    // Método para receber dano (chamado quando a unidade é atacada)
    public void UnitTakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        // Debug.Log($"Destroyer recebeu {damageAmount} de dano. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            SetState(DeathState);
        }
    }
}
```

---

# 1️⃣2️⃣ TeamA_Unit_FighterManager.cs

**Localização:** `Assets/Scripts/TeamA/Managers/TeamA_Unit_FighterManager.cs`

```csharp
using UnityEngine;

public class TeamA_Unit_FighterManager : Team_Base
{
    // FSM States
    private Unit_Abstract<TeamA_Unit_FighterManager> currentState;
    public TeamA_Unit_FighterFSM_Search SearchState { get; private set; }
    public TeamA_Unit_FighterFSM_Move MoveState { get; private set; }
    public TeamA_Unit_FighterFSM_Attack AttackState { get; private set; }
    public TeamA_Unit_FighterFSM_Death DeathState { get; private set; }

    // Target
    public Transform currentTarget;

    // Health da unidade
    private int currentHealth;

    private void Awake()
    {
        // Inicializa os estados
        SearchState = new TeamA_Unit_FighterFSM_Search();
        MoveState = new TeamA_Unit_FighterFSM_Move();
        AttackState = new TeamA_Unit_FighterFSM_Attack();
        DeathState = new TeamA_Unit_FighterFSM_Death();

        // Começa no estado de SEARCH
        currentState = SearchState;

        // Inicializa a vida
        currentHealth = Team_Base.fighterMaxHealth;
    }

    private void Start()
    {
        currentState.EnterState(this);
    }

    private void Update()
    {
        // Verifica se está morto
        if (currentHealth <= 0)
        {
            if (currentState != DeathState)
            {
                currentState.ExitState(this);
                currentState = DeathState;
                currentState.EnterState(this);
            }
            return;
        }

        // Atualiza o estado atual
        currentState.UpdateState(this);
    }

    // Método para mudar de estado
    public void SetState(Unit_Abstract<TeamA_Unit_FighterManager> newState)
    {
        currentState.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    // Método para receber dano (chamado quando a unidade é atacada)
    public void UnitTakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        // Debug.Log($"Fighter recebeu {damageAmount} de dano. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            SetState(DeathState);
        }
    }
}
```

---

# 1️⃣3️⃣ TeamA_Health.cs

**Localização:** `Assets/Scripts/TeamA/Tower/TeamA_Health.cs`

```csharp
using UnityEngine;

public class TeamA_Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        // Debug.Log($"Torre recebeu {damageAmount} de dano. HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            // Debug.Log("Torre foi destruída!");
            gameObject.SetActive(false);
        }
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
```

---

## ✅ PRONTO!

Agora é só:
1. **SUBSTITUIR** os arquivos antigos pelos corrigidos
2. Pressionar **Ctrl+S** para salvar
3. Voltar no Unity
4. Clicar em **Play**! ▶️

**TODOS OS ERROS DEVEM SUMIR!** 🎉
