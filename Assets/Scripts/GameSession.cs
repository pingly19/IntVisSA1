
using UnityEngine;
using System.Collections.Generic;

public static class GameSession
{
    public static string returnSceneName;

    public static Vector3 playerPosition;
    public static Quaternion playerRotation;

    public static string currentEnemyId;
    public static EnemyEmailData currentEmailData;

    // Enemy transformation and defeat states.
    public static HashSet<string> revealedEnemyIds = new HashSet<string>();

    public static HashSet<string> defeatedEnemyIds = new HashSet<string>();

    // Individual clue discovery states.
    public static HashSet<string> senderInspectedEnemyIds = new HashSet<string>();

    public static HashSet<string> linkInspectedEnemyIds = new HashSet<string>();

    public static bool IsEnemyRevealed(string enemyId)
    {
        return revealedEnemyIds.Contains(enemyId);
    }

    public static void RevealEnemy(string enemyId)
    {
        revealedEnemyIds.Add(enemyId);
    }

    public static bool IsEnemyDefeated(string enemyId)
    {
        return defeatedEnemyIds.Contains(enemyId);
    }

    public static void DefeatEnemy(string enemyId)
    {
        defeatedEnemyIds.Add(enemyId);
        revealedEnemyIds.Remove(enemyId);
    }

    public static bool IsSenderInspected(string enemyId)
    {
        return senderInspectedEnemyIds.Contains(enemyId);
    }

    public static bool IsLinkInspected(string enemyId)
    {
        return linkInspectedEnemyIds.Contains(enemyId);
    }

    public static void InspectSender(string enemyId)
    {
        senderInspectedEnemyIds.Add(enemyId);
        RevealEnemy(enemyId);
    }

    public static void InspectLink(string enemyId)
    {
        linkInspectedEnemyIds.Add(enemyId);
        RevealEnemy(enemyId);
    }

    // Checks whether every required enemy has been defeated.
    public static bool AreAllEnemiesDefeated(string[] requiredEnemyIds)
    {
        foreach (string enemyId in requiredEnemyIds)
        {
            if (!IsEnemyDefeated(enemyId))
                return false;
        }

        return true;
    }
}
