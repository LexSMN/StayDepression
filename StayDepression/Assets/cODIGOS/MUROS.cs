using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System;


public class MUROS : MonoBehaviour
{
    Animator anim;
   // [SerializeField] private GameObject zzz;
    
    //  MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "pasillo")
        {
            SceneManager.LoadScene(2);
            //Destroy(gameObject);
        }

        if (collision.tag == "sig class")
        {
            SceneManager.LoadScene(3);
        }

        if (collision.tag == "sig casa")
        {
            SceneManager.LoadScene(4);
        }

        if (collision.tag == "sig sala")
        {
            SceneManager.LoadScene(5);
        }

        if (collision.tag == "sig cuarto")
        {
            SceneManager.LoadScene(7);
        }

        if (collision.tag == "sig fiesta")
        {
            SceneManager.LoadScene(6);
        }

        if (collision.tag == "sig consulta")
        {
            Destroy(gameObject);
            anim.SetTrigger("dormir");
            //Invoke("Con", 2);
        }

        if (collision.tag == "personaje")
        {
            anim.SetTrigger("dormir");
            Invoke("Con", 3);
            //zzz.SetActive(false);

        }

        if (collision.tag == "PSIC")
        {
            SceneManager.LoadScene(9);
            //zzz.SetActive(false);

        }
    }

         private void Con()
    {
        SceneManager.LoadScene(8);
    }
}

