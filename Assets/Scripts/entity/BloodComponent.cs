
    using UnityEngine;

    public class BloodComponent: MonoBehaviour
    {
        public System.Action<int> OnHealthChanged;
        public int maxHealth = 100;
        [SerializeField]
        private int currentHealth;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth);
        }
    }