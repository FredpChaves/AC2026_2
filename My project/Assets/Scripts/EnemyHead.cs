using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    public Player player;
    public float critDmg;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OnMouseDown()
    {
        critDmg = player.currentWeapon.baseDmg * player.currentWeapon.critMult;
        print(critDmg);
        
    }
}
