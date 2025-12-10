using UnityEngine;
using GameJolt.UI;
using GameJolt.API;

public class LevelSelectorScene : MonoBehaviour
{
    private void Start()
    {
        int count = PlayerPrefs.GetInt("logged", 0);
        count++;
        PlayerPrefs.SetInt("logged", count);

        Scores.Add(count, $"Se logueo {count} veces", 1047004);


        Trophies.TryUnlock(284781);
    }
}
