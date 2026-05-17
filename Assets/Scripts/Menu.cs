using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public Transform player;
    public GameObject ui;
    public Rotation[] rotation;
    public bool win = false;


    
    private float distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotation = FindObjectsOfType<Rotation>();
        ui.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        distance = (player.position - transform.position).magnitude;
        // Debug.Log($"Distance: {distance}");
        if (distance < 1f)
        {
            // Debug.Log("Player is close to the menu");
            ui.SetActive(true);
            win = true;

            foreach (var rotation in rotation)
            {
                rotation.enabled = false;
            }
        }
    }
}
