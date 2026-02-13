using UnityEngine;

public class Food : MonoBehaviour
{
    public int attackPoint = 5;

    void OnTriggerEnter(Collider other)
    {
         Debug.Log("Hit" + other.gameObject.name);
        var helath = other.gameObject.GetComponent<HealthV1>();
        helath.TakeDamage(attackPoint);
    }
}
