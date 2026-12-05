using UnityEngine;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class GUID : MonoBehaviour
{
	[SerializeField]
	private string guid;

	public string ID
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	public void GenerateNewGUID()
	{
	}
}
