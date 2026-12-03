
using UnityEngine;

public class EnemyPersistence : MonoBehaviour
{
    void Start()
    {
        if (GameSession.enemyDefeated)
        {
            Destroy(gameObject);
        }
    }
}
