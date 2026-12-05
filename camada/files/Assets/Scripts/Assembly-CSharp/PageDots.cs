using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(tk2dUIToggleButtonGroup))]
[DisallowMultipleComponent]
public class PageDots : MonoBehaviour
{
	public tk2dUIToggleButtonGroup toggleGroup;

	public GameObject dotPrefab;

	public float spacing;

	public int initialPoolCount;

	private List<tk2dUIToggleButton> dotPool = new List<tk2dUIToggleButton>();

	private List<tk2dUIToggleButton> activeDots = new List<tk2dUIToggleButton>();

	private int _numDots;

	public int numDots
	{
		get
		{
			return _numDots;
		}
		set
		{
			if (_numDots != value)
			{
				_numDots = value;
				Rebuild();
			}
		}
	}

	private void Awake()
	{
		if (toggleGroup == null)
		{
			toggleGroup = GetComponent<tk2dUIToggleButtonGroup>();
		}
		for (int i = 0; i < initialPoolCount; i++)
		{
			tk2dUIToggleButton dot = Object.Instantiate(dotPrefab).GetComponent<tk2dUIToggleButton>();
			dot.transform.parent = base.transform;
			dot.transform.localPosition = Vector3.zero;
			dot.gameObject.SetLayerRecursively(base.gameObject.layer);
			dot.gameObject.SetActive(false);
			dotPool.Add(dot);
		}
	}

	private void Reset()
	{
		toggleGroup = GetComponent<tk2dUIToggleButtonGroup>();
	}

	private void Rebuild()
	{
		float num = spacing * (float)(_numDots - 1) * -0.5f;
		for (int i = 0; i < _numDots; i++)
		{
			if (i == activeDots.Count)
			{
				activeDots.Add(GetDot());
			}
			Vector3 localPosition = activeDots[i].transform.localPosition;
			localPosition.x = num;
			activeDots[i].transform.localPosition = localPosition;
			num += spacing;
		}
		while (activeDots.Count > _numDots)
		{
			ReturnDot(activeDots.Pop());
		}
		toggleGroup.AddNewToggleButtons(activeDots.ToArray());
	}

	private tk2dUIToggleButton GetDot()
	{
		tk2dUIToggleButton dot;
		if (dotPool.Count == 0)
		{
			dot = Object.Instantiate(dotPrefab).GetComponent<tk2dUIToggleButton>();
			dot.gameObject.SetLayerRecursively(base.gameObject.layer);
			dot.transform.parent = base.transform;
			dot.transform.localPosition = Vector3.zero;
		}
		else
		{
			dot = dotPool.Pop();
		}
		dot.gameObject.SetActive(true);
		return dot;
	}

	private void ReturnDot(tk2dUIToggleButton dot)
	{
		dot.gameObject.SetActive(false);
		dotPool.Add(dot);
	}
}
