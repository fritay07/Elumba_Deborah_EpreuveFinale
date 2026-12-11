using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestionScore : MonoBehaviour
{
    public static GestionScore instance;
    [SerializeField] int scorePerso = 0;
    [SerializeField] int scoreVoleur = 0;
    [SerializeField] int scorePourGagner = 5;
    [SerializeField] TMP_Text texteScorePerso;
    [SerializeField] TMP_Text texteScoreVoleur;
    
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
        reinitialiserScore();
    }

    public void reinitialiserScore()
    {
        scorePerso = 0;
        scoreVoleur = 0;
        AfficherScore();
        VerifierScore();

    }

    public void AugmenterScorePerso(int valeurAjout)
    {
        scorePerso += valeurAjout;
        AfficherScore();
        VerifierScore();
    }

    public void AugmenterScoreVoleur(int valeurAjout)
    {
        scoreVoleur += valeurAjout;
        AfficherScore();
        VerifierScore();

    }



    public void AfficherScore()
    {
        // == Tâche 4 – Rétroaction et gestion de la fin  👇
       texteScorePerso.text = $"Score : {scorePerso}";
       texteScoreVoleur.text = $"Voleurs : {scoreVoleur}";

        // ==================== ☝️
    }

    public void VerifierScore()
    {
        // == Tâche 4 – Rétroaction et gestion de la fin 👇
        if (scorePerso >= scorePourGagner || scoreVoleur >= scorePourGagner)
        {
            TerminerPartie();
        }

        // ==================== ☝️
    }

    public void TerminerPartie()
    {
        Cursor.lockState = CursorLockMode.None;
        // == Tâche 5 – Passage de données d'une scène à l'autre  👇
        PlayerPrefs.SetInt("scorePerso", scorePerso);
        PlayerPrefs.SetInt("scoreVoleur", scoreVoleur);

        // ==================== ☝️
        SceneManager.LoadScene("Finale");
    }

}
