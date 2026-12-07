using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManagement : MonoBehaviour
{
    public Slider diff;
    public Text difftext;

    private string[] diffstring = new string[5] { "Very Easy", "Easy", "Medium", "Hard", "Extreme" };

    private void Awake()
    {
        diff.value = PlayerPrefs.GetFloat("Difficulty");
        int index = (int)diff.value;
        difftext.text = diffstring[index];
    }

    public void RoHi()
    {
        PlayerPrefs.SetString("Type1", "romaji");
        PlayerPrefs.SetString("Type2", "hiragana");
        SceneManager.LoadScene(1);
    }

    public void RoKa()
    {
        PlayerPrefs.SetString("Type1", "romaji");
        PlayerPrefs.SetString("Type2", "katakana");
        SceneManager.LoadScene(1);
    }

    public void HiKa()
    {
        PlayerPrefs.SetString("Type1", "hiragana");
        PlayerPrefs.SetString("Type2", "katakana");
        SceneManager.LoadScene(1);
    }

    public void SetDifficulty()
    {
        PlayerPrefs.SetFloat("Difficulty", diff.value);
        int index = (int)diff.value;
        difftext.text = diffstring[index];
    }

    public void quitgame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
         Application.Quit();
#endif
    }
}
