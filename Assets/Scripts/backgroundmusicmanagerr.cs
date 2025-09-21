using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour {
    public AudioSource audioSource;
    public AudioClip introClip;
    public AudioClip normalClip;

    void Start() {
        StartCoroutine(PlayIntroThenNormal());
    }

    IEnumerator PlayIntroThenNormal() {
        if (introClip != null) {
            audioSource.clip = introClip;
            audioSource.loop = false;
            audioSource.Play();
            yield return new WaitForSeconds(Mathf.Min(introClip.length, 3f));
        }
        if (normalClip != null) {
            audioSource.clip = normalClip;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}
