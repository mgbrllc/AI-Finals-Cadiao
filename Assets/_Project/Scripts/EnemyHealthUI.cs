using UnityEngine;
using UnityEngine.UI;

namespace Platformer
{
    public class EnemyHealthBar : MonoBehaviour
    {
        public HPscript enemyHealth;
        public Slider slider;
        public Transform mainCamera;

        void Start()
        {
            if (enemyHealth != null)
            {
                slider.maxValue = enemyHealth.maxHealth;
                slider.value = enemyHealth.currentHealth;
            }
        }

        void Update()
        {
            if (enemyHealth != null)
            {
                slider.value = enemyHealth.currentHealth;
            }

            slider.transform.rotation = mainCamera.rotation;
        }
    }
}
