using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeplaceGenerateur : MonoBehaviour
{
    [SerializeField] Vector3 direction;
    [SerializeField] GameObject prefabCadeau;


    private float vitesse;

    void Start()
    {
        vitesse = Random.Range(1f, 5f);
        StartCoroutine(GenerationObjet());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * vitesse * Time.deltaTime);
    }

    //Si le générateur entre en collision avec une limite, on inverse la direction de déplacement
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "limite")
        {
            vitesse = -vitesse;
        }
    }

    IEnumerator GenerationObjet()
    {
        yield return new WaitForSeconds(Random.Range(2, 5));

        // == Tâche 1 – Instanciation et création de prefab 👇
        Instantiate(prefabCadeau, transform.position, transform.rotation);
        // ==================== ☝️

        StartCoroutine(GenerationObjet());
    }
}
