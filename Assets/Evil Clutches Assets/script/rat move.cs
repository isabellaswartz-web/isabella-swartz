using UnityEngine;

public class RatMove : MonoBehaviour
{
    public float speed = 6;
    public int point = 100;



    void Update()
    {
        transform.Translate(-transform.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            Destroy(gameObject);
        }
}
}
