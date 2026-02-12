
    using UnityEngine;

    public class BloodComponent: MonoBehaviour
    {
        public System.Action<int> OnHealthChanged;
        public int maxHealth = 100;
        private int currentHealth;
        public void Start()
        {
            currentHealth = maxHealth;
        }
        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            if (currentHealth <= 0)
            {
                Destroy(gameObject);
            }
            OnHealthChanged?.Invoke(currentHealth);
        }
    }