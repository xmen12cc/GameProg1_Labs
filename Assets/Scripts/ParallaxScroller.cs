using UnityEngine;

public class ParallaxScroller : MonoBehaviour
{
    [SerializeField] float scrollSpeed = 2f;

    float spriteWidth;
    float startX;

    void Start()
    {
        // Get the width of this sprite in world units
        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;
        startX = transform.position.x;
    }

    void Update()
    {
        // Move left
        transform.position += Vector3.left * scrollSpeed * Time.deltaTime;

        // If moved one full width to the left, reset to start
        if (transform.position.x <= startX - spriteWidth)
        {
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
        }
    }
}