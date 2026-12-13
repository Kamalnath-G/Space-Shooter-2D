using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Player : MonoBehaviour
{
    [SerializeField] // Allow Private variable or function to be shown after declaring it as a private
    private float _speed;
    private float _speedMultiplier = 2;


    [SerializeField]
    private GameObject _laserPrefab;
    [SerializeField]
    private GameObject _tripleShotPrefab;
    [SerializeField]
    private GameObject _shieldVisualizer;
    [SerializeField]
    private GameObject[] _enginesDamageVisualizer;



    [SerializeField]
    private float _fireRate = 0.05f;
    private float _canFire = -1f;
    [SerializeField]
    private int _lives = 3;
    [SerializeField]
    private int _score;

    private bool _isTripleShotActive = false;
    private bool _isShieldActive = false;


    private SpawnManager _spawnManager;
    private UI_Manager _uiManager;
    private AudioManager _audioManager;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
        _spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UI_Manager>();
        _audioManager = GameObject.Find("Audio_Manager").GetComponent<AudioManager>();

        if (_spawnManager == null)
        {
            Debug.LogError("The Spawn Manager in NULL");
        }

        if (_uiManager == null)
        {
            Debug.LogError("The UI Manager in NULL");
        }

        if (_audioManager == null)
        {
            Debug.LogError("The Audio Manager in NULL");
        }

    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();

        if(Input.GetKeyUp(KeyCode.Space) && Time.time > _canFire)
        {
            FireLaser();
        }

    }
    void PlayerMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(horizontalInput, verticalInput, 0);
        transform.Translate(direction * _speed * Time.deltaTime);

        if (transform.position.x > 11f)
        {
            transform.position = new Vector3(-11f, transform.position.y, 0);

        }
        else if (transform.position.x < -11f)
        {
            transform.position = new Vector3(11f, transform.position.y, 0);

        }
        //Clamps the given value b/w minimum float and maximum float values.Returns the value if it is within the maximum and minimum range.
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -4.8f, 0), 0);


        //*****Alternate Ways to move*****
        //transform.Translate(new Vector3(0, 1, 0) * verticalInput * _speed * Time.deltaTime);
        //transform.Translate(Vector3.right * horizontalInput * _speed * Time.deltaTime);
    }
    void FireLaser()
    {
        _canFire = Time.time + _fireRate;

        if (_isTripleShotActive == true)
        {
            Instantiate(_tripleShotPrefab, transform.position + new Vector3(-0.43f, 0.2f, 0), Quaternion.identity);
        }
        else
        {
            Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.25f, 0), Quaternion.identity);
        }
        _audioManager.LaserSound();
    }
    public void Damage()
    {
        if(_isShieldActive == true)
        {
           _isShieldActive = false;
           _shieldVisualizer.SetActive(false);
            return;
        }
        _lives--;

        if (_lives == 2)
        {
            _enginesDamageVisualizer[0].SetActive(true);
        }
        else if (_lives == 1)
        {
            _enginesDamageVisualizer[1].SetActive(true);
        }
       
        _uiManager.UpdateLives(_lives);

        if (_lives < 1) 
        {
            _spawnManager.OnPlayerDeath();
            Destroy(this.gameObject);
            _audioManager.ExplosionSound();
        }
    }
    public void AddScore(int points)
    {
        _score += points;
        _uiManager.UpdateScore(_score);
    }
    public void TripleShotActive()
    {
        _isTripleShotActive = true;
        StartCoroutine(TripleShotPowerDownRoutine());
    }
    public void SpeedBoostActive()
    {
        _speed *= _speedMultiplier;
        StartCoroutine(SpeedBoostPowerDownRoutine());
    }
    public void ShieldActive()
    {
        _isShieldActive = true;
        _shieldVisualizer.SetActive(true);       
    }
    IEnumerator TripleShotPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _isTripleShotActive = false;
    }
    IEnumerator SpeedBoostPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _speed /= _speedMultiplier;
    }
}


