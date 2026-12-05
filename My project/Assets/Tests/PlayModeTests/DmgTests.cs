
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TMPro;

public class DmgTests
{
    private GameObject enemyGameObject;
    private Enemy enemyComponent;
    private Player mockPlayer;
    private Points mockPoints;
    private WeaponSO mockWeapon;

    [SetUp]
    public void SetUp()
    {
        // 1. Cria game object e tag do jogador
        GameObject playerGO = new GameObject("TestPlayer");
        playerGO.tag = "Player";
        mockPlayer = playerGO.AddComponent<Player>();
        playerGO.AddComponent<CharacterController>();

        //Cria mocks das armas e do inimigo
        mockPlayer.Revolver = new GameObject("Revolver");
        mockPlayer.SMG = new GameObject("SMG");
        mockPlayer.Sniper = new GameObject("Sniper");
        
        GameObject firePointGO = new GameObject("FirePoint");
        mockPlayer.FirePoint = firePointGO.transform;
        
        mockPlayer.enemyCube = new GameObject("EnemyCubePrefab");
        mockPlayer.enemySpawn = new GameObject("EnemySpawnPoint");

        //texto para Update do Player
        GameObject uiTextP1 = new GameObject();
        GameObject uiTextP2 = new GameObject();
        mockPlayer.healthText = uiTextP1.AddComponent<TextMeshProUGUI>();
        mockPlayer.weaponText = uiTextP2.AddComponent<TextMeshProUGUI>();

        // mocks da arma atual e a Weaponlist do Player
        mockWeapon = ScriptableObject.CreateInstance<WeaponSO>();
        
        if (typeof(Weaponlist).IsSubclassOf(typeof(MonoBehaviour)))
        {
            mockPlayer.weapons = playerGO.AddComponent<Weaponlist>();
        }
        mockPlayer.weapons.weapon = new List<WeaponSO> { mockWeapon, mockWeapon, mockWeapon }; 
        mockPlayer.currentWeapon = mockWeapon;

        //objeto e tag do inimigo
        GameObject respawnGO = new GameObject("TestRespawn");
        respawnGO.tag = "Respawn";

        //objeto e tag de pontos
        GameObject pointsGO = new GameObject("TestPoints");
        pointsGO.tag = "Points";
        mockPoints = pointsGO.AddComponent<Points>();
        
        // texto dos pontos
        GameObject uiTextPoints = new GameObject();
        mockPoints.pointsText = uiTextPoints.AddComponent<TextMeshProUGUI>();
        mockPoints.player = mockPlayer;

        // criação do inimigo
        enemyGameObject = new GameObject("TestEnemy");
        enemyComponent = enemyGameObject.AddComponent<Enemy>();

        // texto do inimigo
        GameObject uiTextEnemy = new GameObject();
        enemyComponent.enemyHealthUI = uiTextEnemy.AddComponent<TextMeshProUGUI>();

        // valores de vida e se está morto
        enemyComponent.Health = 20f;
        enemyComponent.isDead = false;
    }

    [TearDown]
    public void TearDown()
    {
        // destroi os objetos 
        string[] Destroytags = { "Player", "Respawn", "Points" };
        foreach (var tag in Destroytags)
        {
            GameObject go = GameObject.FindGameObjectWithTag(tag);
            if (go != null) Object.DestroyImmediate(go);
        }

        if (enemyGameObject != null) Object.DestroyImmediate(enemyGameObject);

        // destroi objetos sem tags
        string[] DestroyNoTags = { "Revolver", "SMG", "Sniper", "FirePoint", "EnemyCubePrefab", "EnemySpawnPoint" };
        foreach (var name in DestroyNoTags)
        {
            GameObject go = GameObject.Find(name);
            if (go != null) Object.DestroyImmediate(go);
        }
        if (mockWeapon != null) Object.DestroyImmediate(mockWeapon);
    }

    [UnityTest]
    public IEnumerator Dmg_killEnemy()
    {
        // Arrange
        mockWeapon.baseDmg = 20f; 
        mockPlayer.Health = 100f; 

        // Act
        enemyComponent.Dmg();

        // Assert
        Assert.IsTrue(enemyComponent.isDead, "O inimigo deveria estar marcado como morto.");
        Assert.IsFalse(mockPoints.crit, "A flag de critico em Points deveria ser falsa.");
        Assert.AreEqual(100f, mockPlayer.Health, "A vida do jogador deveria ter sido resetada para 100.");

        yield return null; 

        Assert.IsTrue(enemyGameObject == null, "O GameObject do inimigo deveria ter sido destruído.");
    }

    [UnityTest]
    public IEnumerator DmgCrit_killEnemy()
    {
        // Arrange
        enemyComponent.Health = 10f;
        mockWeapon.baseDmg = 5f; 
        mockWeapon.critMult = 2f; 

        // Act
        enemyComponent.DmgCrit();

        // Assert
        Assert.AreEqual(0f, enemyComponent.Health, "A vida do inimigo deveria ter zerado.");
        Assert.IsTrue(enemyComponent.isDead, "O inimigo deveria estar marcado como morto.");
        Assert.IsTrue(mockPoints.crit, "A flag de critico em Points deveria ser verdadeira.");

        yield return null; 

        Assert.IsTrue(enemyGameObject == null, "O GameObject do inimigo deveria ter sido destruído.");
    }

    [UnityTest] 
    public IEnumerator Dmg_aliveEnemy() 
    {
        // Arrange
        enemyComponent.Health = 20f;
        mockWeapon.baseDmg = 5f;

        
        yield return null; 

        // Act
        enemyComponent.Dmg();

        // Assert
        Assert.AreEqual(15f, enemyComponent.Health, "A vida do inimigo não reduziu corretamente.");
        Assert.IsFalse(enemyComponent.isDead, "O inimigo não deveria morrer.");
    }
}