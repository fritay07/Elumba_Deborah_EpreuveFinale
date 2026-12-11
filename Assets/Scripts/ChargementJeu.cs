using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChargementJeu : MonoBehaviour
{


    void Start()
    {

    }

    // Update is called once per frame
    public void DetectionClic()
    {
        if (AudioManager.instance)
        {
            AudioManager.instance.Jouer(AudioManager.instance.sonBouton);
        }
        Invoke("Debut", 4.5f);
    }

    public void Debut()
    {
        if (GestionScore.instance)
        {
            GestionScore.instance.reinitialiserScore();
        }

        if (AudioManager.instance)
        {
            AudioManager.instance.choisirMusiqueJeu();
        }
        SceneManager.LoadScene("Jeu");
    }

}
