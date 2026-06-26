using UnityEngine;

public class Pyla : MonoBehaviour
{
 private void OnCollisionEnter(Collision collision)
{
    EnemyHP enemy = collision.gameObject.GetComponent<EnemyHP>();

    if (enemy != null)
    {
        enemy.TakeDamage(10);
    }

    Destroy(gameObject);
}
}

