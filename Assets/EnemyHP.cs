using UnityEngine;

public class EnemyHP : MonoBehaviour
{
    [SerializeField] int HP = 100;
    [SerializeField] int scoreForKill = 10;
    [SerializeField] GameObject HPpref;

    Player player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")
            .GetComponent<Player>();
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;

        if (HP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (player != null)
        {
            player.AddScore(scoreForKill);
            random();
        }

        Destroy(gameObject);
    }

    void random()
    {
        int random = Random.Range(1, 101);
        if(random <= 100)
        {
            HPs();
        }
    }

    void HPs()
    {
        Instantiate(HPpref, transform.position, Quaternion.identity);
    }
}