using UnityEngine;

public class Finish : MonoBehaviour
{
    public Stopwatch time;
    public RoutePoint finishPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && finishPoint.isActiveForPlayer)
        {
            time.hasFinished = true;
        }
    }
}
