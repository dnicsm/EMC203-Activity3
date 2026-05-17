using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class Shotgun : MonoBehaviour
{
    public Bullet bulletPrefab;

    public Rotation rotation;
    private Vector3 targetDirection = Vector3.zero;

    public float angle;
    public float speed = 5f;

    private List<Bullet> bullets = new List<Bullet>();

    Bullet bullet;
    public Menu menu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotation = GetComponent<Rotation>();   
        menu = FindObjectOfType<Menu>();     
        InvokeRepeating("Shoot", 0, 2f);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(bullets.Count == 0) return;
        float size = (bullets[0].transform.position - transform.position).magnitude;

        if(size > 5f)
        {
            Debug.Log($"Size: {size}");
            DestroyBullets();
        }

    }

    void Shoot()
    {   
            // Debug.Log($"Dot: {rotation.dot}");
            if (menu.win)
            {return;}
            if (rotation.dot >= 0.70f && rotation.dot <= 1.30f && rotation.inDistance)
            {
                float centerAngle = rotation.angle;
                for(int i = 0; i < 5; i++)
                {
                angle = centerAngle + (i - 2) * (rotation.cone / 5f);
                // Debug.Log($"Angle: {angle}");
                // Debug.Log("Shooting");

                Vector3 target = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0);
                Bullet bullet = Instantiate(bulletPrefab);
                bullet.transform.position = transform.position;
                bullet.target = target;
                bullets.Add(bullet);
                }
            }
        
    }

    void DestroyBullets()
    {
        foreach (Bullet b in bullets)
        {
            Destroy(b.gameObject);
        }
        bullets.Clear();
    }
}
