using UnityEngine;
using System.Collections;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveDuration = 0.15f;
    public float verticalXOffset = 0.5f;
    public bool hasKey = false;
    public int heldKeyIndex = -1;

    public GameLoopManager gameLoop;

    public int maxHP = 3;
    public int currentHP;
    public UnityEngine.UI.Image[] heartImages;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    bool isMoving = false;

    [Header("Animator")]
    public Animator animator;
    private bool facingRight = false;

    void Start()
    {
        SetFacing(false);
        currentHP = maxHP;
        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;

        UpdateHearts();
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDamageSFX();

        // PENALTY BRUTAL: -300 per damage!
        if (gameLoop != null)
        {
            gameLoop.AddScore(-100);
            Debug.Log("DAMAGE TAKEN! Score penalty: -300");
        }

        if (currentHP == 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player mati!");
        if (gameLoop != null)
        {
            gameLoop.GameOver();
        }
    }

    void Update()
    {
        if (isMoving) return;

        Vector2 dir = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            dir = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            dir = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            dir = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            dir = Vector2.right;

        if (dir != Vector2.zero)
        {
            if (animator != null)
                animator.SetTrigger("Dash");

            if (dir.x != 0) SetFacing(dir.x > 0);

            TryMove(dir);
        }
    }

    void SetFacing(bool faceRight)
    {
        facingRight = faceRight;
        Vector3 scale = transform.localScale;
        scale.x = facingRight ? 1 : -1;
        scale.y = 1;
        transform.localScale = scale;
        transform.rotation = Quaternion.identity;
    }

    void TryMove(Vector2 dir)
    {
        Vector2 destination = (Vector2)transform.position + dir;

        if (IsBlocked(destination)) return;

        StartCoroutine(MoveTo(destination, dir));
    }

    bool IsBlocked(Vector2 destination)
    {
        Collider2D hit = Physics2D.OverlapBox(
            destination,
            Vector2.one * 0.8f,
            0,
            LayerMask.GetMask("Wall")
        );

        return hit != null;
    }

    public void UpdateHearts()
    {
        if (heartImages == null) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;

            if (i < currentHP)
                heartImages[i].sprite = fullHeart;
            else
                heartImages[i].sprite = emptyHeart;
        }
    }

    IEnumerator MoveTo(Vector2 destination, Vector2 dir)
    {
        isMoving = true;
        Vector2 start = transform.position;
        float t = 0f;

        float xOffset = 0f;

        while (t < 1)
        {
            t += Time.deltaTime / moveDuration;
            Vector2 targetPos = Vector2.Lerp(start, destination, t);
            targetPos.x += xOffset;
            transform.position = targetPos;
            yield return null;
        }

        transform.position = destination;
        isMoving = false;

        SetFacing(facingRight);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger detected: " + other.gameObject.name + " with tag: " + other.tag);

        if (other.CompareTag("Key") && !hasKey)
        {
            KeyItem keyItem = other.GetComponent<KeyItem>();
            if (keyItem != null)
            {
                hasKey = true;
                heldKeyIndex = keyItem.pairIndex;
                Debug.Log("=== KEY PICKED UP === Index: " + heldKeyIndex);
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayPickupKeySFX();
                Destroy(other.gameObject);
            }
        }

        if (other.CompareTag("Lock") && hasKey)
        {
            LockItem lockItem = other.GetComponent<LockItem>();
            Debug.Log("Lock detected. Lock pairIndex: " + (lockItem != null ? lockItem.pairIndex.ToString() : "NULL") + ", Player holding: " + heldKeyIndex);

            if (lockItem != null && lockItem.pairIndex == heldKeyIndex)
            {
                Debug.Log("=== LOCK MATCHED! === Opening lock with index: " + lockItem.pairIndex);
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayUnlockSFX();
                hasKey = false;
                heldKeyIndex = -1;

                if (gameLoop != null)
                {
                    Debug.Log("Calling GameLoopManager.OnLockOpened()");
                    gameLoop.OnLockOpened(other.gameObject);
                }
                else
                {
                    Debug.LogError("GameLoop is NULL! Cannot proceed to next level!");
                }

                Destroy(other.gameObject);
            }
            else
            {
                Debug.Log("Lock doesn't match! Need index: " + lockItem.pairIndex + ", but holding: " + heldKeyIndex);
            }
        }

        if (other.CompareTag("Damage"))
        {
            TakeDamage(1);
            if (animator != null)
                animator.SetTrigger("Hit");
        }
    }
}