using UnityEngine;

public class gate : MonoBehaviour
{
    public int buttonId = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool open = button.buttons.ContainsKey(buttonId) && button.buttons[buttonId];

        GetComponent<Collider2D>().enabled = ! open;

        GetComponent<SpriteRenderer>().enabled = ! open;
    }
}
