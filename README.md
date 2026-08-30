# 🎮 Clash of Clans FSM - COMPLETO

## 📋 O QUE TEM AQUI?

Tudo pronto para **COPIAR E COLAR** no seu projeto Unity!

✅ FSM Destroyer (foca na torre)
✅ FSM Fighter (ataca tudo)
✅ Managers para ambos
✅ Classes abstratas
✅ Constantes centralizadas
✅ Pronto para usar!

---

## 🚀 COMO USAR?

1. Copia todos os arquivos `.cs` da pasta `Scripts/`
2. Cola em `Assets/Scripts/TeamA/` do seu projeto
3. Adiciona as constantes do `Team_Base.cs`
4. Cria os GameObjects no inspector
5. **PRONTO!** ▶️ Play

---

## 📁 ESTRUTURA

```
Scripts/TeamA/
├── Abstract/
│   ├── Unit_Abstract.cs
│   └── Team_Base.cs
├── Destroyer/
│   ├── TeamA_Unit_DestroyerFSM_Search.cs
│   ├── TeamA_Unit_DestroyerFSM_Move.cs
│   ├── TeamA_Unit_DestroyerFSM_Attack.cs
│   └── TeamA_Unit_DestroyerFSM_Death.cs
├── Fighter/
│   ├── TeamA_Unit_FighterFSM_Search.cs
│   ├── TeamA_Unit_FighterFSM_Move.cs
│   ├── TeamA_Unit_FighterFSM_Attack.cs
│   └── TeamA_Unit_FighterFSM_Death.cs
├── Managers/
│   ├── TeamA_Unit_DestroyerManager.cs
│   └── TeamA_Unit_FighterManager.cs
└── Tower/
    └── TeamA_Health.cs
```

---

## 🎯 DESTROYER vs FIGHTER

| Aspecto | Destroyer | Fighter |
|---------|-----------|----------|
| **Objetivo** | Destruir Torre | Matar Tudo |
| **Search** | Torre apenas | Unidades + Torre |
| **Vida** | 50 HP | 30 HP |
| **Dano** | 15 | 8 |
| **Velocidade** | 4 | 5 |
| **Range Ataque** | 2.5 | 2 |
| **Intervalo Ataque** | 2s | 1.5s |

---

## ✅ CHECKLIST

- [ ] Copiar todos os arquivos `.cs`
- [ ] Criar pasta `TeamA` em `Assets/Scripts/`
- [ ] Criar subpastas: Abstract, Destroyer, Fighter, Managers, Tower
- [ ] Colar todos os scripts
- [ ] Adicionar constantes em `Team_Base.cs`
- [ ] Criar `Unit_Abstract.cs` (classe base)
- [ ] Criar GameObject `Destroyer_Unit`
- [ ] Criar GameObject `Fighter_Unit`
- [ ] Atribuir tags: `DestroyerUnit`, `FighterUnit`
- [ ] Testar no Play!

---

## 🔧 CONSTANTES PARA ADICIONAR

Em `Team_Base.cs`, adicione:

```csharp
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
```

---

## 🎮 COMO TESTAR

1. **Play** no Unity
2. Destroyer deve procurar e ir para a torre
3. Fighter deve procurar e atacar tudo que vê
4. Ambos devem morrer quando HP chegar a 0

---

## 📞 DÚVIDAS?

Todos os arquivos têm comentários explicando cada parte!

Boa sorte! 🚀
