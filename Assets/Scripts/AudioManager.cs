using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;


    public AudioClip musiqueVictoire;

    public AudioClip sonObjet;
    public AudioClip sonVoleur;
    public AudioClip sonBouton;

    public AudioSource audioSource;


    void Start()
    {
        if (instance == null)
        {
            instance = this;
            audioSource = GetComponent<AudioSource>();
            choisirMusiqueJeu();
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public void choisirMusiqueJeu()
    {
        // == Tâche 3 – Listes 👇

        // ==================== ☝️
    }

    public void Jouer(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}
