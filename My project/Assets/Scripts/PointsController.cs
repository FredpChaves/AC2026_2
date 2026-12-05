public class PointsController
{
    public float TotalPoints { get; private set; }
    private float _killpointBase;


    public PointsController(float initialPoints, float killpointBase)
    {
        TotalPoints = initialPoints;
        _killpointBase = killpointBase;
    }

    public void AddPoints(float playerHealthPercent, float critMultiplier)
    {
        float gainPoints = _killpointBase *critMultiplier;
        float gainPointsHealth = gainPoints * playerHealthPercent;
        TotalPoints += gainPointsHealth;
    }
}
