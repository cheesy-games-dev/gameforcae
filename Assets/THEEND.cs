using UnityEngine;
using System.Collections;
using System;

public class THEEND : MonoBehaviour {

	void OnTriggerEnter(Collider other) {
		if (other.tag == "Player") {
			Environment.Exit(69);
			Application.Quit();
		}
	}
}
