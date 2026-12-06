using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float speed = 0.5f;
    public float destroyX = -20f;

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
