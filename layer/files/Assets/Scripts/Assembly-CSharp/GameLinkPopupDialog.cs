using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameLinkPopupDialog : MonoBehaviour, IPoolable
{
	public tk2dSprite tint;

	public Transform animGrp;

	public TextMeshPro titleText;

	public TextMeshPro messageText;

	public TextMeshPro buttonText;

	public tk2dUIItem button;

	private static GameLinkPopupDialog instance;

	private void OnEnable()
	{
		button.OnClick += HandleOnClick;
	}

	private void OnDisable()
	{
		button.OnClick -= HandleOnClick;
	}

	private void _Show(string title, string message, string button)
	{
		titleText.text = title;
		messageText.text = message;
		buttonText.text = button;
		DOTween.ToAlpha(() => tint.color, delegate(Color x)
		{
			tint.color = x;
		}, 0f, 0.2f).SetTarget(tint).From();
		animGrp.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f).From().SetEase((Ease)27);
	}

	private void Close()
	{
		tint.DOKill(true);
		animGrp.DOKill(true);
		ObjectPool.PoolObject(instance.gameObject, false);
		instance = null;
	}

	private void HandleOnClick()
	{
		Close();
	}

	public static void Show(string title, string message, string button)
	{
		if (instance == null)
		{
			instance = ObjectPool.GetObjectFromResource<GameLinkPopupDialog>("Prefabs/GUI/GameLinkPopupDialog", new Vector3(3000f, 0f, 0f), true);
			instance._Show(title, message, button);
		}
		else
		{
			Debug.unityLogger.Log(LogType.Log, "An instance of the popup dialog is already open, so ignoring this Show request");
		}
	}

	public void ResetObject()
	{
		tint.color = new Color(0f, 0f, 0f, 0.627451f);
		animGrp.localScale = Vector3.one;
	}
}
