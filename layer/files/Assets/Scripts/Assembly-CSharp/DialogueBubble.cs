using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class DialogueBubble : MonoBehaviour
{
	public Animator animator;

	public tk2dSlicedSprite background;

	public TextMeshPro messageTextMesh;

	public tk2dSprite tailSprite;

	public tk2dUIItem button;

	public tk2dSprite buttonSprite;

	public tk2dSprite buttonWhiteSprite;

	public float printTextDelay = 0.03f;

	public AudioClip printTextSound;

	private bool _isFlipped;

	private float _bubbleOffsetX;

	private Vector3 _buttonPosition;

	public Bounds _textBounds;

	private string _formattedText;

	private tk2dSlicedSprite _curBackground;

	private TextMeshPro _curTextMesh;

	private CharacterName _character;

	public CharacterName character
	{
		get
		{
			return _character;
		}
		set
		{
			_character = value;
			RefreshSkin();
		}
	}

	public bool isFlipped
	{
		get
		{
			return _isFlipped;
		}
		set
		{
			if (_isFlipped != value)
			{
				_isFlipped = value;
				Refresh();
			}
		}
	}

	private void Awake()
	{
		_curBackground = background;
		_curTextMesh = messageTextMesh;
		_bubbleOffsetX = background.transform.localPosition.x;
		if (button != null)
		{
			_buttonPosition = button.transform.localPosition;
		}
	}

	private void OnEnable()
	{
		animator.enabled = true;
	}

	private void Update()
	{
		if (messageTextMesh != null)
		{
			_textBounds = messageTextMesh.bounds;
		}
	}

	public void SetText(string newText)
	{
		messageTextMesh.text = newText;
		messageTextMesh.ForceMeshUpdate();
		_textBounds = messageTextMesh.bounds;
		if (_curTextMesh == null)
		{
			_curTextMesh = messageTextMesh;
		}
		_formattedText = newText;
		Vector3 size = _textBounds.size;
		messageTextMesh.maxVisibleCharacters = 0;
		if (_curBackground == null)
		{
			_curBackground = background;
		}
		float extraHeight;
		if (Language.CurrentLanguage() == LanguageCode.JA)
		{
			float lineWidth = 0f;
			int wraps = 0;
			for (int i = 0; i < messageTextMesh.textInfo.characterCount; i++)
			{
				TMP_CharacterInfo info = messageTextMesh.textInfo.characterInfo[i];
				Vector3 topLeft = messageTextMesh.transform.TransformPoint(info.topLeft);
				Vector3 topRight = messageTextMesh.transform.TransformPoint(info.topRight);
				float width = lineWidth + Mathf.Abs(topLeft.x - topRight.x);
				float maxWidth = _textBounds.size.x;
				lineWidth = (width <= maxWidth) ? width : 0f;
				if (maxWidth < width)
				{
					wraps++;
				}
			}
			extraHeight = wraps * 20 + 30;
		}
		else
		{
			extraHeight = 30f;
		}
		Vector2 dimensions = _curBackground.dimensions;
		dimensions.x = Mathf.Max(120f, size.x + 30f);
		dimensions.y = size.y + extraHeight;
		_curBackground.dimensions = dimensions;
		Transform textTransform = _curTextMesh.transform;
		Vector3 bgPos = background.transform.localPosition;
		Vector3 bgPos2 = background.transform.localPosition;
		Vector2 bgDims = background.dimensions;
		textTransform.localPosition = new Vector3(bgPos.x, bgPos2.y + bgDims.y * 0.5f, -2f);
		messageTextMesh.rectTransform.sizeDelta = new Vector2(dimensions.x, dimensions.y);
		Refresh();
	}

	[DebuggerHidden]
	public IEnumerator Print()
	{
		char[] chars = _formattedText.ToCharArray();
		int numChars = chars.Length;
		int index = 0;
		messageTextMesh.text = _formattedText;
		messageTextMesh.maxVisibleCharacters = 0;
		GFAudioManager.instance.StopById("printText");
		GFAudioManager.instance.PlayClip(printTextSound, "printText", 1f, true, 0f, 128, GFAudioManager.SFX_GROUP, false);
		while (index < numChars)
		{
			float delay = printTextDelay;
			if (PortPointer.MouseHeld() || PortKeys.ConfirmHeldForDialogue()) // Port-only: holding Enter/Space/pad A shows the whole text, as a held tap (and owns Confirm: no "can't" sound)
			{
				messageTextMesh.text = _formattedText;
				index = numChars;
				messageTextMesh.maxVisibleCharacters = index;
				delay = 0f;
			}
			else
			{
				index++;
				messageTextMesh.maxVisibleCharacters = index;
			}
			if (index == numChars)
			{
				AudioSource source = GFAudioManager.instance.GetAudioSourceById("printText");
				if (source != null)
				{
					source.volume = 0f;
				}
			}
			yield return new WaitForSeconds(delay);
		}
		AudioSource printAudioSource = GFAudioManager.instance.GetAudioSourceById("printText");
		if (printAudioSource != null)
		{
			GFAudioManager.instance.StopById("printText");
		}
	}

	private void Refresh()
	{
		if (!_isFlipped)
		{
			_curBackground.FlipX = false;
			Vector3 pos = _curBackground.transform.localPosition;
			pos.x = -_bubbleOffsetX;
			_curBackground.transform.localPosition = pos;
			float buttonZ = _buttonPosition.z;
			Vector3 bgPos = _curBackground.transform.localPosition;
			Vector3 bgPos2 = _curBackground.transform.localPosition;
			Vector2 dims = _curBackground.dimensions;
			if (button != null)
			{
				button.transform.localPosition = new Vector3(bgPos.x + -5f, bgPos2.y + dims.y + -6f, buttonZ);
			}
			if (_curTextMesh == null)
			{
				_curTextMesh = messageTextMesh;
			}
		}
		else
		{
			_curBackground.FlipX = true;
			Vector3 pos = background.transform.localPosition;
			pos.x = -_bubbleOffsetX;
			_curBackground.transform.localPosition = pos;
			float buttonZ = _buttonPosition.z;
			Vector3 bgPos = _curBackground.transform.localPosition;
			Vector2 dims = _curBackground.dimensions;
			Vector3 bgPos2 = _curBackground.transform.localPosition;
			Vector2 dims2 = _curBackground.dimensions;
			if (button != null)
			{
				button.transform.localPosition = new Vector3(bgPos.x + dims.x + -5f, bgPos2.y + dims2.y + -6f, buttonZ);
			}
		}
	}

	private void RefreshSkin()
	{
		background.gameObject.SetActive(true);
		messageTextMesh.gameObject.SetActive(true);
		_curBackground = background;
		NPCDefinition npcDef = GameManager.instance.npcDatabase.GetNPCDefByType(_character);
		Material fontMaterial = messageTextMesh.fontMaterial;
		fontMaterial.SetColor(ShaderUtilities.ID_FaceColor, npcDef.dialogueFaceColor);
		fontMaterial.SetColor(ShaderUtilities.ID_OutlineColor, npcDef.dialogueOutlineColor);
		messageTextMesh.fontMaterial = fontMaterial;
		_curTextMesh = messageTextMesh;
		_curBackground.SetSprite(npcDef.conversationBubbleSprite);
		string tailName = npcDef.conversationBubbleSprite.Replace("TTG_gui_dialoguebox_", "TTG_gui_dialoguebox_tail_");
		int spriteId = tailSprite.Collection.GetSpriteIdByName(tailName, -1);
		if (spriteId == -1)
		{
			UnityEngine.Debug.LogError("SetSprite - Sprite not found in collection: " + tailName);
		}
		else
		{
			tailSprite.spriteId = spriteId;
		}
	}

	[DebuggerHidden]
	public IEnumerator StartMoveUp()
	{
		yield return new WaitForEndOfFrame();
		animator.enabled = true;
		animator.Play("Dialogue_P1_Bubble_Up", 0, 0f);
	}
}
