using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
    public Elevator[] elevators;

    public void RequestElevator(int floor)
    {
        Elevator closest = null;
        float minDistance = float.MaxValue;

        foreach (Elevator e in elevators)
        {
            float distance = Mathf.Abs(e.currentFloor - floor);

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = e;
            }
        }

        if (closest != null)
        {
            closest.AddRequest(floor);
        }
    }
}