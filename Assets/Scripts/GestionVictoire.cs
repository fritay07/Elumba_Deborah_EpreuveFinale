using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class GestionVictoire : MonoBehaviour
{
    public GameObject imageVictoirePerso;
    public GameObject imageVictoireVoleur;
    [SerializeField] int scorePerso = 0;
    [SerializeField] int scoreVoleur = 0;
    public TMP_Text scoreFinalTxt;
    void Start()
    {
        if (AudioManager.instance)
        {
            AudioManager.instance.GetComponent<AudioSource>().Stop();
            AudioManager.instance.GetComponent<AudioSource>().clip = AudioManager.instance.musiqueVictoire;
            AudioManager.instance.GetComponent<AudioSource>().Play();
        }

        // == Tâche 5 – Passage de données d'une scène à l'autre  👇

        // ==================== ☝️
    }

}