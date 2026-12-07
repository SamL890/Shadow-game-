using UnityEngine;

public class Gate : MonoBehaviour
{
    public int buttonId = 1;

    void Update()
    {
        bool open = Button.buttons.ContainsKey(buttonId) && Button.buttons[buttonId];

        GetComponent<Collider2D>().enabled = ! open;

        GetComponent<SpriteRenderer>().enabled = ! open;
    }
}
