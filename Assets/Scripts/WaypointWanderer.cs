using System.Collections;
using UnityEngine;

public class WaypointWanderer : MonoBehaviour
{
    [SerializeField] Transform waypointsParent;  // drag WayPoints here
    [SerializeField] float moveSpeed = 3f;
    [SerializeField] float arrivalDistance = 0.1f;

    Transform[] waypoints;
    Transform currentTarget;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        // Grab all child waypoints from the parent
        waypoints = new Transform[waypointsParent.childCount];
        for (int i = 0; i < waypointsParent.childCount; i++)
        {
            waypoints[i] = waypointsParent.GetChild(i);
        }

        // Start the coroutine
        StartCoroutine(WanderRoutine());
    }

    IEnumerator WanderRoutine()
    {
        while (true) // loop forever
        {
            // Pick a random waypoint
            int randomIndex = Random.Range(0, waypoints.Length);
            currentTarget = waypoints[randomIndex];

            // Match the wanderer's color to the target waypoint
            sr.color = currentTarget.GetComponent<SpriteRenderer>().color;

            // Move toward the target until we arrive
            while (Vector3.Distance(transform.position, currentTarget.position) > arrivalDistance)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    currentTarget.position,
                    moveSpeed * Time.deltaTime
                );

                yield return null; // wait one frame then continue
            }

            // Small pause before picking next waypoint
            yield return new WaitForSeconds(0.5f);
        }
    }
}