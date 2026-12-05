using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class AEController : MonoBehaviour
{
	private Action<AEController> AnimationChanged__BackingField;

	private Action<AEClip> LoopComplete__BackingField;

	public AEAnimator animator;

	public bool playAutomatically;

	public List<AEClip> clips = new List<AEClip>();

	private Dictionary<string, AEClip> _clipDictionary;

	private List<AEClip> _clipQueue;

	[SerializeField]
	private int _nextID = -1;

	[SerializeField]
	private float _pivotX = 0.5f;

	[SerializeField]
	private float _pivotY = 0.5f;

	[SerializeField]
	private string _defaultClipName;

	private AEClip _defaultClip;

	private AEClip _currentClip;

	[SerializeField]
	private float _timeScale = 1f;

	public int nextID
	{
		get
		{
			return ++_nextID;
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
			}
		}
	}

	public string defaultClipName
	{
		get
		{
			return _defaultClipName;
		}
	}

	public AEClip defaultClip
	{
		get
		{
			if (_defaultClip == null)
			{
				_defaultClip = GetClipByName(_defaultClipName);
			}
			return _defaultClip;
		}
	}

	public AEClip currentClip
	{
		get
		{
			return _currentClip;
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

	public bool useUnscaledTime
	{
		get
		{
			return animator.useUnscaledTime;
		}
		set
		{
			animator.useUnscaledTime = value;
		}
	}

	public bool isFlipped
	{
		get
		{
			return animator.isFlipped;
		}
		set
		{
			animator.isFlipped = value;
			animator.GoToCurrentFrameForced();
		}
	}

	public event Action<AEController> AnimationChanged
	{
		add
		{
			AnimationChanged__BackingField = (Action<AEController>)Delegate.Combine(AnimationChanged__BackingField, value);
		}
		remove
		{
			AnimationChanged__BackingField = (Action<AEController>)Delegate.Remove(AnimationChanged__BackingField, value);
		}
	}

	public event Action<AEClip> LoopComplete
	{
		add
		{
			LoopComplete__BackingField = (Action<AEClip>)Delegate.Combine(LoopComplete__BackingField, value);
		}
		remove
		{
			LoopComplete__BackingField = (Action<AEClip>)Delegate.Remove(LoopComplete__BackingField, value);
		}
	}

	private void Awake()
	{
		_clipDictionary = new Dictionary<string, AEClip>();
		_clipQueue = new List<AEClip>();
		int count = clips.Count;
		for (int i = 0; i < count; i++)
		{
			_clipDictionary.Add(clips[i].name, clips[i]);
		}
		animator.AnimationComplete += HandleAnimationComplete;
		animator.LoopComplete += HandleLoopComplete;
		SetCurrentClip(defaultClip);
		OnAnimationChanged();
	}

	private void Reset()
	{
		animator = GetComponent<AEAnimator>();
		if (animator != null && animator.animationAsset != null)
		{
			AEClip aEClip = new AEClip();
			aEClip.id = nextID;
			aEClip.animation = animator.animationAsset;
			aEClip.name = "animation_" + aEClip.id;
			AddClip(aEClip);
		}
	}

	public void Play()
	{
		if (_currentClip != null)
		{
			animator.GoToAndPlay(0);
		}
	}

	public void Play(string clipName)
	{
		Play(clipName, false);
	}

	public void Play(string clipName, bool clearQueue)
	{
		if (clearQueue)
		{
			ClearClipQueue();
		}
		if (!_clipDictionary.ContainsKey(clipName))
		{
			Debug.LogError(string.Format("No clip by the name of {0} exists in this AEController", clipName));
			return;
		}
		AEClip aEClip = _clipDictionary[clipName];
		if (aEClip != _currentClip)
		{
			SetCurrentClip(aEClip);
			animator.GoToAndPlay(0);
			OnAnimationChanged();
		}
	}

	public void PlayFromFrame(string clipName, int frame, bool clearQueue = false)
	{
		if (clearQueue)
		{
			ClearClipQueue();
		}
		Play(clipName);
		animator.GoToAndPlay(frame);
	}

	public void Stop()
	{
		animator.Stop();
	}

	public void AddToQueue(string clipName)
	{
		if (_clipDictionary.ContainsKey(clipName))
		{
			_clipQueue.Add(_clipDictionary[clipName]);
		}
	}

	public void ClearClipQueue()
	{
		_clipQueue.Clear();
	}

	public void AddClip(AEClip newClip)
	{
		clips.Add(newClip);
		if (string.IsNullOrEmpty(_defaultClipName))
		{
			_defaultClipName = newClip.name;
			animator.animationAsset = newClip.animation;
		}
	}

	public void RemoveClip(AEClip clip)
	{
		if (clip == null || !clips.Contains(clip))
		{
			return;
		}
		clips.Remove(clip);
		if (clip.name.Equals(_defaultClipName) && clips.Count > 0)
		{
			SetDefaultClip(clips[0]);
		}
		else if (clips.Count == 0)
		{
			_defaultClipName = string.Empty;
			animator.Rebuild();
		}
	}

	public void RemoveClip(string clipName)
	{
		RemoveClip(GetClipByName(clipName));
	}

	public void SetClipName(AEClip clip, string newName)
	{
		if (clips.Contains(clip))
		{
			if (clip.name.Equals(_defaultClipName))
			{
				_defaultClipName = newName;
			}
			clips[clips.IndexOf(clip)].name = newName;
		}
	}

	public void SetDefaultClip(AEClip clip)
	{
		if (clips.Contains(clip) && !clip.name.Equals(_defaultClipName))
		{
			_defaultClipName = clip.name;
		}
	}

	public bool ContainsClip(string clipName)
	{
		return _clipDictionary.ContainsKey(clipName);
	}

	public AEClip GetClipByName(string clipName)
	{
		if (_clipDictionary.ContainsKey(clipName))
		{
			return _clipDictionary[clipName];
		}
		return null;
	}

	private void HandleAnimationComplete(AEAnimator animator)
	{
		CheckQueue();
	}

	private void HandleLoopComplete()
	{
		OnLoopComplete();
	}

	private void CheckQueue()
	{
		if (_clipQueue.Count > 0)
		{
			AEClip aEClip = _clipQueue[0];
			_clipQueue.RemoveAt(0);
			Play(aEClip.name);
		}
	}

	private void SetCurrentClip(AEClip clip)
	{
		if (clip != null && clips.Contains(clip) && _currentClip != clip)
		{
			_currentClip = clip;
			animator.SetAnimation(clip.animation, (!clip.useUniquePivot) ? _pivotX : clip.pivotX, (!clip.useUniquePivot) ? _pivotY : clip.pivotY);
			animator.looping = _currentClip.looping;
			animator.timeScale = _timeScale * _currentClip.timeScale;
		}
	}

	protected void OnAnimationChanged()
	{
		if (AnimationChanged__BackingField != null)
		{
			AnimationChanged__BackingField(this);
		}
	}

	protected void OnLoopComplete()
	{
		if (LoopComplete__BackingField != null)
		{
			LoopComplete__BackingField(_currentClip);
		}
	}
}
