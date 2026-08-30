````markdown
# 🎮 GUIA COMPLETO: COPIE E COLE - FSM DESTROYER + FIGHTER

---

## ⚡ RESUMO RÁPIDO

Você vai criar **2 tipos de unidades** que funcionam com **FSM (Finite State Machine)**:

- **DESTROYER** = Foca em DESTRUIR A TORRE
- **FIGHTER** = Mata TUDO que vê (unidades + torre)

---

## 📋 PASSO 1: CRIAR A ESTRUTURA DE PASTAS

No seu projeto Unity, em `Assets/Scripts/`, crie esta estrutura:

```
Assets/
└── Scripts/
    └── TeamA/
        ├── Abstract/
        ├── Destroyer/
        ├── Fighter/
        ├── Managers/
        └── Tower/
```

**Como fazer:**
1. Clique direito em `Assets/Scripts/`
2. Create → Folder
3. Nomeie: `TeamA`
4. Dentro de TeamA, crie as 5 subpastas acima

---

## 📋 PASSO 2: CRIAR CLASSE ABSTRATA

### **Arquivo 1: Unit_Abstract.cs**

**Localização:** `Assets/Scripts/TeamA/Abstract/Unit_Abstract.cs`

```csharp
using UnityEngine;

public abstract class Unit_Abstract<T> where T : Team_Base
{
    public abstract void EnterState(T manager);
    public abstract void UpdateState(T manager);
    public abstract void ExitState(T manager);
}
```

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Abstract/`
2. Create → C# Script
3. Nomeie: `Unit_Abstract`
4. Abra o arquivo e **DELETE TUDO**
5. **COPIE E COLE** o código acima
6. Salve (Ctrl+S)

---

### **Arquivo 2: Team_Base.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Abstract/`
2. Create → C# Script
3. Nomeie: `Team_Base`
4. Abra o arquivo e **DELETE TUDO**
5. **COPIE E COLE** o código acima
6. Salve (Ctrl+S)

---

## 🔥 PASSO 3: CRIAR FSM DO DESTROYER

### **Arquivo 3: TeamA_Unit_DestroyerFSM_Search.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Destroyer/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_DestroyerFSM_Search`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 4: TeamA_Unit_DestroyerFSM_Move.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Destroyer/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_DestroyerFSM_Move`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 5: TeamA_Unit_DestroyerFSM_Attack.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Destroyer/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_DestroyerFSM_Attack`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 6: TeamA_Unit_DestroyerFSM_Death.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Destroyer/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_DestroyerFSM_Death`
4. **COPIE E COLE** o código acima
5. Salve

---

## 🗡️ PASSO 4: CRIAR FSM DO FIGHTER

### **Arquivo 7: TeamA_Unit_FighterFSM_Search.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Fighter/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_FighterFSM_Search`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 8: TeamA_Unit_FighterFSM_Move.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Fighter/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_FighterFSM_Move`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 9: TeamA_Unit_FighterFSM_Attack.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Fighter/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_FighterFSM_Attack`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 10: TeamA_Unit_FighterFSM_Death.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Fighter/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_FighterFSM_Death`
4. **COPIE E COLE** o código acima
5. Salve

---

## ⚙️ PASSO 5: CRIAR MANAGERS

### **Arquivo 11: TeamA_Unit_DestroyerManager.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Managers/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_DestroyerManager`
4. **COPIE E COLE** o código acima
5. Salve

---

### **Arquivo 12: TeamA_Unit_FighterManager.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Managers/`
2. Create → C# Script
3. Nomeie: `TeamA_Unit_FighterManager`
4. **COPIE E COLE** o código acima
5. Salve

---

## 🏯 PASSO 6: CRIAR SCRIPT DA TORRE

### **Arquivo 13: TeamA_Health.cs**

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

**Como fazer:**
1. Clique direito em `Assets/Scripts/TeamA/Tower/`
2. Create → C# Script
3. Nomeie: `TeamA_Health`
4. **COPIE E COLE** o código acima
5. Salve

---

## 🎮 PASSO 7: CONFIGURAR NO INSPECTOR

### **Criar Destroyer Unit**

1. Clique direito na Hierarchy
2. 3D Object → Cube
3. Renomeie para: `Destroyer_Unit`
4. No Inspector:
   - Position: X=0, Y=1, Z=0
   - Scale: X=0.5, Y=0.5, Z=0.5
5. Clique em Add Component
6. Procure por: `TeamA_Unit_DestroyerManager`
7. Selecione e adicione
8. Clique em Add Component novamente
9. Procure por: `BoxCollider`
10. Selecione e adicione
11. No BoxCollider, marque "Is Trigger"

