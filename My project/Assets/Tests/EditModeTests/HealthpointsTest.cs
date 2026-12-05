using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TMPro;

public class PointsTests
{
    [Test]
    public void PointsBasedOnHealth_NoCrit()
    {
        // Arrange 
        float killpointBase = 10f;
        float initialPoints = 0f;
        float critMultiplier = 1f;
        var controller = new PointsController(initialPoints, killpointBase);
        float Health = 0.5f; // 50% de vida

        // Act 
        controller.AddPoints(Health, critMultiplier);

        // Assert 
        float resultadoEsperado = 5f; // 10 * 0.5 = 5
        Assert.AreEqual(resultadoEsperado, controller.TotalPoints);
    }

    [Test]
    public void PointsBasedOnHealth_Crit()
    {
        // Arrange 
        float killpointBase = 10f;
        float initialPoints = 0f;
        float critMultiplier = 2f; 
        var controller = new PointsController(initialPoints, killpointBase);
        float Health = 0.5f; // 50% de vida

        // Act 
        controller.AddPoints(Health, critMultiplier);

        // Assert 
        float resultadoEsperado = 10f; // 20 * 0.5 = 10
        Assert.AreEqual(resultadoEsperado, controller.TotalPoints);
    }
}


