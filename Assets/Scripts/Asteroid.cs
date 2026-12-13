using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField]
    private float _rotateSpeed;

    [SerializeField]
    private GameObject _explosionPrefab;

    private SpawnManager _spawnManager;


    private void Start()
    {
        _spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();


        if (_spawnManager == null)
        {
            Debug.LogError("The Spawn Manager in NULL");
        }

        
    }
    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(Vector3.forward * _rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Laser")
        {
            Destroy(other.gameObject);
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            _spawnManager.StartSpawning();
            Destroy(this.gameObject,0.15f);
        }
    }
}
