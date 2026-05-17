using Unity.VisualScripting;
using UnityEngine;

public class Sniper : MonoBehaviour
{
    public Bullet bulletPrefab;

    public Rotation rotation;
    private Vector3 targetDirection = Vector3.zero;

    public Menu menu;

    Bullet bullet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menu = FindObjectOfType<Menu>();
        rotation = GetComponent<Rotation>();
        
        InvokeRepeating("Shoot", 0, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        if(bullet == null) return;

        

        float size = (bullet.transform.position - transform.position).magnitude;
        // Debug.Log($"Size: {size}");
        if (size > 10f)
        {
            Destroy(bullet.gameObject);
            bullet = null;
        }

    }

    void Shoot()
    {
        if (menu.win)
            {return;}
        // Debug.Log($"Dot: {rotation.dot}");
        if (rotation.dot >= 0.99f && rotation.dot <= 1.1f && rotation.inDistance)
        {
        // Debug.Log("Shooting");
        Vector3 target = rotation.target.position;
        targetDirection = target - transform.position;
        bullet = Instantiate(bulletPrefab);
        bullet.transform.position = transform.position;
        bullet.target = targetDirection;
        }
        
    }
}
