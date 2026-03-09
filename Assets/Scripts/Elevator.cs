using System.Collections.Generic;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    public float speed = 2f;
    public int currentFloor = 0;

    public float[] floorHeights = { -6f, -4f, -2f, 0f };

    Queue<int> requests = new Queue<int>();

    void Start()
    {
        transform.position = new Vector3(
            transform.position.x,
            floorHeights[0],
            0
        );

        currentFloor = 0;
    }

    void Update()
    {
        if (requests.Count == 0) return;

        int targetFloor = requests.Peek();
        float targetY = floorHeights[targetFloor];

        Vector3 targetPosition = new Vector3(
            transform.position.x,
            targetY,
            0
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            currentFloor = targetFloor;
            requests.Dequeue();
        }
    }

    public void AddRequest(int floor)
    {
        if (!requests.Contains(floor))
        {
            requests.Enqueue(floor);
        }
    }
}