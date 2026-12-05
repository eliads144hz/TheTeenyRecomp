using TMPro;
using UnityEngine;

// Port-only: method bodies translated from decompiled-clean (export left them empty).
public class NewFigureIndicator : MonoBehaviour
{
	public TextMeshPro numberText;

	private MeshRenderer meshRenderer;

	private Player player;

	private void Awake()
	{
		meshRenderer = GetComponent<MeshRenderer>();
		player = Player.instance;
	}

	private void OnEnable()
	{
		player.CharacterCollectionChanged += UpdateNewFiguresAmount;
		UpdateNewFiguresAmount();
	}

	private void OnDisable()
	{
		player.CharacterCollectionChanged -= UpdateNewFiguresAmount;
	}

	private void UpdateNewFiguresAmount()
	{
		if (numberText != null)
		{
			int total = player.totalNewCharacters;
			if (total < 1)
			{
				meshRenderer.enabled = false;
				numberText.gameObject.SetActive(false);
			}
			else
			{
				meshRenderer.enabled = true;
				numberText.gameObject.SetActive(true);
				numberText.text = total.ToString();
			}
		}
	}
}
