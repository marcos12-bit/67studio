using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Enemigorata : MonoBehaviour
{
    public float velocidad;
    public bool movimiento;
    public GameObject GameOver;
    
    public AudioSource musica;



    void Start()
    {
    }

    void Update()
    {
        if (transform.position.x <= 4.491f) 
        {
            movimiento = true;
            gameObject.transform.localScale = new Vector3(7.575449f, 7.575449f, -12.42482f);
        }
        else if (transform.position.x >= 6.905f) 
        {
            movimiento = false;
            gameObject.transform.localScale = new Vector3(7.575449f, 7.575449f, 12.42482f);

        }
        if (movimiento == false)
        {
            transform.Translate(Vector3.back * Time.deltaTime * velocidad);
        }
        if (movimiento == true)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * velocidad);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("ddfd");

        if (collision.gameObject.CompareTag("Player"))
        {

            Debug.Log("Algo colisionó con el enemigo");
            collision.gameObject.SetActive(false);


            // Mostrar panel Game Over
            GameOver.SetActive(true);

            // Pausar juego
            Time.timeScale = 0f;

            // Mostrar y desbloquear el raton
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;


        }
    }
}
