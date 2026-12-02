using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float speed = 0.5f;
    private Camera mainCamera;
    private float cloudWidth;

    void Start()
    {
        mainCamera = Camera.main;
        cloudWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        float leftEdge = mainCamera.ViewportToWorldPoint(Vector3.zero).x;

        if (transform.position.x + cloudWidth / 2 < leftEdge)
        {
            float rightEdge = mainCamera.ViewportToWorldPoint(Vector3.right).x;
            transform.position = new Vector3(rightEdge + cloudWidth / 2, transform.position.y, transform.position.z);
        }
    }
}
