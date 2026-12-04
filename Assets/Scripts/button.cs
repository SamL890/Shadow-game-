using System.Collections.Generic;
using UnityEngine;

public class button : MonoBehaviour, Iinteractible
{
    public int buttonId = 1;
    public static Dictionary<int, bool> buttons = new Dictionary<int, bool>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void interacte()
    {
        buttons[buttonId] = true;
        Debug.Log("stufffffff");
    }
}
