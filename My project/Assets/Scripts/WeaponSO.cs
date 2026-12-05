using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "WeaponSO") ]
public class WeaponSO : ScriptableObject
{
   public float baseDmg;
   public float critMult;
   public float shootCD;
   public string weaponName;
}
