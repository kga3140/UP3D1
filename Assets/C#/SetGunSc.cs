using UnityEngine;

public class SetGunSc : MonoBehaviour
{
    public GameObject gun;
    public GameObject gun1;
    public GameObject gun2;

    public bool gunIsOn=false;
    public bool gunIsOn1=false;
    public bool gunIsOn2=false;
    void Start()
    {
        gun.SetActive(false);
        gun1.SetActive(false); 
        gun2.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            
             
            gun.SetActive(true);
            gun1.SetActive(false);
            gun2.SetActive(false);
            gunIsOn=true;
            gunIsOn1 = false;
            gunIsOn2 = false;
            
            
        }   
        if (Input.GetKey(KeyCode.Alpha2))
        {
			gun.SetActive(false);
            gun1.SetActive(true);
			gun2.SetActive(false);
			gunIsOn = false;
			gunIsOn1 = true;
			gunIsOn2 = false;
		
		}
        if (Input.GetKey(KeyCode.Alpha3)) 
        {
			
			
			gun.SetActive(false);
            gun1.SetActive(false);
			gun2.SetActive(true);
			gunIsOn = false;
			gunIsOn1 = false;
			gunIsOn2 = true;
			
		}

	}
}
