using UnityEngine;

public class HealthController : MonoBehaviour
{
    public delegate void DiedEventHandler();
    public event DiedEventHandler DiedEvent;

    public delegate void DamagedEventHandler();
    public event DamagedEventHandler DamagedEvent;

    public int maxPoints = 5;
    public int points = 0;

    public float Percentage
    {
        get { return (float) points / maxPoints; }
    }

    public HealthController()
    {
        points = maxPoints;
    }

    public void SetPoints(int points)
    {
        this.points = points;
        if (this.points < 0) this.points = 0;
        if (this.points > maxPoints) this.points = maxPoints;
        DamagedEvent?.Invoke();
    }
    
    public void Damage(int points)
    {
        SetPoints(this.points - points);
        if (this.points <= 0) DiedEvent?.Invoke();
    }
}
