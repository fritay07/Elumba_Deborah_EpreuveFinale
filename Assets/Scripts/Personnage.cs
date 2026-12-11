using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeplacementPerso : MonoBehaviour
{
    public float vitesse;
    public float vitesseNormale = 4;
    public float vitesseBonus = 8;
    public float vitesseTourne;
    private CharacterController controleur;
    private Animator animator;
    [SerializeField] InputAction deplacementAction;

    void OnEnable()
    {
        deplacementAction.Enable();
    }
    void OnDisable()
    {
        deplacementAction.Disable();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        vitesse = vitesseNormale;
        controleur = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

    }

    void Update()
    {
        //on va chercher les valeurs de l'axe vertical et horizontal.
        Vector2 deplacementInput = deplacementAction.ReadValue<Vector2>();
        Vector3 deplacement = transform.forward * deplacementInput.y;

        controleur.SimpleMove(deplacement * vitesse);
        transform.Rotate(0f, deplacementInput.x * vitesseTourne * Time.deltaTime, 0f);
        animator.SetFloat("vitesse", controleur.velocity.magnitude);
    }

    private void OnTriggerEnter(Collider infosCollision)
    {

        if (infosCollision.gameObject.tag == "flocon" && vitesse == vitesseNormale)
        {
            //Gestion de la vitesse du personnage
            StartCoroutine(BoostVitesse());
        }

        if (infosCollision.gameObject.tag == "cadeau" || infosCollision.gameObject.tag == "flocon")
        {
            GestionScore.instance.AugmenterScorePerso(1);

            Destroy(infosCollision.gameObject);

            if (AudioManager.instance)
            {
                AudioManager.instance.Jouer(AudioManager.instance.sonObjet);
            }
            else
            {
                Debug.Log("AudioManager pas présent");
            }

        }


    }


    IEnumerator BoostVitesse()
    {
        yield return null;
        // == TÂCHE 7 – COROUTINES   👇
        vitesse = vitesseBonus;

        if (AudioManager.instance != null && AudioManager.instance.audioSource !=null)
        {
            AudioManager.instance.audioSource.pitch = 2f;
        }

        yield return new WaitForSeconds(5f);
        vitesse = vitesseNormale;

        if (AudioManager.instance !=null && AudioManager.instance.audioSource != null)
        {
          AudioManager.instance.audioSource.pitch = 2f; 
        }
        // ==================== ☝️
    }

}
