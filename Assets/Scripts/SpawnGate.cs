using System.Collections;
using UnityEngine;

public class SpawnGate : MonoBehaviour
{
    [SerializeField] GameObject enemy;
    [SerializeField] Transform spawnPoint;
    [SerializeField] float spawnTime = 5f;

    Player player;
    GameManager _gameManager;

    private void Start() 
    {
        player = FindAnyObjectByType<Player>();
        _gameManager = FindFirstObjectByType<GameManager>();
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while(player)
        {
            Enemy spawedEnemy = Instantiate(enemy, spawnPoint.position, transform.rotation).GetComponent<Enemy>();
            spawedEnemy.Init(_gameManager);
            yield return new WaitForSeconds(spawnTime);
        }
        
    }
}
