using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameScript : MonoBehaviour {
	void Start() {
		DontDestroyOnLoad(gameObject);
	}
	void Update () {
		if (Input.GetKeyDown(KeyCode.R)) {
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}
		if (Input.GetKeyDown(KeyCode.F11 | KeyCode.F4)) {
			Screen.fullScreen = true;
		}
	}
}
