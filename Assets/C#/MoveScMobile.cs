using StarterAssets;
using UnityEngine;

public class MoveScMobile : MonoBehaviour
{
    public StarterAssetsInputs inputs;
    public Rigidbody body;
    void Start()
    {
        
    }
	void Update()
    {
        float horizontal = inputs.move.x;
        float vertical = inputs.move.y;

        Vector3 direction = new Vector3 (horizontal, 0, vertical);

        body.AddForce(direction * 10);

        bool isJump = inputs.jump;
        if (isJump)
        {
            body.linearVelocity = new Vector3(body.linearVelocity.x, 10, body.linearVelocity.z);
        }
    }
}
