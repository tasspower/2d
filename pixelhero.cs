using UnityEngine;

public class pixelhero : MonoBehaviour
{
    [serializefield] private float Speed;
    private Rigidbody2D body;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }
    private void Update()
    body.Velocity = new Vector2(Input.GetAxis("Horizontal")*Speed,body.Velocity.y);

    if(Input.Getkey(keycode.space))
    body.Velocity = new Vector2(body.Velocity.x,Speed);
}
