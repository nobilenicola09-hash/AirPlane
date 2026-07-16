using UnityEngine;
using System.Collections;
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float spawnDistanceAhead = 50f; 

    private Transform _playerTransform;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

           
            FindActivePlayer();

            
            if (_playerTransform != null && enemyPrefab != null)
            {
              
                Vector3 spawnPosition = _playerTransform.position + (_playerTransform.forward * spawnDistanceAhead);

               
                spawnPosition += _playerTransform.right * Random.Range(-15f, 15f);

              
                Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }
        }
    }

    private void FindActivePlayer()
    {
       
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject player in players)
        {
           
            if (player.activeInHierarchy)
            {
                _playerTransform = player.transform;
                return;
            }
        }
    }
}

