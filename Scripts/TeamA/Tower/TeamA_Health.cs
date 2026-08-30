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
