using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.AI;

public class Voleur : MonoBehaviour
{
    [SerializeField] GameObject cible = null;
    NavMeshAgent agent;
    [SerializeField] float vitesse;
    Vector3 positionDepart;

    // Start is called before the first frame update
    void Start()
    {
        positionDepart = transform.position;
        agent = GetComponent<NavMeshAgent>();
        TrouveUneCible();
    }

    // Update is called once per frame
    void Update()
    {
        GestionChangementCible();
    }

    void GestionChangementCible()
    {
        // == Tâche 6 – DÉPLACEMENT AVEC UN NAVMESHAGENT  👇
        // Si le bonhomme est rendu à la cible, trouver un autre cadeau
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            TrouveUneCible();
        }
        
        // ==================== ☝️
    }

    void TrouveUneCible()
    {
        if (!agent) return;

        List<GameObject> cibles = GameObject.FindGameObjectsWithTag("cadeau").ToList();

        if (cibles.Count > 0)
        {
            cible = cibles[Random.Range(0, cibles.Count)];
            // == Tâche 6 – DÉPLACEMENT AVEC UN NAVMESHAGENT  👇
            agent.speed = vitesse;
            agent.SetDestination(cible.transform.position);

            // ==================== ☝️
        }
        else
        {
            // == Tâche 6 – DÉPLACEMENT AVEC UN NAVMESHAGENT  👇
            cible =null;
            agent.speed =vitesse;
            agent.SetDestination(positionDepart);

            // ==================== ☝️
        }


    }

    void OnTriggerEnter(Collider infosCollision)
    {


        if (infosCollision.gameObject.tag == "cadeau" || infosCollision.gameObject.tag == "flocon")
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.Jouer(AudioManager.instance.sonVoleur);
            }

            GestionScore.instance.AugmenterScoreVoleur(1);
            Destroy(infosCollision.gameObject);
        }

    }

}
