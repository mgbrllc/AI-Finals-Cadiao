using UnityEngine;

namespace Platformer
{
    public class Health : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private int maxHealth = 100;

        [Header("Event Channels")]
        [SerializeField] private FloatEventChannel healthPercentChannel;

        private int currentHealth;

        public bool IsDead => currentHealth <= 0;

        private void Awake()
        {
            ResetHealth();
        }

        private void Start()
        {
            BroadcastHealth();
        }

        public void TakeDamage(int damageAmount)
        {
            currentHealth = Mathf.Max(currentHealth - damageAmount, 0);
            BroadcastHealth();
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            BroadcastHealth();
        }

        private void BroadcastHealth()
        {
            if (healthPercentChannel != null)
            {
                float healthPercent = currentHealth / (float)maxHealth;
                healthPercentChannel.Invoke(healthPercent);
            }
        }
    }
}