---

### **Criar Fighter Unit**

1. Clique direito na Hierarchy
2. 3D Object → Cube
3. Renomeie para: `Fighter_Unit`
4. No Inspector:
   - Position: X=2, Y=1, Z=0
   - Scale: X=0.5, Y=0.5, Z=0.5
   - Color: Mude para VERMELHO (R=1, G=0, B=0)
5. Clique em Add Component
6. Procure por: `TeamA_Unit_FighterManager`
7. Selecione e adicione
8. Clique em Add Component novamente
9. Procure por: `BoxCollider`
10. Selecione e adicione
11. No BoxCollider, marque "Is Trigger"

---

### **Criar Tower**

1. Clique direito na Hierarchy
2. 3D Object → Cube
3. Renomeie para: `Tower`
4. No Inspector:
   - Position: X=5, Y=1, Z=0
   - Scale: X=1, Y=2, Z=1
5. Clique em Add Component
6. Procure por: `TeamA_Health`
7. Selecione e adicione
8. Clique em Add Component novamente
9. Procure por: `BoxCollider`
10. Selecione e adicione
11. No BoxCollider, marque "Is Trigger"

---

## 🏷️ PASSO 8: CRIAR TAGS

1. No Inspector, procure por "Tag" (na parte de cima)
2. Clique em "Add Tag"
3. Clique no símbolo de +
4. Crie estas tags:
   - `DestroyerUnit`
   - `FighterUnit`
   - `EnemyUnit`
   - `EnemyTower`

---

## 🔖 PASSO 9: ATRIBUIR TAGS

### **Para Destroyer_Unit:**
1. Selecione `Destroyer_Unit` na Hierarchy
2. No Inspector, clique em "Tag"
3. Procure por `DestroyerUnit`
4. Selecione

### **Para Fighter_Unit:**
1. Selecione `Fighter_Unit` na Hierarchy
2. No Inspector, clique em "Tag"
3. Procure por `FighterUnit`
4. Selecione

### **Para Tower:**
1. Selecione `Tower` na Hierarchy
2. No Inspector, clique em "Tag"
3. Procure por `EnemyTower`
4. Selecione

---

## ✅ PASSO 10: TESTAR!

1. Pressione **Play** (ou clique no botão Play no topo)
2. Você deve ver:
   - ✅ Fighter vai procurar pelo Destroyer
   - ✅ Fighter vai se mover em direção ao Destroyer
   - ✅ Fighter vai atacar o Destroyer
   - ✅ Destroyer vai procurar pela Torre
   - ✅ Destroyer vai se mover em direção à Torre
   - ✅ Destroyer vai atacar a Torre

3. Se der erro, verifique:
   - Nomes dos scripts (case-sensitive!)
   - Tags criadas corretamente
   - Scripts nas pastas corretas
   - Constantes no Team_Base.cs

---

## 🎯 RESUMO FINAL

| Item | Destroyer | Fighter |
|------|-----------|---------|
| **Objetivo** | Destruir Torre | Matar tudo |
| **Vida** | 50 HP | 30 HP |
| **Dano** | 15 | 8 |
| **Velocidade** | 4 | 5 |
| **Range Ataque** | 2.5 | 2 |
| **Procura por** | Torre apenas | Unidades + Torre |

---

## 🚨 ERROS COMUNS

### **Erro: "Cannot resolve symbol 'TeamA_Unit_DestroyerManager'"**
- Verifique se o arquivo está nomeado corretamente
- Verifique se está na pasta certa
- Salve o arquivo (Ctrl+S)
- Pressione Ctrl+Shift+R para reimportar

### **Erro: "Cannot find tag 'EnemyTower'"**
- Crie a tag no projeto (veja Passo 8)
- Atribua a tag aos GameObjects (veja Passo 9)

### **Unidade não se move**
- Verifique se o Position está correto
- Verifique se o Collider está marcado como "Is Trigger"
- Verifique se o Manager está no GameObject

### **Unidade não ataca**
- Verifique se o TakeDamage() existe na Torre
- Verifique se a distância está correta
- Descomente os Debug.Log para ver o que está acontecendo

---

## 💡 DICAS

- **Descomente os Debug.Log** para ver o que está acontecendo (remova o // no início da linha)
- **Mude as constantes** em Team_Base.cs para testar diferentes valores
- **Crie mais unidades** arrastando o Destroyer/Fighter na Hierarchy
- **Use as cores** para diferenciar Destroyer (azul) e Fighter (vermelho)

---

## 🎉 PRONTO!

Seu jogo está funcionando com FSM! 

Qualquer dúvida, volte aqui! 👍

````
