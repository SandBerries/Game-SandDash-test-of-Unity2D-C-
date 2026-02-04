using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Rotator : MonoBehaviour
{
    public Renderer mysprite;
    public PlayerController playerController;
    public float angle;
    void Start()
    {
        
    }

    
    void Update()
    {
        ManageRotation();
        
    }


    void ManageRotation()
    {
        if (!playerController.isGrounded())
            Rotateplayer();
        else
            NotRotatePlayer();
    }
    void NotRotatePlayer()
    {

    }
    void Rotateplayer()
    {
        mysprite.transform.localEulerAngles += Vector3.forward * Time.deltaTime * angle;
    }


}
