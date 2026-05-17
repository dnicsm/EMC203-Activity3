using UnityEngine;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{

    public float speed = 5f;
    public SpriteRenderer spriteRenderer;

    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Movement script started on: " + gameObject.name);
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        var x = Input.GetAxis("Horizontal");
        var y = Input.GetAxis("Vertical");

        Debug.Log($"X: {x}, Y: {y}");

        transform.position += new Vector3(x, y, 0) * Time.deltaTime * speed;
        Debug.Log($"Position: {transform.position}");
        if (x != 0 || y != 0)
        {
            animator.SetBool("isWalking", true);
            Debug.Log($"isWalking: {animator.GetBool("isWalking")}");
            animator.SetFloat("LastInputX", x);
            animator.SetFloat("LastInputY", y);
        }
        else
        {
            animator.SetBool("isWalking", false);
            
        }
        animator.SetFloat("LiveInputX", x);
        animator.SetFloat("LiveInputY", y);

        Death();
    }

    public void Death()
{
    var bullets = FindObjectsByType<Bullet>(FindObjectsSortMode.None);
    
    foreach (Bullet b in bullets)
    {
        float distance = (transform.position - b.transform.position).magnitude;
        if (distance < 0.3f)
        {
            // Debug.Log("Player is hit by bullet");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
    }
}
}
