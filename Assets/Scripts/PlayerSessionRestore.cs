
using UnityEngine;

public class PlayerSceneRestore : MonoBehaviour
{
    void Start()
    {
        if (GameSession.returnSceneName != null)
        {
            transform.position = GameSession.playerPosition;
            transform.rotation = GameSession.playerRotation;
        }
    }
}
