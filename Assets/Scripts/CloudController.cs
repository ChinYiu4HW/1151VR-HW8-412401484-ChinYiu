using UnityEngine;

public class CloudController : MonoBehaviour
{
    public enum CloudType { Normal, Moving, Disappearing }

    [Header("雲朵狀態")]
    public CloudType cloudType = CloudType.Normal;

    [Header("移動雲設定")]
    public float moveDistance = 1.5f;
    public float moveSpeed = 2.0f;
    public bool verticalMove = false;

    [Header("消失雲設定")]
    public float disappearDelay = 1.5f;

    private Vector3 startPos;
    private SpriteRenderer sr;
    private bool triggeredDisappear = false;
    private float timer = 0f;

    void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        ApplyVisualHint();
    }

    void Update()
    {
        if (cloudType == CloudType.Moving)
        {
            float offset = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
            transform.position = verticalMove
                ? startPos + new Vector3(0f, offset, 0f)
                : startPos + new Vector3(offset, 0f, 0f);
        }

        if (cloudType == CloudType.Disappearing && triggeredDisappear)
        {
            timer += Time.deltaTime;
            if (sr != null)
            {
                float alpha = Mathf.Clamp01(1f - (timer / disappearDelay));
                Color c = sr.color;
                c.a = Mathf.Lerp(0.25f, 1f, alpha);
                sr.color = c;
            }

            if (timer >= disappearDelay)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (cloudType == CloudType.Disappearing && collision.gameObject.CompareTag("Player"))
        {
            triggeredDisappear = true;
        }
    }

    private void ApplyVisualHint()
    {
        if (sr == null) return;
        switch (cloudType)
        {
            case CloudType.Moving:
                sr.color = new Color(0.7f, 0.9f, 1f, 1f);
                break;
            case CloudType.Disappearing:
                sr.color = new Color(1f, 0.8f, 0.6f, 1f);
                break;
            default:
                sr.color = Color.white;
                break;
        }
    }
}