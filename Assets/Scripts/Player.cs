using StarterAssets;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Range(1, 10)]
    [SerializeField] int startingHealth = 5;
    [SerializeField] CinemachineCamera deathCamera;
    [SerializeField] Transform weaponCameraTransform;
    [SerializeField] Image[] shieldBars;
    [SerializeField] GameObject gameOverContainer;

    int currentHealth;
    int deathCameraPriority = 20;

    void Awake()
    {
        currentHealth = startingHealth;
        AdjustShieldUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        AdjustShieldUI();
        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    void AdjustShieldUI()
    {
        for (int shield = 0; shield < shieldBars.Length; shield++)
        {
            if (shield < currentHealth)
            {
                shieldBars[shield].gameObject.SetActive(true);
            }
            else
            {
                shieldBars[shield].gameObject.SetActive(false);
            }
        }
    }

    void GameOver()
    {
        weaponCameraTransform.parent = null;
        deathCamera.Priority = deathCameraPriority;
        gameOverContainer.SetActive(true);
        StarterAssetsInputs starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>();
        starterAssetsInputs.SetCursorState(false);
        Destroy(this.gameObject);
    }
}
