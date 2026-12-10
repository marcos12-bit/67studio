
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraPlayer : MonoBehaviour
{
    public Transform player;
    public Vector3 distancia;

    void Start()
    {
       

        gameObject.transform.LookAt(player);
    }

    void Update()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (player != null)
        {
            transform.position = player.position + distancia;
            transform.LookAt(player);
        }
    }
}
