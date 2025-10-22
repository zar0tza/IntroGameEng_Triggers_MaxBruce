using UnityEngine;

public class LightRandomizer : MonoBehaviour
{
	public MeshRenderer meshRenderer;

	void Start()
	{
		ChangeColor();
	}

	void ChangeColor()
   {
	   meshRenderer.material.color = Random.ColorHSV();

   }

}
