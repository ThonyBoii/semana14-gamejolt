using UnityEngine;
using GameJolt.UI;
using UnityEngine.SceneManagement;

public class MainScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameJoltUI.Instance.ShowSignIn((success) =>
        {
            if (success)
            {
                SceneManager.LoadScene("LevelScene");
            }
            else
            {
                Debug.Log("Error");
            }
        });
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
