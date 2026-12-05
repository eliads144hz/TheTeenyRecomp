using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class AEAnimator : MonoBehaviour
{
	public class AEAnimationAssetSprites
	{
		public List<AEAbstractSprite> sprites;

		public List<AELayer> layers;
	}

	private Action<AEAnimator> AnimationComplete__BackingField;

	private Action<int> EnterFrame__BackingField;

	private Action LoopComplete__BackingField;

	public int pixelsPerMeter = 100;

	public bool playOnStart;

	public bool playFromBeginning = true;

	public bool looping;

	public bool useUnscaledTime;

	private Material _activeMaterial;

	private Material _originalMaterial;

	private Material _uniqueMaterial;

	private bool _materialHasTintColor;

	protected bool isInitialized;

	protected bool doRebuild;

	private Dictionary<string, AEAnimationAssetSprites> _aeAnimationAssetSpritesDictionary = new Dictionary<string, AEAnimationAssetSprites>();

	private List<AEAbstractSprite> _currentAnimationSprites = new List<AEAbstractSprite>();

	[SerializeField]
	private AEAnimation _animationAsset;

	[SerializeField]
	private int _currentFrame;

	[SerializeField]
	private float _currentTime;

	[SerializeField]
	private float _timeScale = 1f;

	private bool _isPlaying;

	[SerializeField]
	private Transform _spritesHolder;

	[SerializeField]
	private bool _useSpritePooling;

	[SerializeField]
	private List<AEAbstractSprite> _sprites = new List<AEAbstractSprite>();

	[SerializeField]
	private string _sortingLayerName = "Default";

	[SerializeField]
	private int _sortingOrder;

	[SerializeField]
	private Color _color = Color.white;

	private Color _tintColor = Color.clear;

	[SerializeField]
	private float _pivotX = 0.5f;

	[SerializeField]
	private float _pivotY = 0.5f;

	[SerializeField]
	private bool _isFlipped;

	private bool _useCachedSprites;

	public AEAnimation animationAsset
	{
		get
		{
			return _animationAsset;
		}
		set
		{
			if (!(value == _animationAsset))
			{
				_animationAsset = value;
				Rebuild();
			}
		}
	}

	public int currentFrame
	{
		get
		{
			return _currentFrame;
		}
	}

	public float currentTime
	{
		get
		{
			return _currentTime;
		}
	}

	public float timeScale
	{
		get
		{
			return _timeScale;
		}
		set
		{
			if (_timeScale != value)
			{
				_timeScale = value;
			}
		}
	}

	public bool isPlaying
	{
		get
		{
			return _isPlaying;
		}
	}

	public Transform spritesHolder
	{
		get
		{
			return _spritesHolder;
		}
		set
		{
			if (!(value == _spritesHolder))
			{
				_spritesHolder = value;
			}
		}
	}

	public bool useSpritePooling
	{
		get
		{
			return _useSpritePooling;
		}
		set
		{
			if (_useSpritePooling == value)
			{
				return;
			}
			_useSpritePooling = value;
			if (!value)
			{
				int numLayers = _animationAsset.composition.numLayers;
				while (_sprites.Count > numLayers)
				{
					UnityEngine.Object.DestroyImmediate(_sprites[_sprites.Count - 1].gameObject);
					_sprites.RemoveAt(_sprites.Count - 1);
				}
			}
		}
	}

	public List<AEAbstractSprite> sprites
	{
		get
		{
			return _sprites;
		}
	}

	public string sortingLayerName
	{
		get
		{
			return _sortingLayerName;
		}
		set
		{
			SetSortingLayerName(value);
		}
	}

	public int sortingOrder
	{
		get
		{
			return _sortingOrder;
		}
		set
		{
			SetSortingOrder(value);
		}
	}

	public Color color
	{
		get
		{
			return _color;
		}
		set
		{
			SetColor(value);
		}
	}

	public Color tintColor
	{
		get
		{
			return _tintColor;
		}
		set
		{
			SetTintColor(value);
		}
	}

	public float pivotX
	{
		get
		{
			return _pivotX;
		}
		set
		{
			if (_pivotX != value)
			{
				_pivotX = value;
				RefreshPivot();
			}
		}
	}

	public float pivotY
	{
		get
		{
			return _pivotY;
		}
		set
		{
			if (_pivotY != value)
			{
				_pivotY = value;
				RefreshPivot();
			}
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
				RefreshFlipped();
			}
		}
	}

	public bool useCachedSprites
	{
		get
		{
			return _useCachedSprites;
		}
		set
		{
			_useCachedSprites = value;
		}
	}

	public event Action<AEAnimator> AnimationComplete
	{
		add
		{
			AnimationComplete__BackingField = (Action<AEAnimator>)Delegate.Combine(AnimationComplete__BackingField, value);
		}
		remove
		{
			AnimationComplete__BackingField = (Action<AEAnimator>)Delegate.Remove(AnimationComplete__BackingField, value);
		}
	}

	public event Action<int> EnterFrame
	{
		add
		{
			EnterFrame__BackingField = (Action<int>)Delegate.Combine(EnterFrame__BackingField, value);
		}
		remove
		{
			EnterFrame__BackingField = (Action<int>)Delegate.Remove(EnterFrame__BackingField, value);
		}
	}

	public event Action LoopComplete
	{
		add
		{
			LoopComplete__BackingField = (Action)Delegate.Combine(LoopComplete__BackingField, value);
		}
		remove
		{
			LoopComplete__BackingField = (Action)Delegate.Remove(LoopComplete__BackingField, value);
		}
	}

	private void Start()
	{
		isInitialized = true;
		if (_sprites.Count > 0)
		{
			_sprites[0].gameObject.SetActive(true);
			_sprites[0].spriteTransform.gameObject.SetActive(true);
			_activeMaterial = (_originalMaterial = _sprites[0].spriteTransform.GetComponent<Renderer>().sharedMaterial);
			_materialHasTintColor = _activeMaterial.HasProperty("_TintColor");
			if (doRebuild)
			{
				Rebuild();
				doRebuild = false;
			}
		}
	}

	private void OnEnable()
	{
		if (playOnStart)
		{
			GoToAndPlay((!playFromBeginning) ? UnityEngine.Random.Range(0f, _animationAsset.duration) : 0f);
		}
	}

	private void OnDisable()
	{
		GoToAndStop(0);
	}

	private void Update()
	{
		if (!_isPlaying)
		{
			return;
		}
		float num = ((!useUnscaledTime) ? Time.deltaTime : Time.unscaledDeltaTime) * _timeScale;
		_currentTime += num;
		if (!looping)
		{
			if ((_currentTime > 0f || _timeScale >= 0f) && (_currentTime < _animationAsset.duration || _timeScale <= 0f))
			{
				ProcessNewFrame(Mathf.FloorToInt(_currentTime / _animationAsset.composition.frameDuration), (num > 0f) ? 1 : (-1));
				return;
			}
			if (_currentTime > 0f || _timeScale >= 0f)
			{
				ProcessNewFrame(_animationAsset.totalFrames - 1, 1);
			}
			else
			{
				ProcessNewFrame(0, -1);
			}
			Stop();
			OnAnimationComplete();
			return;
		}
		bool flag = false;
		if (_currentTime >= 0f)
		{
			if (_currentTime >= _animationAsset.duration)
			{
				_currentTime %= _animationAsset.duration;
				flag = true;
			}
		}
		else
		{
			_currentTime = _animationAsset.duration + _currentTime % _animationAsset.duration;
			flag = true;
		}
		int num2 = Mathf.FloorToInt(_currentTime / _animationAsset.composition.frameDuration);
		if (num2 >= _animationAsset.totalFrames)
		{
			num2 -= _animationAsset.totalFrames;
		}
		ProcessNewFrame(num2, (num > 0f) ? 1 : (-1));
		if (flag)
		{
			OnLoopComplete();
		}
	}

	public void Play()
	{
		if (!_isPlaying)
		{
			_isPlaying = true;
		}
	}

	public void Stop()
	{
		if (_isPlaying)
		{
			_isPlaying = false;
		}
	}

	public void Stop(bool reset)
	{
		if (reset)
		{
			GoToAndStop(0);
		}
		else
		{
			Stop();
		}
	}

	public void GoToAndPlay(int frame)
	{
		GoToAndStop(frame);
		Play();
	}

	public void GoToAndPlay(float time)
	{
		GoToAndStop(time);
		Play();
	}

	public void GoToAndStop(int frame)
	{
		if (!(_animationAsset == null))
		{
			if (frame < 0)
			{
				frame = 0;
			}
			else if (frame >= _animationAsset.totalFrames)
			{
				frame = _animationAsset.totalFrames - 1;
			}
			Stop();
			_currentFrame = frame;
			_currentTime = (float)frame * _animationAsset.composition.frameDuration;
			GoToCurrentFrameForced();
		}
	}

	public void GoToAndStop(float time)
	{
		if (!(_animationAsset == null))
		{
			Stop();
			_currentTime = time % _animationAsset.duration;
			if (_currentTime < 0f)
			{
				_currentTime += _animationAsset.duration;
			}
			_currentFrame = Mathf.FloorToInt(_currentTime / _animationAsset.composition.frameDuration);
			GoToCurrentFrameForced();
		}
	}

	public void GoToCurrentFrame()
	{
		Vector3 localScale = base.transform.localScale;
		base.transform.localScale = Vector3.one;
		if (!_useCachedSprites)
		{
			int numLayers = _animationAsset.composition.numLayers;
			for (int i = 0; i < numLayers; i++)
			{
				_sprites[i].GoToFrame(_currentFrame);
			}
		}
		else
		{
			for (int j = 0; j < _currentAnimationSprites.Count; j++)
			{
				_currentAnimationSprites[j].GoToFrame(_currentFrame);
			}
		}
		base.transform.localScale = localScale;
	}

	public void GoToCurrentFrameForced()
	{
		Vector3 localScale = base.transform.localScale;
		base.transform.localScale = Vector3.one;
		if (!_useCachedSprites)
		{
			int numLayers = _animationAsset.composition.numLayers;
			for (int i = 0; i < numLayers; i++)
			{
				_sprites[i].GoToFrameForced(_currentFrame);
			}
		}
		else
		{
			for (int j = 0; j < _currentAnimationSprites.Count; j++)
			{
				_currentAnimationSprites[j].GoToFrameForced(_currentFrame);
			}
		}
		base.transform.localScale = localScale;
	}

	public AEAbstractSprite GetSpriteByLayerIndex(int layerIndex)
	{
		int count = _sprites.Count;
		for (int i = 0; i < count; i++)
		{
			if (_sprites[i].layerIndex == layerIndex)
			{
				return _sprites[i];
			}
		}
		Debug.LogWarning("GetSpriteByLayerId  -> sprite not found, layer: " + layerIndex);
		return null;
	}

	public AEAbstractSprite GetSpriteByName(string name)
	{
		int count = _sprites.Count;
		for (int i = 0; i < count; i++)
		{
			if (_sprites[i].name.Equals(name))
			{
				return _sprites[i];
			}
		}
		return null;
	}

	public void SetSortingLayerName(string newSortingLayerName)
	{
		if (!(newSortingLayerName == _sortingLayerName))
		{
			_sortingLayerName = newSortingLayerName;
			int count = _sprites.Count;
			for (int i = 0; i < count; i++)
			{
				_sprites[i].SetSortingLayerName(newSortingLayerName);
			}
		}
	}

	public void SetSortingOrder(int newSortingOrder)
	{
		if (_sortingOrder != newSortingOrder)
		{
			_sortingOrder = newSortingOrder;
			int count = _sprites.Count;
			for (int i = 0; i < count; i++)
			{
				_sprites[i].SetSortingOrder(newSortingOrder);
			}
		}
	}

	public void SetColor(Color newColor)
	{
		if (!(newColor == _color))
		{
			_color = newColor;
			int count = _sprites.Count;
			for (int i = 0; i < count; i++)
			{
				_sprites[i].SetColor(newColor);
			}
		}
	}

	public virtual void Rebuild()
	{
		if (Application.isPlaying && !isInitialized)
		{
			doRebuild = true;
		}
		else if (_animationAsset != null)
		{
			if (!_useCachedSprites)
			{
				InitSprites();
			}
			else
			{
				InitCachedSprites();
			}
			RefreshPivot();
		}
		else if (_spritesHolder != null)
		{
			UnityEngine.Object.DestroyImmediate(_spritesHolder.gameObject);
			_spritesHolder = null;
			_sprites.Clear();
		}
	}

	public void InitCachedSprites()
	{
		if (_spritesHolder == null)
		{
			_spritesHolder = new GameObject("SpritesHolder").transform;
			_spritesHolder.parent = base.transform;
			_spritesHolder.localScale = Vector3.one;
			_spritesHolder.localPosition = Vector3.zero;
			_spritesHolder.localRotation = Quaternion.identity;
			_spritesHolder.gameObject.layer = base.gameObject.layer;
		}
		for (int i = 0; i < _sprites.Count; i++)
		{
			_sprites[i].spriteRenderer.enabled = false;
		}
		AEAnimationAssetSprites value = null;
		_aeAnimationAssetSpritesDictionary.TryGetValue(_animationAsset.name, out value);
		if (value == null)
		{
			List<AELayer> list = new List<AELayer>();
			int count = _animationAsset.composition.layers.Count;
			List<AEAbstractSprite> list2 = new List<AEAbstractSprite>();
			List<AELayer> list3 = new List<AELayer>();
			for (int j = 0; j < count; j++)
			{
				AELayer aELayer = _animationAsset.composition.layers[j];
				if (aELayer == null || aELayer.index == -1)
				{
					continue;
				}
				if (aELayer.parent != 0)
				{
					list.Add(aELayer);
				}
				AEAbstractSprite aEAbstractSprite = GetSpriteByName(aELayer.sourceNoExt);
				if (aEAbstractSprite != null && !list2.Contains(aEAbstractSprite))
				{
					aEAbstractSprite.gameObject.SetActive(true);
					aEAbstractSprite.spriteTransform.gameObject.SetActive(true);
					aEAbstractSprite.spriteRenderer.enabled = true;
				}
				else
				{
					switch (aELayer.type)
					{
					case AELayerType.FOOTAGE:
						aEAbstractSprite = CreateSprite();
						break;
					default:
						Debug.LogError("Unsupported layer type: " + aELayer.type);
						break;
					case AELayerType.COMPOSITION:
						break;
					}
					aEAbstractSprite.gameObject.layer = base.gameObject.layer;
					aEAbstractSprite.spriteTransform.gameObject.layer = base.gameObject.layer;
					aEAbstractSprite.spriteRenderer.enabled = true;
					_sprites.Add(aEAbstractSprite);
					if (aEAbstractSprite.cachedTransform.parent != _spritesHolder)
					{
						aEAbstractSprite.cachedTransform.parent = _spritesHolder;
					}
				}
				InitSprite(aEAbstractSprite, aELayer);
				aEAbstractSprite.SetColor(_color);
				aEAbstractSprite.SetSortingOrder(_sortingOrder);
				aEAbstractSprite.SetSortingLayerName(_sortingLayerName);
				list2.Add(aEAbstractSprite);
				list3.Add(aELayer);
				if (Application.isPlaying)
				{
					aEAbstractSprite.SetMaterial(_activeMaterial);
				}
			}
			value = new AEAnimationAssetSprites();
			value.sprites = list2;
			value.layers = list3;
			_aeAnimationAssetSpritesDictionary.Add(_animationAsset.name, value);
			_currentAnimationSprites = list2;
		}
		else
		{
			for (int k = 0; k < value.sprites.Count; k++)
			{
				AEAbstractSprite aEAbstractSprite2 = value.sprites[k];
				aEAbstractSprite2.gameObject.SetActive(true);
				aEAbstractSprite2.spriteTransform.gameObject.SetActive(true);
				aEAbstractSprite2.spriteRenderer.enabled = true;
				InitSprite(aEAbstractSprite2, value.layers[k], false);
			}
			_currentAnimationSprites = value.sprites;
		}
		RefreshFlipped();
		GoToAndStop(0);
	}

	public void InitSprites()
	{
		if (_spritesHolder == null)
		{
			_spritesHolder = new GameObject("SpritesHolder").transform;
			_spritesHolder.parent = base.transform;
			_spritesHolder.localScale = Vector3.one;
			_spritesHolder.localPosition = Vector3.zero;
			_spritesHolder.localRotation = Quaternion.identity;
			_spritesHolder.gameObject.layer = base.gameObject.layer;
		}
		List<AELayer> list = new List<AELayer>();
		int count = _animationAsset.composition.layers.Count;
		int num = 0;
		AEAbstractSprite aEAbstractSprite = null;
		for (int i = 0; i < count; i++)
		{
			AELayer aELayer = _animationAsset.composition.layers[i];
			if (aELayer == null || aELayer.index == -1)
			{
				continue;
			}
			if (aELayer.parent != 0)
			{
				list.Add(aELayer);
			}
			if (num < _sprites.Count)
			{
				aEAbstractSprite = _sprites[num];
				aEAbstractSprite.gameObject.SetActive(true);
				aEAbstractSprite.spriteTransform.gameObject.SetActive(true);
				aEAbstractSprite.spriteRenderer.enabled = true;
			}
			else
			{
				switch (aELayer.type)
				{
				case AELayerType.FOOTAGE:
					aEAbstractSprite = CreateSprite();
					break;
				default:
					Debug.LogError("Unsupported layer type: " + aELayer.type);
					break;
				case AELayerType.COMPOSITION:
					break;
				}
				aEAbstractSprite.gameObject.layer = base.gameObject.layer;
				aEAbstractSprite.spriteTransform.gameObject.layer = base.gameObject.layer;
				_sprites.Add(aEAbstractSprite);
			}
			if (aEAbstractSprite.cachedTransform.parent != _spritesHolder)
			{
				aEAbstractSprite.cachedTransform.parent = _spritesHolder;
			}
			InitSprite(aEAbstractSprite, aELayer);
			aEAbstractSprite.SetColor(_color);
			aEAbstractSprite.SetSortingOrder(_sortingOrder);
			aEAbstractSprite.SetSortingLayerName(_sortingLayerName);
			if (Application.isPlaying)
			{
				aEAbstractSprite.SetMaterial(_activeMaterial);
			}
			num++;
		}
		while (num < _sprites.Count)
		{
			if (!_useSpritePooling)
			{
				AEAbstractSprite aEAbstractSprite2 = _sprites[_sprites.Count - 1];
				UnityEngine.Object.DestroyImmediate(aEAbstractSprite2.gameObject);
				_sprites.Remove(aEAbstractSprite2);
			}
			else
			{
				_sprites[num].spriteRenderer.enabled = false;
				num++;
			}
		}
		if (list.Count > 0)
		{
			int count2 = list.Count;
			for (int j = 0; j < count2; j++)
			{
				GetSpriteByLayerIndex(list[j].parent).AddChild(GetSpriteByLayerIndex(list[j].index));
			}
		}
		GoToAndStop(0);
	}

	public void RefreshPivot()
	{
		if (!(_spritesHolder == null))
		{
			Vector3 zero = Vector3.zero;
			zero.x = 0f - _pivotX * (_animationAsset.composition.width / (float)pixelsPerMeter);
			zero.y = _pivotY * (_animationAsset.composition.height / (float)pixelsPerMeter);
			_spritesHolder.localPosition = zero;
		}
	}

	public void RefreshFlipped()
	{
		Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
		base.transform.localRotation = Quaternion.Euler(new Vector3(eulerAngles.x, (!_isFlipped) ? 0f : 180f, eulerAngles.z));
		if (!_useCachedSprites)
		{
			int count = _sprites.Count;
			for (int i = 0; i < count; i++)
			{
				_sprites[i].SetFlipped(_isFlipped);
			}
		}
		else
		{
			for (int j = 0; j < _currentAnimationSprites.Count; j++)
			{
				_currentAnimationSprites[j].SetFlipped(_isFlipped);
			}
		}
	}

	public void RefreshMaterial()
	{
		int count = _sprites.Count;
		for (int i = 0; i < count; i++)
		{
			_sprites[i].SetMaterial(_activeMaterial);
		}
	}

	public void SetTintColor(Color newTintColor)
	{
		if (_materialHasTintColor && !(_originalMaterial == null))
		{
			if (!newTintColor.a.Equals(0f))
			{
				if (_uniqueMaterial == null)
				{
					_uniqueMaterial = UnityEngine.Object.Instantiate(_originalMaterial);
					_tintColor = _originalMaterial.GetColor("_TintColor");
				}
				if (!newTintColor.Equals(_tintColor))
				{
					_tintColor = newTintColor;
					_uniqueMaterial.SetColor("_TintColor", newTintColor);
				}
				if (!_activeMaterial.Equals(_uniqueMaterial))
				{
					_activeMaterial = _uniqueMaterial;
					RefreshMaterial();
				}
			}
			else if (!_activeMaterial.Equals(_originalMaterial))
			{
				_activeMaterial = _originalMaterial;
				RefreshMaterial();
			}
		}
		else
		{
			Debug.LogError("This material can't be tinted", base.gameObject);
		}
	}

	public void SetAnimation(AEAnimation newAnimation, float newPivotX, float newPivotY)
	{
		if (!newAnimation.Equals(_animationAsset))
		{
			_animationAsset = newAnimation;
			_pivotX = newPivotX;
			_pivotY = newPivotY;
			Rebuild();
		}
	}

	private void ProcessNewFrame(int newFrame, int direction)
	{
		if (_currentFrame == newFrame)
		{
			return;
		}
		if (EnterFrame__BackingField != null)
		{
			do
			{
				_currentFrame += direction;
				if (_currentFrame >= _animationAsset.totalFrames)
				{
					_currentFrame = 0;
				}
				else if (_currentFrame < 0)
				{
					_currentFrame = _animationAsset.totalFrames - 1;
				}
				if (_currentFrame == newFrame)
				{
					break;
				}
				OnEnterFrame(_currentFrame);
			}
			while (_currentFrame != newFrame);
		}
		_currentFrame = newFrame;
		GoToCurrentFrameForced();
		OnEnterFrame(_currentFrame);
	}

	protected void OnAnimationComplete()
	{
		if (AnimationComplete__BackingField != null)
		{
			AnimationComplete__BackingField(this);
		}
	}

	protected void OnEnterFrame(int frame)
	{
		if (EnterFrame__BackingField != null)
		{
			EnterFrame__BackingField(frame);
		}
	}

	protected void OnLoopComplete()
	{
		if (LoopComplete__BackingField != null)
		{
			LoopComplete__BackingField();
		}
	}

	protected abstract AEAbstractSprite CreateSprite();

	protected abstract void InitSprite(AEAbstractSprite sprite, AELayer layer, bool updateSprite = true);
}
