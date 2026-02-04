using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenuSc : MonoBehaviour
{
	public GameObject PauseCanvas;
	public Button ResumeButton;
	public Button ExitButton;

	public bool IsPause=false;

	

	private void Start()
	{
		ResumeButton.onClick.AddListener(Resume);
		PauseCanvas.SetActive(false);
	}
	void Update()
    {
		if(Input.GetKey(KeyCode.Escape)&&IsPause==false) 
		{
			Pause();
			WaitForSeconds waitForSeconds = new WaitForSeconds(2);
			IsPause = true;
		}
		else if (Input.GetKey(KeyCode.Escape) && IsPause == true)
		{ 
			Resume();
			IsPause = false;
		}
		if (IsPause == true)
		{
			Pause();
		}
		else if (IsPause == false) 
		{
			Resume();
		}
	
	}

	void Pause() 
	{
		Application.targetFrameRate = -1;
		PauseCanvas.SetActive(true);
	}

	void Resume() 
	{
		Application.targetFrameRate = 0;
		PauseCanvas.SetActive(false);
	}
}
