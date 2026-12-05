using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PortraitSwitcher : MonoBehaviour
{
	private Action<Character> CharacterChanged__BackingField;

	private Action SelectModeEntered__BackingField;

	private Action SelectModeExited__BackingField;

	private Action DragModeEntered__BackingField;

	private Action DragModeExited__BackingField;

	private Action Enabled__BackingField;

	private Action Disabled__BackingField;

	public tk2dUIItem uiItem;

	public BoxCollider2D boxCollider2D;

	public List<Portrait> portraits;

	public float minDistance;

	public bool scrollWithX;

	public float scrollFactor = 1f;

	public Vector3 positionOffset;

	public bool usePositionBounds;

	public Rect positionBounds = new Rect(-200f, 200f, 400f, 400f);

	public float scaleFactor = 0.01f;

	public float minScale = 0.01f;

	public float maxScale = 2f;

	public float maxSpacing = 20f;

	public Ease onUpEase = Ease.OutElastic;

	public float onUpDuration = 1f;

	public float selectModeActivateDuration = 0.25f;

	public SimpleFaderTk2d blackFade;

	private Camera guiCamera;

	private Vector3 origin;

	private bool isDown;

	private bool isDragging;

	private bool isSelectMode;

	private Vector3 downMousePosition;

	private Vector3 curMousePosition;

	private Vector3 prevMousePosition;

	private bool isDirty;

	private List<Portrait> portraitPool;

	private Vector3 backLimit;

	private Vector3 frontLimit;

	private Vector3 modVector;

	private Tweener offsetTween;

	private Sequence selectModeSequence;

	private Tweener portraitTween;

	private Portrait possibleSelection;

	private float swipeCounter;

	private bool didSwipeOccur;

	private int nextIndex;

	private int currentlyViewedIndex = -1;

	private Character _selectedCharacter;

	private Portrait _selectedPortrait;

	private List<Character> _characters;

	private float _offsetRatio;

	private bool _isEnabled = true;

	public Character selectedCharacter
	{
		get
		{
			return _selectedCharacter;
		}
	}

	public Portrait selectedPortrait
	{
		get
		{
			return _selectedPortrait;
		}
	}

	public List<Character> characters
	{
		get
		{
			return _characters;
		}
		set
		{
			Init(value);
		}
	}

	public Vector3 PositionOffset
	{
		get
		{
			return positionOffset;
		}
		set
		{
			if (!(value == positionOffset))
			{
				positionOffset = value;
				backLimit = value * _characters.Count;
				frontLimit = positionOffset * -1f;
				modVector = positionOffset * portraits.Count;
				isDirty = true;
			}
		}
	}

	public Rect PositionBounds
	{
		get
		{
			return positionBounds;
		}
		set
		{
			if (!(value == positionBounds))
			{
				positionBounds = value;
				isDirty = true;
			}
		}
	}

	public float MinScale
	{
		get
		{
			return minScale;
		}
		set
		{
			if (minScale != value)
			{
				minScale = value;
				isDirty = true;
			}
		}
	}

	public float MaxSpacing
	{
		get
		{
			return maxSpacing;
		}
		set
		{
			if (maxSpacing != value)
			{
				maxSpacing = value;
				isDirty = true;
			}
		}
	}

	public float offsetRatio
	{
		get
		{
			return _offsetRatio;
		}
		set
		{
			if (_offsetRatio != value)
			{
				float num = value % 1f;
				_offsetRatio = (0f <= num) ? num : (num + 1f);
				isDirty = true;
			}
		}
	}

	public bool IsSelectMode
	{
		get
		{
			return isSelectMode;
		}
	}

	public bool isEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled == value)
			{
				return;
			}
			if (_isEnabled && isDown)
			{
				isSelectMode = true;
				HandleOnRelease();
			}
			_isEnabled = value;
			for (int i = 0; i < portraits.Count; i++)
			{
				portraits[i].portraitColor = _isEnabled ? Color.white : new Color(0.627451f, 0.627451f, 0.627451f);
			}
			Action action = _isEnabled ? Enabled__BackingField : Disabled__BackingField;
			if (action != null)
			{
				action();
			}
		}
	}

	public event Action<Character> CharacterChanged
	{
		add
		{
			CharacterChanged__BackingField = (Action<Character>)Delegate.Combine(CharacterChanged__BackingField, value);
		}
		remove
		{
			CharacterChanged__BackingField = (Action<Character>)Delegate.Remove(CharacterChanged__BackingField, value);
		}
	}

	public event Action SelectModeEntered
	{
		add
		{
			SelectModeEntered__BackingField = (Action)Delegate.Combine(SelectModeEntered__BackingField, value);
		}
		remove
		{
			SelectModeEntered__BackingField = (Action)Delegate.Remove(SelectModeEntered__BackingField, value);
		}
	}

	public event Action SelectModeExited
	{
		add
		{
			SelectModeExited__BackingField = (Action)Delegate.Combine(SelectModeExited__BackingField, value);
		}
		remove
		{
			SelectModeExited__BackingField = (Action)Delegate.Remove(SelectModeExited__BackingField, value);
		}
	}

	public event Action DragModeEntered
	{
		add
		{
			DragModeEntered__BackingField = (Action)Delegate.Combine(DragModeEntered__BackingField, value);
		}
		remove
		{
			DragModeEntered__BackingField = (Action)Delegate.Remove(DragModeEntered__BackingField, value);
		}
	}

	public event Action DragModeExited
	{
		add
		{
			DragModeExited__BackingField = (Action)Delegate.Combine(DragModeExited__BackingField, value);
		}
		remove
		{
			DragModeExited__BackingField = (Action)Delegate.Remove(DragModeExited__BackingField, value);
		}
	}

	public event Action Enabled
	{
		add
		{
			Enabled__BackingField = (Action)Delegate.Combine(Enabled__BackingField, value);
		}
		remove
		{
			Enabled__BackingField = (Action)Delegate.Remove(Enabled__BackingField, value);
		}
	}

	public event Action Disabled
	{
		add
		{
			Disabled__BackingField = (Action)Delegate.Combine(Disabled__BackingField, value);
		}
		remove
		{
			Disabled__BackingField = (Action)Delegate.Remove(Disabled__BackingField, value);
		}
	}

	private void Awake()
	{
		if (uiItem == null)
		{
			uiItem = GetComponent<tk2dUIItem>();
		}
		if (blackFade == null)
		{
			blackFade = GameObject.Find("BlackFade").GetComponent<SimpleFaderTk2d>();
		}
		origin = base.transform.localPosition;
		portraitPool = new List<Portrait>();
		while (portraits.Count > 0)
		{
			Portrait portrait = portraits.Pop();
			portrait.gameObject.SetActive(false);
			portraitPool.Add(portrait);
		}
		guiCamera = GameObject.FindGameObjectWithTag("GUICamera").GetComponent<Camera>();
	}

	private void OnEnable()
	{
		uiItem.OnDownUIItem += HandleOnDown;
		uiItem.OnRelease += HandleOnRelease;
	}

	private void OnDisable()
	{
		uiItem.OnDownUIItem -= HandleOnDown;
		uiItem.OnRelease -= HandleOnRelease;
	}

	private void Update()
	{
		if (isDown)
		{
			if (swipeCounter <= 0f)
			{
				curMousePosition = guiCamera.ScreenToWorldPoint(PortPointer.MousePos());
				prevMousePosition = curMousePosition;
			}
			else
			{
				swipeCounter -= Time.unscaledDeltaTime;
			}
		}
	}

	private void LateUpdate()
	{
		if (isDirty)
		{
			UpdatePositions();
			isDirty = false;
		}
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void Reset()
	{
		uiItem = GetComponent<tk2dUIItem>();
	}

	public void NextPortrait(bool reverse = false)
	{
		int num = portraits.IndexOf(_selectedPortrait);
		if (reverse)
		{
			num--;
			if (num < 0)
			{
				num = portraits.Count - 1;
			}
		}
		else
		{
			num++;
			if (num >= portraits.Count)
			{
				num = 0;
			}
		}
		SelectIndex(num);
	}

	public void Init(List<Character> newCharacters)
	{
		if (_characters == newCharacters)
		{
			return;
		}
		_characters = newCharacters;
		backLimit = positionOffset * newCharacters.Count;
		frontLimit = positionOffset * -1f;
		int count = _characters.Count;
		for (int i = 0; i < count * 2; i++)
		{
			Portrait portrait = portraitPool.Pop();
			portrait.Init(_characters[i % _characters.Count]);
			portrait.gameObject.SetActive(true);
			portraits.Add(portrait);
		}
		modVector = positionOffset * portraits.Count;
		_selectedCharacter = portraits[0].character;
		_selectedPortrait = portraits[0];
		_offsetRatio = 0f;
		isDirty = true;
	}

	public void SelectCharacter(Character character, bool forceEventCall = false)
	{
		Portrait portrait = null;
		for (int i = 0; i < portraits.Count; i++)
		{
			if (portraits[i].character == character)
			{
				if (portrait == null)
				{
					portrait = portraits[i];
				}
				else if (Mathf.Abs(portraits[i].transform.localPosition.y) < Mathf.Abs(portrait.transform.localPosition.y))
				{
					portrait = portraits[i];
				}
			}
		}
		if (!(portrait != null))
		{
			return;
		}
		if (_selectedCharacter != character || forceEventCall)
		{
			_selectedCharacter = character;
			OnCharacterChanged(character);
		}
		_selectedPortrait = portrait;
		TweenOffsetTo(portraits.IndexOf(portrait));
	}

	public void RefreshClassBonusIcons(CharacterClass opposingClass)
	{
		for (int i = 0; i < portraits.Count; i++)
		{
			portraits[i].RefreshClassBonusIcon(opposingClass);
		}
	}

	private void SelectIndex(int index)
	{
		if (index < 0 || index >= portraits.Count)
		{
			return;
		}
		Portrait portrait = portraits[index];
		if (_selectedCharacter != portrait.character)
		{
			_selectedCharacter = portrait.character;
			OnCharacterChanged(portrait.character);
		}
		_selectedPortrait = portrait;
		TweenOffsetTo(index);
	}

	// Inlined in SelectCharacter, SelectIndex and NextPortrait in the binary: tween offsetRatio to the index along the shortest wrap.
	private void TweenOffsetTo(int index)
	{
		if (offsetTween != null)
		{
			offsetTween.Kill();
			offsetTween = null;
		}
		float num = 1f - (float)index * positionOffset.y / modVector.y;
		float num2 = (Mathf.Abs(num - _offsetRatio) <= Mathf.Abs(num + 1f - _offsetRatio)) ? num : (num + 1f);
		float endValue = (Mathf.Abs(num2 - _offsetRatio) <= Mathf.Abs(num - 1f - _offsetRatio)) ? num2 : (num - 1f);
		offsetTween = DOTween.To(() => offsetRatio, delegate(float x)
		{
			offsetRatio = x;
		}, endValue, onUpDuration).SetEase(onUpEase).SetUpdate(true).OnComplete(OnOffsetTweenComplete);
	}

	private void UpdatePositions()
	{
		Vector3 vector = modVector * _offsetRatio;
		int count = portraits.Count;
		for (int i = 0; i < count; i++)
		{
			Portrait portrait = portraits[i];
			Vector3 vector2 = vector;
			float y = positionOffset.y;
			if ((y < 0f && -y < vector.y) || (0f < y && vector.y < -y))
			{
				vector2 = vector + positionOffset * portraits.Count;
			}
			else if ((y < 0f && vector.y < (positionOffset * (portraits.Count - 1)).y) || (0f < y && (positionOffset * (portraits.Count - 1)).y < vector.y))
			{
				vector2 = vector + -positionOffset * portraits.Count;
			}
			portrait.transform.localPosition = vector2;
			portrait.unboundedPosition = vector2;
			UpdatePortraitScale(portrait);
			if (usePositionBounds)
			{
				Vector3 bottomLeft = portrait.BottomLeft;
				Vector3 topRight = portrait.TopRight;
				if (bottomLeft.x < positionBounds.xMin)
				{
					vector2.x += positionBounds.xMin - bottomLeft.x;
				}
				else if (positionBounds.xMax < topRight.x)
				{
					vector2.x += positionBounds.xMax - topRight.x;
				}
				if (bottomLeft.y < positionBounds.y - positionBounds.height)
				{
					vector2.y += positionBounds.y - positionBounds.height - bottomLeft.y;
				}
				else if (positionBounds.y < topRight.y)
				{
					vector2.y += positionBounds.y - topRight.y;
				}
				portrait.transform.localPosition = vector2;
				if (i > 0)
				{
					float num = portrait.BottomLeft.y - portraits[i - 1].TopRight.y;
					if (maxSpacing < num)
					{
						vector2.y += maxSpacing - num;
					}
					portrait.transform.localPosition = vector2;
				}
				UpdatePortraitScale(portrait);
				if (i == count - 1)
				{
					Portrait portrait2 = portraits[0];
					Vector3 localPosition = portrait2.transform.localPosition;
					float num2 = portrait2.BottomLeft.y - portrait.TopRight.y;
					if (maxSpacing < num2)
					{
						localPosition.y += maxSpacing - num2;
					}
					portrait2.transform.localPosition = localPosition;
					UpdatePortraitScale(portrait2);
					UpdatePortraitAlpha(portrait2);
				}
			}
			UpdatePortraitAlpha(portrait);
			vector += positionOffset;
		}
	}

	private void UpdatePortraitScale(Portrait portrait)
	{
		Vector3 localScale = portrait.transform.localScale;
		float num = Mathf.Clamp(1f - portrait.transform.localPosition.y * scaleFactor, minScale, maxScale);
		portrait.transform.localScale = new Vector3(num, num, localScale.z);
	}

	private void UpdatePortraitAlpha(Portrait portrait)
	{
		float y = positionOffset.y;
		float y2 = portrait.unboundedPosition.y;
		float alpha = 1f;
		if ((y < 0f && 0f < y2) || (0f < y && y2 < 0f))
		{
			alpha = 1f - Mathf.Abs(y2 / frontLimit.y);
		}
		else if ((y < 0f && y2 < backLimit.y - y) || (0f < y && backLimit.y - y < y2))
		{
			float num = backLimit.y - y;
			alpha = 1f - Mathf.Abs((y2 - num) / (backLimit.y - num));
		}
		portrait.alpha = alpha;
	}

	private void HandleOnDown(tk2dUIItem uiItem)
	{
		Debug.Log("[PortSwap] down " + name + " enabled=" + _isEnabled + " count=" + _characters.Count + " select=" + isSelectMode); // PORTDEBUG-TEMP
		if (!_isEnabled || _characters.Count == 1)
		{
			return;
		}
		if (!isSelectMode && uiItem == this.uiItem)
		{
			DOTween.To(() => _selectedPortrait.contentHolder.localScale, delegate(Vector3 x)
			{
				_selectedPortrait.contentHolder.localScale = x;
			}, new Vector3(1.25f, 1.25f, 1f), 0.05f).SetEase(Ease.OutSine).SetUpdate(true);
			swipeCounter = 0.2f;
		}
		isDown = true;
		downMousePosition = PortPointer.MousePos();
		prevMousePosition = guiCamera.ScreenToWorldPoint(PortPointer.MousePos());
		curMousePosition = prevMousePosition;
		Vector3 localPosition = base.transform.localPosition;
		base.transform.localPosition = new Vector3(localPosition.x, localPosition.y, blackFade.transform.localPosition.z + -100f);
		blackFade.FadeTo(0.5f, selectModeActivateDuration, null);
		Time.timeScale = 0f;
		possibleSelection = uiItem.GetComponent<Portrait>();
	}

	// shortcut: the binary reads one Vector2 y component of the SwipeResult through an unnamed getter; direction2D.y is assumed. Nothing subscribes this handler in the binary.
	private void HandleSwipeOccurred(SwipeResult result)
	{
		nextIndex = portraits.IndexOf(_selectedPortrait);
		float y = result.direction2D.y;
		if ((0f < y && 0f < positionOffset.y) || (y <= 0f && positionOffset.y <= 0f))
		{
			nextIndex--;
			if (nextIndex < 0)
			{
				nextIndex = portraits.Count - 1;
			}
		}
		else
		{
			nextIndex++;
			if (nextIndex >= portraits.Count)
			{
				nextIndex = 0;
			}
		}
		didSwipeOccur = true;
	}

	private void HandleOnRelease()
	{
		Debug.Log("[PortSwap] release " + name + " enabled=" + _isEnabled + " isDown=" + isDown + " swipe=" + didSwipeOccur + " select=" + isSelectMode + " drag=" + isDragging); // PORTDEBUG-TEMP
		if (!_isEnabled || _characters.Count == 1 || !isDown)
		{
			return;
		}
		isDown = false;
		Portrait prevSelectedPortrait = _selectedPortrait;
		string path;
		if (!didSwipeOccur)
		{
			if (!isSelectMode && !isDragging)
			{
				if (selectModeSequence != null)
				{
					selectModeSequence.Kill();
				}
				selectModeSequence = DOTween.Sequence().SetEase(Ease.InOutSine).SetUpdate(true).OnComplete(OnSelectModeSequenceComplete);
				selectModeSequence.Append(DOTween.To(() => PositionOffset, delegate(Vector3 x)
				{
					PositionOffset = x;
				}, new Vector3(-4f, 66f, 5f), selectModeActivateDuration));
				selectModeSequence.Insert(0f, DOTween.To(() => PositionBounds, delegate(Rect x)
				{
					PositionBounds = x;
				}, new Rect(-28f, 300f, 400f, 400f), selectModeActivateDuration));
				selectModeSequence.Insert(0f, DOTween.To(() => MinScale, delegate(float x)
				{
					MinScale = x;
				}, 0.809f, selectModeActivateDuration));
				selectModeSequence.Play();
				isSelectMode = true;
				blackFade.uiItem.OnClick += HandleOnRelease;
				for (int i = 0; i < portraits.Count; i++)
				{
					portraits[i].uiItemCollider.enabled = true;
					portraits[i].uiItem.OnDownUIItem += HandleOnDown;
					portraits[i].uiItem.OnRelease += HandleOnRelease;
				}
				if (SelectModeEntered__BackingField != null)
				{
					SelectModeEntered__BackingField();
				}
				path = "Audio/SFX/sfx_gui_characterselector_open";
			}
			else
			{
				isDragging = false;
				if (possibleSelection == null)
				{
					Character character = portraits[GetClosestPortraitIndex()].character;
					if (character.isDead || character.isKnockedOut)
					{
						character = _selectedCharacter;
					}
					SelectCharacter(character, false);
				}
				else
				{
					if (possibleSelection.character.isDead || possibleSelection.character.isKnockedOut)
					{
						SelectCharacter(_selectedCharacter, false);
					}
					else
					{
						SelectIndex(portraits.IndexOf(possibleSelection));
					}
					possibleSelection = null;
				}
				blackFade.FadeTo(0f, selectModeActivateDuration, delegate
				{
					base.transform.localPosition = origin;
				});
				if (selectModeSequence != null)
				{
					selectModeSequence.Kill();
				}
				selectModeSequence = DOTween.Sequence().SetEase(Ease.InOutSine).SetUpdate(true).OnComplete(OnSelectModeSequenceComplete);
				selectModeSequence.Append(DOTween.To(() => PositionOffset, delegate(Vector3 x)
				{
					PositionOffset = x;
				}, new Vector3(-12f, 36f, 5f), selectModeActivateDuration));
				selectModeSequence.Insert(0f, DOTween.To(() => PositionBounds, delegate(Rect x)
				{
					PositionBounds = x;
				}, new Rect(-54f, 300f, 400f, 400f), selectModeActivateDuration));
				selectModeSequence.Insert(0f, DOTween.To(() => MinScale, delegate(float x)
				{
					MinScale = x;
				}, 0.6f, selectModeActivateDuration));
				selectModeSequence.Play();
				if (isSelectMode && SelectModeExited__BackingField != null)
				{
					SelectModeExited__BackingField();
				}
				isSelectMode = false;
				blackFade.uiItem.OnClick -= HandleOnRelease;
				for (int j = 0; j < portraits.Count; j++)
				{
					portraits[j].uiItemCollider.enabled = false;
					portraits[j].uiItem.OnDownUIItem -= HandleOnDown;
					portraits[j].uiItem.OnRelease -= HandleOnRelease;
				}
				if (DragModeExited__BackingField != null)
				{
					DragModeExited__BackingField();
				}
				Time.timeScale = 1f;
				path = "Audio/SFX/sfx_gui_characterselector_switchchars";
			}
		}
		else
		{
			didSwipeOccur = false;
			Character character2 = portraits[nextIndex].character;
			if (character2.isDead || character2.isKnockedOut)
			{
				SelectCharacter(_selectedCharacter, false);
			}
			else
			{
				SelectIndex(nextIndex);
			}
			blackFade.FadeTo(0f, selectModeActivateDuration, delegate
			{
				base.transform.localPosition = origin;
			});
			Time.timeScale = 1f;
			path = "Audio/SFX/sfx_gui_characterselector_switchchars";
		}
		GFAudioManager.instance.PlayClipFromResources(path, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		DOTween.To(() => prevSelectedPortrait.contentHolder.localScale, delegate(Vector3 x)
		{
			prevSelectedPortrait.contentHolder.localScale = x;
		}, Vector3.one, 0.05f).SetEase(Ease.OutSine).SetUpdate(true);
		DOTween.To(() => _selectedPortrait.contentHolder.localScale, delegate(Vector3 x)
		{
			_selectedPortrait.contentHolder.localScale = x;
		}, Vector3.one, 0.05f).SetEase(Ease.OutSine).SetUpdate(true);
	}

	private int GetClosestPortraitIndex()
	{
		int num = Mathf.FloorToInt((modVector.y * _offsetRatio + positionOffset.y * -0.5f) / (0f - positionOffset.y));
		while (num < 0)
		{
			num += portraits.Count;
		}
		while (num >= portraits.Count)
		{
			num -= portraits.Count;
		}
		return num;
	}

	private void OnOffsetTweenComplete()
	{
		offsetTween = null;
	}

	private void OnSelectModeSequenceComplete()
	{
		selectModeSequence = null;
	}

	private void OnPortraitTweenComplete()
	{
		portraitTween = null;
	}

	protected void OnCharacterChanged(Character character)
	{
		if (CharacterChanged__BackingField != null)
		{
			CharacterChanged__BackingField(character);
		}
	}

	protected void OnEnabled()
	{
		if (Enabled__BackingField != null)
		{
			Enabled__BackingField();
		}
	}

	protected void OnDisabled()
	{
		if (Disabled__BackingField != null)
		{
			Disabled__BackingField();
		}
	}
}
