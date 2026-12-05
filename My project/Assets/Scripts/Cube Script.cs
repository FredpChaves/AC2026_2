using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CubeScript : MonoBehaviour
{
    [SerializeField]
    public GameObject explosion;
    public GameObject Fire;
    public GameObject Wave;
    public GameObject fire2;
    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //Cria explosão e destrói o cubo
        if (Input.GetKeyDown("e")){
            Instantiate(explosion, transform.position, Quaternion.identity);// pos,vel,size
            Destroy(this.gameObject);
        }
        //Cria "fogo" atrás do cubo
        if (Input.GetKeyDown("d")){
            

           fire2 = Instantiate(Fire, transform.position, Quaternion.identity);
        
        }
        // if (Input.GetKeyUp("c")){
            
        //     Destroy(fire2);
        // }
        if (Input.GetKeyDown("space")){
            
            Instantiate(Wave, transform.position, Quaternion.identity);//noise
            
        }

    }
}
