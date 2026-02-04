using StarterAssets;
using UnityEngine;

public class MoveSc : MonoBehaviour
{
	public Rigidbody rb;
	public Animator anim;
	
	
	public float speed = 10f;
	public float jumpModifier = 10f;
	public float speedConstrains = 10;
	
	
	public bool isJump;

	public bool isJumpAnim=false;
	public bool isMoveAnim=false;
	public bool isMoveBAnim=false;
	public bool isMoveRAnim = false;
	public bool isMoveLAnim = false;

	public StarterAssetsInputs inputs;


	public enum ControlVariant 
	{
		Mobile,
		Pc,
	}

	public ControlVariant control = ControlVariant.Pc;


	void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	void OnCollisionStay(Collision collision)
	{
		if (collision.collider.CompareTag("Terrain"))
		{
			isJump = true;
		}
		else 
		{
			isJump=false;
		}
	}
	void OnCollisionExit(Collision collision)
	{
		isJump = false;	
	}
	void Update()
    {
		
	}

	public void FixedUpdate()
	{
		Vector3 directionMove = new Vector3();


		if (control == ControlVariant.Pc)
		{
			if (Input.GetKey(KeyCode.W))
			{
				directionMove = Vector3.forward;
				isMoveAnim = true;
			}
			else 
			{
				isMoveAnim=false;
			}

			if (Input.GetKey(KeyCode.A))
			{
				directionMove = Vector3.left;
				isMoveLAnim = true;
			}
			else 
			{
				isMoveLAnim=false;
			}

			if (Input.GetKey(KeyCode.D))
			{
				directionMove = Vector3.right;
				isMoveRAnim = true;
			}
			else
			{
				isMoveRAnim = false;
			}

			if (Input.GetKey(KeyCode.S))
			{
				directionMove = Vector3.back;
				isMoveBAnim = true;
			}
			else 
			{
				isMoveBAnim=false;
			}

			if (Input.GetKey(KeyCode.Space))
			{
				Jump(Vector3.up);
				isJumpAnim = true;
			}
			else
			{
				isJumpAnim = false;
			}

		}
		else if (control == ControlVariant.Mobile)
		{
			float horizontal = inputs.move.x;
			float vertical = inputs.move.y;
			directionMove = new Vector3(horizontal, 0, vertical);
			if (horizontal == 0)
			{
				isMoveAnim = false;
				isMoveBAnim = false;
			}
			else if (horizontal >= 0)
			{

				isMoveAnim = true;
				isMoveBAnim = false;
			}
			else 
			{
				isMoveAnim = false;
				isMoveBAnim = true;
			}
			bool jumpPressed = inputs.jump;
			if (jumpPressed && isJump == true)
			{
				Jump(Vector3.up);
				isJumpAnim = true;
			}
		}
		Move(directionMove);
		if (Mathf.Abs(rb.linearVelocity.x) > speedConstrains) 
		{
			rb.linearVelocity = new Vector3(speedConstrains * Mathf.Sign(rb.linearVelocity.x), rb.linearVelocity.y, rb.linearVelocity.z);
		}
		if (Mathf.Abs(rb.linearVelocity.z) > speedConstrains) 
		{
			rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, speedConstrains * Mathf.Sign(rb.linearVelocity.z));
		}

		anim.SetBool("Jump", isJumpAnim);

		anim.SetBool("RunF", isMoveAnim);
		anim.SetBool("RunB", isMoveBAnim);
		anim.SetBool("RunR", isMoveRAnim);
		anim.SetBool("RunL", isMoveLAnim);

	}

	void Move(Vector3 direction)
	{
		rb.AddForce(direction * speed, ForceMode.Impulse);
	}
	void Jump(Vector3 direction)
	{
		if (isJump == true) 
		{
			rb.AddForce(direction * speed * jumpModifier, ForceMode.Impulse);
		}
	}

}