using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

namespace Platformer
{
    public class HPscript : MonoBehaviour
    {
        [Header("Health Settings")]
        public int maxHealth = 100;
        public int currentHealth;

        void Start()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(int damageAmount)
        {
            if (currentHealth <= 0) return;

            currentHealth -= damageAmount;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            Debug.Log(gameObject.name + " took damage. Current health: " + currentHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        void Die()
        {
            Debug.Log(gameObject.name + " has died!");

            if (CompareTag("Player"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else
            {
                var ai = GetComponent<EnemyAI>();
                if (ai != null) ai.Die();

                var col = GetComponent<Collider>();
                if (col != null) col.enabled = false;

                var agent = GetComponent<NavMeshAgent>();
                if (agent != null) agent.enabled = false;

                Destroy(gameObject, 1f);
            }
        }
    }
}
