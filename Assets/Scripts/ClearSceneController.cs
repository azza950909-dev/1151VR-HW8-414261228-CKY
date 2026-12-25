using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";

    public void RestartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RestartGame();
        }
    }
}
