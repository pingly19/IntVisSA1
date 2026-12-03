
using UnityEngine;
using System.Collections.Generic;

public static class GameSession
{
    public static string returnSceneName;

    public static Vector3 playerPosition;
    public static Quaternion playerRotation;

    // Stores the IDs of individually defeated enemies.
    public static HashSet<string> defeatedEnemyIds =
        new HashSet<string>();

    // Stores the enemy currently being investigated.
    public static string currentEnemyId;

    public static EnemyEmailData currentEmailData;

    public static bool IsEnemyDefeated(string enemyId)
    {
        return defeatedEnemyIds.Contains(enemyId);
    }

    public static void DefeatEnemy(string enemyId)
    {
        defeatedEnemyIds.Add(enemyId);
    }
}
