
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSceneRestore : MonoBehaviour
{
    void Start()
    {
        if (string.IsNullOrEmpty(GameSession.returnSceneName))
            return;

        if (SceneManager.GetActiveScene().name != GameSession.returnSceneName)
            return;

        transform.SetPositionAndRotation(
            GameSession.playerPosition,
            GameSession.playerRotation
        );

        GameSession.returnSceneName = null;
    }
}
