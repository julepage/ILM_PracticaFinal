using UnityEngine;

public class GoalManager : MonoBehaviour
{
    public GameObject ball;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == ball)
        {
            Vector3 v = new Vector3(0, 10, 0);
            ball.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            ball.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            ball.transform.position = v;
        }
    }
}