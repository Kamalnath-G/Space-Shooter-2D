using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField]
    private GameObject _enemyContainer;

    [SerializeField]
    private GameObject[] _powerups;
    [SerializeField]
    private GameObject _powerupsContainer;


    private bool _stopSpawning = false;
    public void StartSpawning()
    {
        StartCoroutine(SpawnEnemyRoutine());
        StartCoroutine(SpawnPowerUpRoutine());
    }
    // Update is called once per frame
    void Update() 
    {
       
    }
    IEnumerator SpawnEnemyRoutine ()
    {
        yield return new WaitForSeconds(3.0f);
        while(_stopSpawning == false)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(-9.45f, 9.45f), 7f, 0);
            GameObject newEnemy = Instantiate(_enemyPrefab, posToSpawn, Quaternion.identity);
            newEnemy.transform.parent = _enemyContainer.transform;
            yield return new WaitForSeconds(5.0f);
        }
    }
    IEnumerator SpawnPowerUpRoutine()
    {
        yield return new WaitForSeconds(3.0f);

        while (_stopSpawning == false)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(-9.45f, 9.45f), 7f, 0);
            int SpawnPowerup = Random.Range(0, 3);
            GameObject newPowerup = Instantiate(_powerups[SpawnPowerup], posToSpawn, Quaternion.identity);
            newPowerup.transform.parent = _powerupsContainer.transform;
            yield return new WaitForSeconds(Random.Range(3, 8));
        }

    }
    public void OnPlayerDeath()
    {
        _stopSpawning = true;
    }
}
