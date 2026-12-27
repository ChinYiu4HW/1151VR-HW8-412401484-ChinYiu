using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rigid2D;
    private Animator animator;

    public float jumpForce = 680.0f;
    public float walkForce = 30.0f;
    public float maxWalkSpeed = 2.0f;
    public string clearSceneName = "ClearScene";

    void Start()
    {
        Application.targetFrameRate = 60;
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 跳躍（以垂直速度接近 0 防連跳）
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rigid2D.velocity.y) < 0.05f)
        {
            if (animator != null) animator.SetTrigger("JumpTrigger");
            rigid2D.AddForce(transform.up * jumpForce);
        }

        // 左右移動
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        float speedx = Mathf.Abs(rigid2D.velocity.x);
        if (speedx < maxWalkSpeed)
        {
            rigid2D.AddForce(transform.right * key * walkForce);
        }

        // 依移動方向翻轉
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 走路動畫速度連動
        if (animator != null)
        {
            animator.speed = speedx / 2.0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish") || other.name.ToLower().Contains("flag"))
        {
            SceneManager.LoadScene(clearSceneName);
        }
    }
}