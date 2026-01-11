using UnityEngine;

public class TEXTURESCROLL : MonoBehaviour {
	Vector2 scrollPos;
	public float speed;
	Renderer rednerer;
	internal void Start() {
		rednerer = GetComponent<Renderer>();
		scrollPos = new Vector2();
		if(speed <= 0) speed = 1;
	}

	internal void Update () {
		scrollPos.x += speed * Time.deltaTime;
        scrollPos.y += speed * Time.deltaTime;

        rednerer.sharedMaterial.mainTextureOffset = scrollPos;

		if (scrollPos.magnitude > 1) {
			scrollPos = Vector2.zero;
		}
	}
}
