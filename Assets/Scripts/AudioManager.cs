using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip[] _soundClips;


    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            Debug.LogError("The Audio Source in NULL");
        }
    }
    public void LaserSound()
    {
        _audioSource.PlayOneShot(_soundClips[0]);
    }
    public void ExplosionSound()
    {
        _audioSource.PlayOneShot(_soundClips[1]);
    }
    public void PowerupSound()
    {
        _audioSource.PlayOneShot(_soundClips[2]);
    }
   

}
