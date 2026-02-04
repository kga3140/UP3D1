using JetBrains.Annotations;
using System.Data;
using UnityEngine;

public class CyberFlutterSc : MonoBehaviour
{
	Rigidbody rb;

	public GameObject wingStatic1;
    public GameObject wingStatic2;
    public GameObject wingStatic3;
    public GameObject wingStatic4;

    public GameObject wingNStatic1;
    public GameObject wingNStatic2;
    public GameObject wingNStatic3;
    public GameObject wingNStatic4;

	public bool motorOn=false;

	public float speed = 3f;
	public float rotationSpeed = 1.0f;
	public float brakePower = 10f;


	void Start()
    {
		rb=GetComponent<Rigidbody>();
		rb.useGravity = true;
		Static();
		
    }

	void Update()
	{	
		
	}

	private void FixedUpdate()
	{
		if (Input.GetKey(KeyCode.M))
		{
			motorOn = true;
			NStatic();
			rb.useGravity = false;
		}
		else if (Input.GetKey(KeyCode.N))
		{
			motorOn = false;
			Static();
			rb.useGravity = true;
		}
		if (motorOn == true)
		{
			if (Input.GetKey(KeyCode.Q))
			{
				Fly(Vector3.up);
			}
			else if (Input.GetKey(KeyCode.E))
			{

				Fly(Vector3.down);
			}
			else if (Input.GetKey(KeyCode.W))
			{
				Fly(Vector3.forward);
			}
			else if (Input.GetKey(KeyCode.S))
			{
				Fly(Vector3.back);
			}
			else if (Input.GetKey(KeyCode.D))
			{
				Fly(Vector3.right);
			}
			else if (Input.GetKey(KeyCode.A))
			{
				Fly(Vector3.left);
			}
			else if (Input.GetKey(KeyCode.RightArrow))
			{
				TurnR();
			}
			else if (Input.GetKey(KeyCode.LeftArrow))
			{
				TurnL();
			}
			else
			{
				Vector3 brakingForce = -rb.linearVelocity * brakePower;
				rb.AddForce(brakingForce, ForceMode.Acceleration);
				rb.angularVelocity = Vector3.zero;
			}
		}
		else if (motorOn == false)
		{
			Static();
			rb.useGravity = true;
		}
	}
	void Static() 
    {
		wingNStatic1.SetActive(false);
		wingNStatic2.SetActive(false);
		wingNStatic3.SetActive(false);
		wingNStatic4.SetActive(false);

		wingStatic1.SetActive(true);
		wingStatic2.SetActive(true);
		wingStatic3.SetActive(true);
		wingStatic4.SetActive(true);
	}

    void NStatic() 
    {
		wingNStatic1.SetActive(true);
		wingNStatic2.SetActive(true);
		wingNStatic3.SetActive(true);
		wingNStatic4.SetActive(true);

		wingStatic1.SetActive(false);
		wingStatic2.SetActive(false);
		wingStatic3.SetActive(false);
		wingStatic4.SetActive(false);
	}


	void Fly(Vector3 direction) 
	{
		rb.AddForce(direction * speed, ForceMode.Impulse);
	}
	/*
	void FlyUp()
	{
		rb.AddForce(Vector3.up * speed, ForceMode.Impulse);
	}

	void FlyD()
	{
		rb.AddForce(Vector3.down * speed, ForceMode.Impulse);
	}

	void FlyF()
	{
		rb.AddForce(Vector3.forward * speed, ForceMode.Impulse);
	}

	void FlyB()
	{
		rb.AddForce(Vector3.back * speed, ForceMode.Impulse);
	}
	void FlyR()
	{
		rb.AddForce(Vector3.right * speed, ForceMode.Impulse);
	}

	void FlyL()
	{
		rb.AddForce(Vector3.left * speed, ForceMode.Impulse);

	}
*/
	void TurnR() 
	{
		Vector3 torque = Vector3.up * rotationSpeed;
		rb.AddTorque(torque);
	}
	void TurnL()
	{
		Vector3 torque = Vector3.down * rotationSpeed;
		rb.AddTorque(torque);
	}
}
