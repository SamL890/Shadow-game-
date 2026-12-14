using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour, Interactable
{
    public int buttonId = 1;
    public static Dictionary<int, bool> buttons = new Dictionary<int, bool>();

    public void interact()
    {
        buttons[buttonId] = true;
        //Debug.Log("Interact");
    }
}
