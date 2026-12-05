using UnityEngine;

public class TossAway : MonoBehaviour
{
	public float gravity;

	public float xSpeed;

	public float ySpeed;

	public float rotationRate;

	public float killZone;

	private void Update()
	{
		Vector3 position = base.transform.position;
		float y = position.y + ySpeed * Time.deltaTime;
		base.transform.position = new Vector3(position.x + xSpeed * Time.deltaTime, y, position.z);
		Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
		base.transform.localRotation = Quaternion.Euler(new Vector3(eulerAngles.x, eulerAngles.y, eulerAngles.z + rotationRate));
		ySpeed += gravity * Time.deltaTime;
		if (y < killZone)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void Init(float gravity, float xSpeed, float ySpeed, float rotationRate, float killZone)
	{
		this.gravity = gravity;
		this.xSpeed = xSpeed;
		this.ySpeed = ySpeed;
		this.rotationRate = rotationRate;
		this.killZone = killZone;
	}
}
