using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class charMove : MonoBehaviour
{
    private CharacterController controller;
    public float speed = 5.0f;
    public Animator animator;
    public MultiAimConstraint spine;
    public MultiAimConstraint head;

    public ChainIKConstraint HandR;
    public float punchspeed = 5f;
    public Transform handTarget;
    public Transform[] targets = new Transform[3];
    //public 
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        spine.weight = 1;
        HandR.weight = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");    

        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        controller.Move(move * speed * Time.deltaTime);

        if (speed > 0){
            animator.SetBool("isWalking",true);
        }
        if (Input.GetKeyDown("space"))
        {
            animator.SetTrigger("punch");
            spine.weight = 0;

        }
        if (Input.GetKeyDown("q"))
        {
            spine.weight = 0.75f;

            HandR.weight = 0;

        }
        if (Input.GetKeyDown("e"))
        {
            
            HandR.weight = 0.75f;
        }
        if (Input.GetKeyDown("1"))
        {
            handTarget.position = new Vector3 (targets[0].position.x, targets[0].position.y, targets[0].position.z);
            
        }if (Input.GetKeyDown("2"))
        {
            handTarget.position = new Vector3 (targets[1].position.x, targets[1].position.y, targets[1].position.z);
            
        }if (Input.GetKeyDown("3"))
        {
            handTarget.position = new Vector3 (targets[2].position.x, targets[2].position.y, targets[2].position.z);
            
        }


    }
   
}
