using UnityEngine;
using System.Collections;

public class DelayedSnapshot : MonoBehaviour {

	public KeyCode tecla=KeyCode.None;
	public int segundos=10;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		if (tecla != KeyCode.None && Input.GetKeyDown (tecla)) {
			StartCoroutine(WaitAndShoot());
		}
	}

	IEnumerator WaitAndShoot()
	{
		yield return new WaitForSeconds(segundos);
		Application.CaptureScreenshot ("capture.jpg");
	}
}
