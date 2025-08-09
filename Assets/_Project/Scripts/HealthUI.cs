using UnityEngine;
using UnityEngine.UI;

namespace Platformer
{
    public class PlayerHealthUI : MonoBehaviour
    {
        public HPscript playerHP;
        public Slider healthSlider;

        void Start()
        {
            healthSlider.maxValue = playerHP.maxHealth;
            healthSlider.value = playerHP.currentHealth;
        }

        void Update()
        {
            healthSlider.value = playerHP.currentHealth;
        }
    }
}
