# 🎮 GUIA COMPLETO: PASSO A PASSO COM COPIE E COLE

---

## 📋 SUMÁRIO

- [PASSO 1: Criar Pastas](#passo-1-criar-pastas)
- [PASSO 2: Classe Abstrata Unit_Abstract](#passo-2-criar-unitabstractcs)
- [PASSO 3: Classe Base Team_Base](#passo-3-criar-team_basecs)
- [PASSO 4-7: Destroyer FSM](#passo-4-criar-destroyer-fsm)
- [PASSO 8-11: Fighter FSM](#passo-8-criar-fighter-fsm)
- [PASSO 12-13: Managers](#passo-12-criar-destroyer-manager)
- [PASSO 14: Tower Health](#passo-14-criar-tower-healthcs)
- [PASSO 15: Configurar Inspector](#passo-15-configurar-no-inspector)
- [PASSO 16: Criar e Atribuir Tags](#passo-16-criar-e-atribuir-tags)
- [PASSO 17: Testar](#passo-17-testar-tudo)

---

# PASSO 1: CRIAR PASTAS

## O que você vai fazer:
Criar a estrutura de pastas para organizar todos os scripts.

## Instruções:

### 1.1 - Criar pasta TeamA
1. Na **Hierarchy** (painel esquerdo do Unity), clique em **Assets/Scripts** (ou crie se não existir)
2. Clique com **botão direito** na pasta **Scripts**
3. Procure por **Create → Folder**
4. Nomeie: `TeamA`
5. Pressione **Enter**

### 1.2 - Criar subpastas
Agora você vai criar 5 pastas DENTRO de TeamA:

1. **Clique com botão direito** em `TeamA`
2. **Create → Folder**
3. Nomeie: `Abstract`
4. Pressione **Enter**

Repita para criar:
- `Destroyer`
- `Fighter`
- `Managers`
- `Tower`

**Resultado final deve ser:**
```
Assets/Scripts/
└── TeamA/
    ├── Abstract/
    ├── Destroyer/
    ├── Fighter/
    ├── Managers/
    └── Tower/
```

---

# PASSO 2: CRIAR Unit_Abstract.cs

## O que é:
A classe **PAI** que todos os estados vão herdar.

## Instruções:

### 2.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Abstract/`
2. **Create → C# Script**
3. Nomeie: `Unit_Abstract`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 2.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

```csharp
using UnityEngine;

public abstract class Unit_Abstract<T> where T : Team_Base
{
    public abstract void EnterState(T manager);
    public abstract void UpdateState(T manager);
    public abstract void ExitState(T manager);
}
```

### 2.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 3: CRIAR Team_Base.cs

## O que é:
A classe base com **todas as CONSTANTES** do jogo (vida, dano, velocidade, etc).

## Instruções:

### 3.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Abstract/`
2. **Create → C# Script**
3. Nomeie: `Team_Base`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 3.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

```csharp
using UnityEngine;

public abstract class Team_Base : MonoBehaviour
{
    // DESTROYER - Constantes de valores do Destroyer
    public const int destroyerMaxHealth = 50;
    public const int destroyerAttackDamage = 15;
    public const float destroyerMoveSpeed = 4f;
    public const float destroyerAttackRange = 2.5f;
    public const float destroyerAttackInterval = 2f;
    public const float destroyerSearchRay = 10f;

    // FIGHTER - Constantes de valores do Fighter
    public const int fighterMaxHealth = 30;
    public const int fighterAttackDamage = 8;
    public const float fighterMoveSpeed = 5f;
    public const float fighterAttackRange = 2f;
    public const float fighterAttackInterval = 1.5f;
    public const float fighterSearchRay = 15f;
}
```

### 3.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 4: CRIAR TeamA_Unit_DestroyerFSM_Search.cs

## O que é:
O **PRIMEIRO ESTADO** do Destroyer: procurar pela TORRE.

## Instruções:

### 4.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Destroyer/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_DestroyerFSM_Search`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 4.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 4.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 5: CRIAR TeamA_Unit_DestroyerFSM_Move.cs

## O que é:
O **SEGUNDO ESTADO** do Destroyer: mover em direção à TORRE.

## Instruções:

### 5.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Destroyer/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_DestroyerFSM_Move`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 5.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 5.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 6: CRIAR TeamA_Unit_DestroyerFSM_Attack.cs

## O que é:
O **TERCEIRO ESTADO** do Destroyer: atacar a TORRE.

## Instruções:

### 6.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Destroyer/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_DestroyerFSM_Attack`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 6.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 6.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 7: CRIAR TeamA_Unit_DestroyerFSM_Death.cs

## O que é:
O **QUARTO ESTADO** do Destroyer: morrer.

## Instruções:

### 7.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Destroyer/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_DestroyerFSM_Death`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 7.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 7.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 8: CRIAR TeamA_Unit_FighterFSM_Search.cs

## O que é:
O **PRIMEIRO ESTADO** do Fighter: procurar por QUALQUER inimigo (unidades E torre).

## Instruções:

### 8.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Fighter/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_FighterFSM_Search`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 8.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 8.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 9: CRIAR TeamA_Unit_FighterFSM_Move.cs

## O que é:
O **SEGUNDO ESTADO** do Fighter: mover em direção ao inimigo.

## Instruções:

### 9.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Fighter/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_FighterFSM_Move`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 9.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 9.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 10: CRIAR TeamA_Unit_FighterFSM_Attack.cs

## O que é:
O **TERCEIRO ESTADO** do Fighter: atacar TUDO (unidades E torre).

## Instruções:

### 10.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Fighter/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_FighterFSM_Attack`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 10.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 10.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 11: CRIAR TeamA_Unit_FighterFSM_Death.cs

## O que é:
O **QUARTO ESTADO** do Fighter: morrer.

## Instruções:

### 11.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Fighter/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_FighterFSM_Death`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 11.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 11.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 12: CRIAR TeamA_Unit_DestroyerManager.cs

## O que é:
O **GERENCIADOR** do Destroyer: controla todos os 4 estados e a vida.

## Instruções:

### 12.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Managers/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_DestroyerManager`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 12.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 12.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 13: CRIAR TeamA_Unit_FighterManager.cs

## O que é:
O **GERENCIADOR** do Fighter: controla todos os 4 estados e a vida.

## Instruções:

### 13.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Managers/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Unit_FighterManager`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 13.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 13.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO!**

---

# PASSO 14: CRIAR TeamA_Health.cs

## O que é:
O script que controla a **vida da TORRE** (recebe dano e morre).

## Instruções:

### 14.1 - Criar arquivo
1. **Clique com botão direito** em `Assets/Scripts/TeamA/Tower/`
2. **Create → C# Script**
3. Nomeie: `TeamA_Health`
4. Pressione **Enter**
5. **DUPLO CLIQUE** no arquivo para abrir

### 14.2 - Apagar tudo e colar código
1. Selecione **TODO** o conteúdo (Ctrl+A)
2. Pressione **Delete**
3. **COPIE E COLE** o código abaixo:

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

### 14.3 - Salvar
1. Pressione **Ctrl+S**
2. Feche a aba

✅ **PRONTO! TODOS OS SCRIPTS CRIADOS!**

---

# PASSO 15: CONFIGURAR NO INSPECTOR

## O que você vai fazer:
Criar os GameObjects (cubes) no Unity e adicionar os scripts.

## 15.1 - Criar Destroyer_Unit

### Criar o Cube:
1. Na **Hierarchy**, clique com **botão direito**
2. **3D Object → Cube**
3. Renomeie para: `Destroyer_Unit`
4. Pressione **Enter**

### Configurar Posição:
1. No **Inspector** (painel direito), procure por **Transform**
2. Mude para:
   - **Position X:** 0
   - **Position Y:** 1
   - **Position Z:** 0
   - **Scale X:** 0.5
   - **Scale Y:** 0.5
   - **Scale Z:** 0.5

### Adicionar Script:
1. No **Inspector**, clique em **Add Component**
2. Digite: `TeamA_Unit_DestroyerManager`
3. Clique no resultado para adicionar

### Adicionar Collider:
1. Clique em **Add Component** novamente
2. Digite: `BoxCollider`
3. Clique no resultado para adicionar
4. Marque a opção **"Is Trigger"** (checkbox)

✅ **Destroyer criado!**

---

## 15.2 - Criar Fighter_Unit

### Criar o Cube:
1. Na **Hierarchy**, clique com **botão direito**
2. **3D Object → Cube**
3. Renomeie para: `Fighter_Unit`
4. Pressione **Enter**

### Configurar Posição:
1. No **Inspector**, procure por **Transform**
2. Mude para:
   - **Position X:** 2
   - **Position Y:** 1
   - **Position Z:** 0
   - **Scale X:** 0.5
   - **Scale Y:** 0.5
   - **Scale Z:** 0.5

### Adicionar Script:
1. No **Inspector**, clique em **Add Component**
2. Digite: `TeamA_Unit_FighterManager`
3. Clique no resultado para adicionar

### Adicionar Collider:
1. Clique em **Add Component** novamente
2. Digite: `BoxCollider`
3. Clique no resultado para adicionar
4. Marque a opção **"Is Trigger"** (checkbox)

✅ **Fighter criado!**

---

## 15.3 - Criar Tower

### Criar o Cube:
1. Na **Hierarchy**, clique com **botão direito**
2. **3D Object → Cube**
3. Renomeie para: `Tower`
4. Pressione **Enter**

### Configurar Posição:
1. No **Inspector**, procure por **Transform**
2. Mude para:
   - **Position X:** 5
   - **Position Y:** 1
   - **Position Z:** 0
   - **Scale X:** 1
   - **Scale Y:** 2
   - **Scale Z:** 1

### Adicionar Script:
1. No **Inspector**, clique em **Add Component**
2. Digite: `TeamA_Health`
3. Clique no resultado para adicionar

### Adicionar Collider:
1. Clique em **Add Component** novamente
2. Digite: `BoxCollider`
3. Clique no resultado para adicionar
4. Marque a opção **"Is Trigger"** (checkbox)

✅ **Tower criada!**

---

# PASSO 16: CRIAR E ATRIBUIR TAGS

## 16.1 - Criar Tags

### Criar a primeira tag:
1. No **Inspector**, procure por **Tag** (perto do topo)
2. Clique em **Add Tag**
3. Uma janela abrirá
4. Clique no símbolo **"+"**
5. Digite: `DestroyerUnit`
6. Pressione **Enter**

### Repetir para outras tags:
Faça o mesmo para cada tag:
- `FighterUnit`
- `EnemyUnit`
- `EnemyTower`

---

## 16.2 - Atribuir Tags aos GameObjects

### Atribuir tag ao Destroyer_Unit:
1. Clique em **Destroyer_Unit** na Hierarchy
2. No **Inspector**, procure por **Tag**
3. Clique no dropdown
4. Selecione **DestroyerUnit**

### Atribuir tag ao Fighter_Unit:
1. Clique em **Fighter_Unit** na Hierarchy
2. No **Inspector**, procure por **Tag**
3. Clique no dropdown
4. Selecione **FighterUnit**

### Atribuir tag ao Tower:
1. Clique em **Tower** na Hierarchy
2. No **Inspector**, procure por **Tag**
3. Clique no dropdown
4. Selecione **EnemyTower**

✅ **TAGS PRONTAS!**

---

# PASSO 17: TESTAR TUDO

## 17.1 - Dar Play

1. Clique no botão **Play** (triângulo ▶️ no topo do Unity)
2. Observe o que acontece:

### O que deve acontecer:
- ✅ **Fighter** procura pelo Destroyer
- ✅ **Fighter** se move em direção ao Destroyer
- ✅ **Fighter** ataca o Destroyer
- ✅ **Destroyer** procura pela Torre
- ✅ **Destroyer** se move em direção à Torre
- ✅ **Destroyer** ataca a Torre

---

## 17.2 - Se algo não funcionar

### Erro: "Cannot resolve symbol..."
- Verifique o **NOME** dos arquivos (maiúsculas/minúsculas importam!)
- Verifique se está na **PASTA CORRETA**
- Pressione **Ctrl+R** para reimportar

### Unidade não se move
- Verifique se o **Position** está correto
- Verifique se o **BoxCollider** está em **"Is Trigger"**

### Unidade não ataca
- Verifique se a **TAG** foi criada e atribuída
- Verifique se o **TeamA_Health** está na Torre

### Descomente os Debug.Log:
No começo de cada método, remova o `//` para ver mensagens:
```csharp
Debug.Log("Destroyer: Procurando a torre...");
```

---

## ✅ PARABÉNS!

Seu jogo FSM está **FUNCIONANDO**! 🎉

Agora você pode:
- Mudar as **constantes** em Team_Base.cs
- Criar mais unidades
- Adicionar mais tipos de unidades
- Melhorar os gráficos
- Criar mais torres

---

## 📊 RESUMO FINAL

| Arquivo | Localização | Função |
|---------|-------------|--------|
| Unit_Abstract.cs | Abstract/ | Classe base dos estados |
| Team_Base.cs | Abstract/ | Todas as constantes |
| Destroyer Search/Move/Attack/Death | Destroyer/ | 4 estados do Destroyer |
| Fighter Search/Move/Attack/Death | Fighter/ | 4 estados do Fighter |
| DestroyerManager | Managers/ | Gerencia Destroyer |
| FighterManager | Managers/ | Gerencia Fighter |
| TeamA_Health | Tower/ | Controla vida da Torre |

---

## 🎮 BOA SORTE!

Se tiver dúvidas, volte aqui! 👍
