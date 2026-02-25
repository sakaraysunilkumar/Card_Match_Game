using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Clips")]
    [SerializeField] private AudioClip flipClip;
    [SerializeField] private AudioClip matchClip;
    [SerializeField] private AudioClip mismatchClip;
    [SerializeField] private AudioClip gameComplete;

    private AudioSource _source;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        _source = GetComponent<AudioSource>();
    }

    public void PlayFlip() => _source.PlayOneShot(flipClip);
    public void PlayMatch() => _source.PlayOneShot(matchClip);
    public void PlayMismatch() => _source.PlayOneShot(mismatchClip);
    public void PlayGameComplete() => _source.PlayOneShot(gameComplete);
}
