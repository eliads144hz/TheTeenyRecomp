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
			GameObject go = ObjectPool.GetObjectFromResource("Prefabs/GUI/GameLinkPopupDialog", new Vector3(3000f, 0f, 0f), true);
			instance = go.GetComponent<GameLinkPopupDialog>();
			if (instance == null)
			{
				instance = PortRebuild(go);
			}
			instance._Show(title, message, button);
		}
		else
		{
			Debug.unityLogger.Log(LogType.Log, "An instance of the popup dialog is already open, so ignoring this Show request");
		}
	}

	// Port-only: the exported prefab lost this component (missing script, no field values), so every Show threw a
	// NullReferenceException (Game Link and the Mr. Chibi reward popup). Re-add it and wire the fields by child name.
	private static GameLinkPopupDialog PortRebuild(GameObject go)
	{
		go.SetActive(false);
		GameLinkPopupDialog dialog = go.AddComponent<GameLinkPopupDialog>();
		foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
		{
			switch (t.name)
			{
			case "Tint": dialog.tint = t.GetComponent<tk2dSprite>(); break;
			case "AnimGrp": dialog.animGrp = t; break;
			case "Title": dialog.titleText = t.GetComponent<TextMeshPro>(); break;
			case "Message": dialog.messageText = t.GetComponent<TextMeshPro>(); break;
			case "OkButton": dialog.button = t.GetComponent<tk2dUIItem>(); break;
			case "Text": dialog.buttonText = t.GetComponent<TextMeshPro>(); break; // the OK button label (the only "Text")
			}
		}
		PortWiden.Cover(dialog.tint != null ? dialog.tint.transform : null); // the dim was phone-width in landscape
		go.SetActive(true);
		return dialog;
	}

	public void ResetObject()
	{
		tint.color = new Color(0f, 0f, 0f, 0.627451f);
		animGrp.localScale = Vector3.one;
	}
}
