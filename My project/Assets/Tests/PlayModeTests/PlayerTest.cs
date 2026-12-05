using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TMPro;

public class PlayerTests
{
    private GameObject playerGO;
    private Player playerComponent;
    private GameObject enemyGO;
    private Enemy enemyComponent;
    
    // Guardamos referências das armas criadas para o teste de troca
    private WeaponSO revolverWeapon;
    private WeaponSO smgWeapon;
    private WeaponSO sniperWeapon;

    [SetUp]
    public void SetUp()
    {
        // cria o jogador na posição 0
        playerGO = new GameObject("TestPlayer");
        playerGO.tag = "Player";
        playerGO.transform.position = Vector3.zero;
        playerGO.transform.rotation = Quaternion.identity;

        playerComponent = playerGO.AddComponent<Player>();
        playerGO.AddComponent<CharacterController>();

        // cria o ponto de tiro do player
        GameObject firePointGO = new GameObject("FirePoint");
        firePointGO.transform.SetParent(playerGO.transform);
        firePointGO.transform.localPosition = new Vector3(0, 0, 0.5f);
        playerComponent.FirePoint = firePointGO.transform;

        // atribui as armas ao player
        playerComponent.Revolver = new GameObject("RevolverAsset");
        playerComponent.SMG = new GameObject("SMGAsset");
        playerComponent.Sniper = new GameObject("SniperAsset");
        
        playerComponent.enemyCube = new GameObject();
        playerComponent.enemySpawn = new GameObject();

        // cria TMP
        playerComponent.healthText = new GameObject().AddComponent<TextMeshProUGUI>();
        playerComponent.weaponText = new GameObject().AddComponent<TextMeshProUGUI>();

        // instancia as armas
        revolverWeapon = ScriptableObject.CreateInstance<WeaponSO>();
        revolverWeapon.baseDmg = 5;
        revolverWeapon.critMult = 2f;

        smgWeapon = ScriptableObject.CreateInstance<WeaponSO>();
        smgWeapon.baseDmg = 5f;
        smgWeapon.critMult = 1.5f;

        sniperWeapon = ScriptableObject.CreateInstance<WeaponSO>();
        sniperWeapon.baseDmg = 10f;
        sniperWeapon.critMult = 4f;

        // cria a lista de armas
        if (typeof(Weaponlist).IsSubclassOf(typeof(MonoBehaviour)))
        {
            playerComponent.weapons = playerGO.AddComponent<Weaponlist>();
        }
        else
        {
            playerComponent.weapons = System.Activator.CreateInstance<Weaponlist>();
        }

        // bota as armas na lista
        playerComponent.weapons.weapon = new List<WeaponSO> { revolverWeapon, smgWeapon, sniperWeapon };
        playerComponent.currentWeapon = revolverWeapon; // default é o revolver

        // declara os objetos do script inimigo
        GameObject respawnGO = new GameObject("TestRespawn");
        respawnGO.tag = "Respawn";

        GameObject pointsGO = new GameObject("TestPoints");
        pointsGO.tag = "Points";
        Points pointsComp = pointsGO.AddComponent<Points>();
        pointsComp.pointsText = new GameObject().AddComponent<TextMeshProUGUI>();
        pointsComp.player = playerComponent;

        //cria o inimigo na posição (0, 0, 5)
        enemyGO = new GameObject("TestEnemy");
        enemyGO.transform.position = new Vector3(0, 0, 5f);
        
        BoxCollider collider = enemyGO.AddComponent<BoxCollider>();
        collider.size = Vector3.one * 2f; 

        enemyComponent = enemyGO.AddComponent<Enemy>();
        enemyComponent.enemyHealthUI = new GameObject().AddComponent<TextMeshProUGUI>();
        enemyComponent.Health = 20f;
    }

    [TearDown]
    public void TearDown()
    {
        //destroi os objetos de player e inimigo , depois as tags, depois as armas
        Object.DestroyImmediate(enemyGO);
        
        string[] DestroyTags = {"Player", "Respawn", "Points" };
        foreach (var tag in DestroyTags)
        {
            GameObject go = GameObject.FindGameObjectWithTag(tag);
            if (go != null) Object.DestroyImmediate(go);
        }

        if (revolverWeapon != null) Object.DestroyImmediate(revolverWeapon);
        if (smgWeapon != null) Object.DestroyImmediate(smgWeapon);
        if (sniperWeapon != null) Object.DestroyImmediate(sniperWeapon);
    }

    [UnityTest]
    public IEnumerator Shooting_noWeakpoint()
    {
        yield return null;
        playerComponent.Shooting();
        Assert.AreEqual(15f, enemyComponent.Health, "O Raycast deveria ter atingido o corpo do inimigo e aplicado dano normal.");
    }

    [UnityTest]
    public IEnumerator Shooting_hitWeakpoint_Crit()
    {
        // remove o colisor do corpo principal temporariamente 
        Object.DestroyImmediate(enemyGO.GetComponent<BoxCollider>());

        GameObject weakPointGO = new GameObject("Weakpoint");
        weakPointGO.tag = "Weakpoint"; 
        
        // coloca um boxcollider no ponto fraco
        BoxCollider weakCollider = weakPointGO.AddComponent<BoxCollider>();
        weakCollider.size = new Vector3(2f, 2f, 2f);

        // posiciona o ponto fraco na linha de tiro 
        weakPointGO.transform.position = new Vector3(0f, 0f, 4f);

        // adiciona script de dano ao weakpoint
        Enemy weakEnemyComp = weakPointGO.AddComponent<Enemy>();
        weakEnemyComp.enemyHealthUI = new GameObject().AddComponent<TextMeshProUGUI>();
        weakEnemyComp.Health = 20f;

        // muda os colisores
        yield return new WaitForFixedUpdate();
        yield return null;

        // Act
        playerComponent.Shooting();

        // Assert 
        Assert.AreEqual(10f, weakEnemyComp.Health, "O Raycast deveria ter atingido o colisor com a tag Weakpoint e acionado DmgCrit().");
        
        Object.DestroyImmediate(weakPointGO);
    }

    [Test]
    public void WeaponSwap()
    {
        //simula a troca para a SMG (X)
        playerComponent.currentWeapon = playerComponent.weapons.weapon[1];
        playerComponent.Revolver.SetActive(false);
        playerComponent.SMG.SetActive(true);
        playerComponent.Sniper.SetActive(false);

        // asserts para a SMG
        Assert.AreEqual(smgWeapon, playerComponent.currentWeapon, "A arma atual deveria ser a SMG.");
        Assert.IsFalse(playerComponent.Revolver.activeSelf, "O Revólver deveria estar desativado.");
        Assert.IsTrue(playerComponent.SMG.activeSelf, "A SMG deveria estar ativada.");
        Assert.IsFalse(playerComponent.Sniper.activeSelf, "A Sniper deveria estar desativada.");

        // simula a troca para a Sniper (C)
        playerComponent.currentWeapon = playerComponent.weapons.weapon[2];
        playerComponent.Revolver.SetActive(false);
        playerComponent.SMG.SetActive(false);
        playerComponent.Sniper.SetActive(true);

        // asserts para a Sniper
        Assert.AreEqual(sniperWeapon, playerComponent.currentWeapon, "A arma atual deveria ser a Sniper.");
        Assert.IsFalse(playerComponent.Revolver.activeSelf, "O Revólver deveria estar desativado.");
        Assert.IsFalse(playerComponent.SMG.activeSelf, "A SMG deveria estar desativada.");
        Assert.IsTrue(playerComponent.Sniper.activeSelf, "A Sniper deveria estar ativada.");
    }
}