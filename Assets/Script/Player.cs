using UnityEngine;

public class Player : MonoBehaviour
{public bool hasSword=false;
public bool isAttacking=false;
    public float speed=5f;
private CharacterController controller;
private float horizontalMovement;
private float verticalMovement;
    public float turnsmoothtime = 0.1f;
    private float turnsmoothvelocity;
    private bool ismoving;
    private Animator anim;
private Vector3 directions;
public float minX;
public float maxX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        animationcheck();
    }
    private void Movement() {
      horizontalMovement = Input.GetAxisRaw("Horizontal");
       verticalMovement = Input.GetAxisRaw("Vertical");

     directions = new Vector3(horizontalMovement, 0, verticalMovement);
        if (directions.magnitude >= 0.1f) {
            float targetangle = Mathf.Atan2(directions.x, directions.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetangle, ref turnsmoothvelocity, turnsmoothtime);
            transform.rotation = Quaternion.Euler(0, angle, 0);
            controller.Move(directions.normalized * speed * Time.deltaTime);
        } }
        private void animationcheck()
    {
        if (directions != Vector3.zero)
        {
            ismoving = true;
            anim.SetBool("isRunning", true);
        }
        else if(directions == Vector3.zero && ismoving)
        {
            ismoving = false;
            anim.SetBool("isRunning", false);
        }
    }
    }

