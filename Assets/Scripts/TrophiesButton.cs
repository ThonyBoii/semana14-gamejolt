using UnityEngine;
using GameJolt.UI;
using UnityEngine.UI;

public class TrophiesButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            GameJoltUI.Instance.ShowTrophies();
        });
    }
}
