using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject robotExplosionVFX;
    [SerializeField] int maxHealth;
    [SerializeField] int currentHealth;
    int defaultHealth = 10;
    GameManager _gameManager;

    public void TakeDamage(int damage)
    {
        currentHealth-=damage;
        Debug.Log(currentHealth);
    }

    public void SelfDestruct()
    {
        Instantiate(robotExplosionVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);  
    }

    public void Init(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    void Start()
    {
        HealthValidations();
        if (_gameManager)
            _gameManager.UpdateEnemiesLeft(1);
        else
            _gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        Die();
    }

    void HealthValidations()
    {
        if (maxHealth > 0)
            currentHealth = maxHealth;
        else
            maxHealth = defaultHealth;
            currentHealth = maxHealth;
    }

    void Die()
    {
        if (currentHealth <= 0)
        {
            _gameManager.UpdateEnemiesLeft(-1);
            SelfDestruct();
        }
    }
}
