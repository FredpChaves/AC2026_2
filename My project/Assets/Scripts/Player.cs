using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    public WeaponSO currentWeapon;
    [SerializeField]
    public Weaponlist weapons;
    public GameObject Revolver;
    public GameObject SMG;
    public GameObject Sniper;
    public Transform FirePoint;
    public Enemy enemy;
    public bool shootOnCooldown;
    public float shootTimer = 0;
    public float Health = 100f;
    public float HealthPercent;
    public TMP_Text healthText; 
    public TMP_Text weaponText;
    public GameObject enemyCube;
    public GameObject enemySpawn;
    public GameObject weakPoint;
    RaycastHit hit;
    public float speed = 5.0f;
    private CharacterController controller;
    void Start()
    {
        currentWeapon = weapons.weapon[0];
    }

    // Update is called once per frame
    void Update()
    {
        controller = GetComponent<CharacterController>();
        if (shootOnCooldown)
        {
            shootCooldown();
        }
        if (Input.GetKeyDown("space"))
        {
            if(!shootOnCooldown){
            Shooting();
            shootOnCooldown = true;
            
            }
            if (shootOnCooldown)
            {
                print("shot on cooldown");
                
            }
        }
        if (Input.GetKeyDown("e"))
        {
            PlayerDmg();
        }
        
        if (Input.GetKeyDown("q"))
        {
            SpawnEnemy();
        }

        if (Input.GetKeyDown("z"))
        {
            currentWeapon = weapons.weapon[0];
            Revolver.SetActive(true);
            Sniper.SetActive(false);
            SMG.SetActive(false);
            
        }
        if (Input.GetKeyDown("x"))
        {
            currentWeapon = weapons.weapon[1];
            Revolver.SetActive(false);
            SMG.SetActive(true);
            Sniper.SetActive(false);
        }
        if (Input.GetKeyDown("c"))
        {
            currentWeapon = weapons.weapon[2];
            Revolver.SetActive(false);
            SMG.SetActive(false);
            Sniper.SetActive(true);
        }
        Debug.DrawRay(FirePoint.position, transform.TransformDirection(Vector3.forward)* hit.distance, Color.yellow);
        HealthPercent = Health/100;

        healthText.text = "Health: " + Health;
        weaponText.text = "Weapon Stats\n" + "DMG: " + currentWeapon.baseDmg + 
        "\nCrit: " + currentWeapon.critMult +"X\n" +
        "Shot Cooldown: " + currentWeapon.shootCD + "sec";

        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");    

        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        controller.Move(move * speed * Time.deltaTime);

        
    }

    public void Shooting()
    {
        //RaycastHit hit;
        if(Physics.Raycast(FirePoint.position, transform.TransformDirection(Vector3.forward),out hit, 100))
        {
            //Debug.DrawRay(FirePoint.position, transform.TransformDirection(Vector3.forward)* hit.distance, Color.yellow);

            enemy = hit.transform.GetComponent<Enemy>();

             if (enemy == null) return; 

            if (hit.collider.CompareTag("Weakpoint"))
            {
                enemy.DmgCrit();
            }
            else
            {
                enemy.Dmg(); 
            }
                
        }
    }

    public void shootCooldown()
    {
        shootTimer += Time.deltaTime;
        if (shootTimer > currentWeapon.shootCD)
        {
            shootOnCooldown = false;
            print("shootReady");
            shootTimer = 0;
        }
    }
    public void PlayerDmg()
    {
        Health = Health - enemy.contactDmg;
    }
    public void SpawnEnemy()
    {
        Instantiate(enemyCube, enemySpawn.transform.position, Quaternion.identity);
    }

    
}
