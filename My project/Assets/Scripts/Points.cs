using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Points : MonoBehaviour
{
    public Player player; 
    public float totalPoints = 0;
    public float killpointBase = 10;
    public TMP_Text pointsText;
    public bool crit;

    private PointsController controller;

    void Start()
    {
        controller = new PointsController(totalPoints, killpointBase);
        SetPointsUI();
    }

    public void SetPoints()
    {
        // Delega toda a matemática para o controlador puro
        if(crit)
        {
            controller.AddPoints(player.HealthPercent, 2);
        }
        if (!crit)
        {
            controller.AddPoints(player.HealthPercent, 1);
        }
        SetPointsUI();
    }

    private void SetPointsUI()
    {
        pointsText.text = "Points: " + controller.TotalPoints;
    }


}

