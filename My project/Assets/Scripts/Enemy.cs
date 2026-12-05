using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    public Transform targetObj;
    public Player player;
    public float Health;
    public bool shootOnCooldown;
    public float shootTimer = 0;
    public bool isDead;
    public Points points;
    public float contactDmg = 10f;
    public GameObject weakPoint;
    public float critMultiplier = 1f;
    public TMP_Text enemyHealthUI;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        targetObj = GameObject.FindGameObjectWithTag("Respawn").GetComponent<Transform>();
        points = GameObject.FindGameObjectWithTag("Points").GetComponent<Points>();
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position = Vector3.MoveTowards(this.transform.position, targetObj.position, 1 * Time.deltaTime);
         enemyHealthUI.text = "EnemyHealth\n" + Health;
    }

    public void Dmg()
    {
        Health = Health - player.currentWeapon.baseDmg;
        

        if (Health <= 0)
        {
            isDead = true;

            points.crit = false;
            points.SetPoints();
            player.Health = 100f;
            Destroy(this.gameObject);
        }
    }
    public void DmgCrit()
    {
        Health = Health - player.currentWeapon.baseDmg * player.currentWeapon.critMult;
        

        if (Health <= 0)
        {
            isDead = true;

            points.crit = true;
            points.SetPoints();
            player.Health = 100f;
            Destroy(this.gameObject);
        }
    }
    
}
