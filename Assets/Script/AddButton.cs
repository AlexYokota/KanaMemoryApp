using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddButton : MonoBehaviour
{

    [SerializeField]
    private Transform memoryfield;

    [SerializeField]
    private GameObject btn;

    private int[] difficulty = new int[5] { 8, 12, 16, 24, 36 };
    private int diff;

    private void Awake()
    {

        int index = (int)PlayerPrefs.GetFloat("Difficulty");
        diff = difficulty[index];

        for(int i=0; i< diff; i++)
        {
            GameObject button = Instantiate(btn);
            button.name = "" + i;
            button.transform.SetParent(memoryfield, false);

        }

    }
}
