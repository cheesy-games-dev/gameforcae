using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Chase : MonoBehaviour {

	public NavMeshAgent agent;
	public Transform Player;
	void Start() {
		agent.Resume();
	}
	internal void Update () {
		agent.SetDestination(Player.position);
		transform.LookAt(Player.position);
	}

	void OnTriggerEnter(Collider other) {
		if (other.tag == "Player") {
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}
	}
}
