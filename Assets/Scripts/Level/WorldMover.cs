using UnityEngine;

public class WorldMover : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        transform.Translate(Vector2.left * Time.deltaTime * speed);
    }
}