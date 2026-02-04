using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rig;
    public float moveSpeed;
    public float jumpSpeed;
    public bool isJumping = false;
    public Transform GroundDetector;
    public LayerMask GroundLayer;
    public float GroundRadius;
    public AudioSource Sound;
    public AudioClip jumpSound;
    public AudioClip coinSound;
    public int coat;
    //public Text coatText;
    //public GameObject winText;
    public float baseSpeed;
    private Coroutine speedBoost;


    private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
    }

    

    void Start()
    {
       // coatText.text = "СКАМЫ: " + coat;
       // winText.SetActive(false);
    }

    
    void Update()
    {
        if (Input.GetMouseButton(0) || Input.GetMouseButton(0)  )
            Jump();
    }

    private void FixedUpdate()
    {
        //rig.velocity = new Vector2(speed,rig.velocity.y);
        Vector2 velocity = rig.velocity;
        velocity.x = moveSpeed;
        if(isJumping)
        {
            Sound.PlayOneShot(jumpSound);
            velocity.y = jumpSpeed;
            isJumping = false;
            
        }
      
        rig.velocity = velocity;


        

    }

    public void Jump()
    {    if(isGrounded())
            isJumping=true;
    
   
    
    }

    


    public bool isGrounded()
    {
        Collider2D ground = Physics2D.OverlapCircle(GroundDetector.position, GroundRadius, GroundLayer);
        return ground != null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "coin")
        {
            Destroy(collision.gameObject);
            coat++;
            Sound.PlayOneShot(coinSound);
        }


        else if (collision.gameObject.tag == "danger")
        {
            SceneManager.LoadScene(1);
        }
        else if (collision.gameObject.tag == "end")
        {
            //SceneManager.LoadScene(2);
           // winText.SetActive(true);
        }
            
    }


    public void BoostSpeed(float newspeed, float duration)
    {  
        if (speedBoost != null)
        speedBoost = StartCoroutine(SpeedBoostTimer(newspeed, duration));

    }


private IEnumerator SpeedBoostTimer(float newspeed, float duration)
{
    moveSpeed = newspeed;
    yield return new WaitForSeconds(duration);
    moveSpeed = baseSpeed;
    speedBoost = null;
 }

}
