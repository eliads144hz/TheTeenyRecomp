using System;
using UnityEngine;

public class tk2dSpriteAnimator : MonoBehaviour
{
	private enum State
	{
		Init = 0,
		Playing = 1,
		Paused = 2
	}

	[SerializeField]
	private tk2dSpriteAnimation library;

	[SerializeField]
	private int defaultClipId;

	public bool playAutomatically;

	private static State globalState;

	private tk2dSpriteAnimationClip currentClip;

	private float clipTime;

	private float clipFps = -1f;

	private int previousFrame = -1;

	public Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip> AnimationCompleted;

	public Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip, int> AnimationEventTriggered;

	private State state;

	protected tk2dBaseSprite _sprite;

	public static bool g_Paused
	{
		get
		{
			return (globalState & State.Paused) != 0;
		}
		set
		{
			globalState = value ? State.Paused : State.Init;
		}
	}

	public bool Paused
	{
		get
		{
			return (state & State.Paused) != 0;
		}
		set
		{
			if (value)
			{
				state |= State.Paused;
			}
			else
			{
				state &= ~State.Paused;
			}
		}
	}

	public tk2dSpriteAnimation Library
	{
		get
		{
			return library;
		}
		set
		{
			library = value;
		}
	}

	public int DefaultClipId
	{
		get
		{
			return defaultClipId;
		}
		set
		{
			defaultClipId = value;
		}
	}

	public tk2dSpriteAnimationClip DefaultClip
	{
		get
		{
			return GetClipById(defaultClipId);
		}
	}

	public virtual tk2dBaseSprite Sprite
	{
		get
		{
			if (_sprite == null)
			{
				_sprite = GetComponent<tk2dBaseSprite>();
				if (_sprite == null)
				{
					Debug.LogError("Sprite not found attached to tk2dSpriteAnimator.");
				}
			}
			return _sprite;
		}
	}

	public bool Playing
	{
		get
		{
			return (state & State.Playing) != 0;
		}
	}

	public tk2dSpriteAnimationClip CurrentClip
	{
		get
		{
			return currentClip;
		}
	}

	public float ClipTimeSeconds
	{
		get
		{
			return (clipFps > 0f) ? (clipTime / clipFps) : (clipTime / currentClip.fps);
		}
	}

	public float ClipFps
	{
		get
		{
			return clipFps;
		}
		set
		{
			if (currentClip != null)
			{
				clipFps = (value > 0f) ? value : currentClip.fps;
			}
		}
	}

	public static float DefaultFps
	{
		get
		{
			return 0f;
		}
	}

	public int CurrentFrame
	{
		get
		{
			switch (currentClip.wrapMode)
			{
			case tk2dSpriteAnimationClip.WrapMode.Once:
				return Mathf.Min((int)clipTime, currentClip.frames.Length);
			case tk2dSpriteAnimationClip.WrapMode.Loop:
			case tk2dSpriteAnimationClip.WrapMode.RandomLoop:
				return (int)clipTime % currentClip.frames.Length;
			case tk2dSpriteAnimationClip.WrapMode.LoopSection:
			{
				int num = (int)clipTime;
				int result = currentClip.loopStart + (num - currentClip.loopStart) % (currentClip.frames.Length - currentClip.loopStart);
				if (num >= currentClip.loopStart)
				{
					return result;
				}
				return num;
			}
			case tk2dSpriteAnimationClip.WrapMode.PingPong:
			{
				int num2 = (currentClip.frames.Length > 1) ? ((int)clipTime % (currentClip.frames.Length + currentClip.frames.Length - 2)) : 0;
				if (num2 >= currentClip.frames.Length)
				{
					num2 = 2 * currentClip.frames.Length - 2 - num2;
				}
				return num2;
			}
			case tk2dSpriteAnimationClip.WrapMode.Single:
				return 0;
			default:
				Debug.LogError("Unhandled clip wrap mode");
				return (int)clipTime % currentClip.frames.Length;
			}
		}
	}

	private void OnEnable()
	{
		if (Sprite == null)
		{
			base.enabled = false;
		}
	}

	private void Start()
	{
		if (playAutomatically)
		{
			Play(DefaultClip);
		}
	}

	public static tk2dSpriteAnimator AddComponent(GameObject go, tk2dSpriteAnimation anim, int clipId)
	{
		tk2dSpriteAnimationClip clip = anim.clips[clipId];
		tk2dSpriteAnimator animator = go.AddComponent<tk2dSpriteAnimator>();
		animator.library = anim;
		animator.SetSprite(clip.frames[0].spriteCollection, clip.frames[0].spriteId);
		return animator;
	}

	private tk2dSpriteAnimationClip GetClipByNameVerbose(string name)
	{
		if (library == null)
		{
			Debug.LogError("Library not set");
			return null;
		}
		tk2dSpriteAnimationClip clip = library.GetClipByName(name);
		if (clip == null)
		{
			Debug.LogError("Unable to find clip '" + name + "' in library");
			return null;
		}
		return clip;
	}

	public void Play()
	{
		if (currentClip == null)
		{
			currentClip = DefaultClip;
		}
		Play(currentClip);
	}

	public void Play(string name)
	{
		Play(GetClipByNameVerbose(name));
	}

	public void Play(tk2dSpriteAnimationClip clip)
	{
		Play(clip, 0f, DefaultFps);
	}

	public void PlayFromFrame(int frame)
	{
		if (currentClip == null)
		{
			currentClip = DefaultClip;
		}
		PlayFromFrame(currentClip, frame);
	}

	public void PlayFromFrame(string name, int frame)
	{
		PlayFromFrame(GetClipByNameVerbose(name), frame);
	}

	public void PlayFromFrame(tk2dSpriteAnimationClip clip, int frame)
	{
		PlayFrom(clip, ((float)frame + 0.001f) / clip.fps);
	}

	public void PlayFrom(float clipStartTime)
	{
		if (currentClip == null)
		{
			currentClip = DefaultClip;
		}
		PlayFrom(currentClip, clipStartTime);
	}

	public void PlayFrom(string name, float clipStartTime)
	{
		tk2dSpriteAnimationClip clip = library ? library.GetClipByName(name) : null;
		if (clip == null)
		{
			ClipNameError(name);
		}
		else
		{
			PlayFrom(clip, clipStartTime);
		}
	}

	public void PlayFrom(tk2dSpriteAnimationClip clip, float clipStartTime)
	{
		Play(clip, clipStartTime, DefaultFps);
	}

	public void Play(tk2dSpriteAnimationClip clip, float clipStartTime, float overrideFps)
	{
		if (clip != null)
		{
			float fps = (overrideFps > 0f) ? overrideFps : clip.fps;
			if (clipStartTime == 0f && IsPlaying(clip))
			{
				clipFps = fps;
				return;
			}
			state |= State.Playing;
			currentClip = clip;
			clipFps = fps;
			if (currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.Single || currentClip.frames == null)
			{
				WarpClipToLocalTime(currentClip, 0f);
				state &= ~State.Playing;
			}
			else if (currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.RandomFrame || currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.RandomLoop)
			{
				int rnd = UnityEngine.Random.Range(0, currentClip.frames.Length);
				WarpClipToLocalTime(currentClip, rnd);
				if (currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.RandomFrame)
				{
					previousFrame = -1;
					state &= ~State.Playing;
				}
			}
			else
			{
				float time = clipStartTime * clipFps;
				if (currentClip.wrapMode == tk2dSpriteAnimationClip.WrapMode.Once && time >= clipFps * (float)currentClip.frames.Length)
				{
					WarpClipToLocalTime(currentClip, currentClip.frames.Length - 1);
					state &= ~State.Playing;
				}
				else
				{
					WarpClipToLocalTime(currentClip, time);
					clipTime = time;
				}
			}
		}
		else
		{
			Debug.LogError("Calling clip.Play() with a null clip");
			OnAnimationCompleted();
			state &= ~State.Playing;
		}
	}

	public void Stop()
	{
		state &= ~State.Playing;
	}

	public void StopAndResetFrame()
	{
		if (currentClip != null)
		{
			SetSprite(currentClip.frames[0].spriteCollection, currentClip.frames[0].spriteId);
		}
		Stop();
	}

	public bool IsPlaying(string name)
	{
		return Playing && CurrentClip != null && CurrentClip.name == name;
	}

	public bool IsPlaying(tk2dSpriteAnimationClip clip)
	{
		return Playing && CurrentClip != null && CurrentClip == clip;
	}

	public tk2dSpriteAnimationClip GetClipById(int id)
	{
		if (library == null)
		{
			return null;
		}
		return library.GetClipById(id);
	}

	public int GetClipIdByName(string name)
	{
		return library ? library.GetClipIdByName(name) : (-1);
	}

	public tk2dSpriteAnimationClip GetClipByName(string name)
	{
		return library ? library.GetClipByName(name) : null;
	}

	public void Pause()
	{
		state |= State.Paused;
	}

	public void Resume()
	{
		state &= ~State.Paused;
	}

	public void SetFrame(int currFrame)
	{
		SetFrame(currFrame, true);
	}

	public void SetFrame(int currFrame, bool triggerEvent)
	{
		if (currentClip == null)
		{
			currentClip = DefaultClip;
		}
		if (currentClip != null)
		{
			int frame = currFrame % currentClip.frames.Length;
			SetFrameInternal(frame);
			if (triggerEvent && currentClip.frames.Length > 0 && currFrame >= 0)
			{
				ProcessEvents(frame - 1, frame, 1);
			}
		}
	}

	public void UpdateAnimation(float deltaTime)
	{
		if ((globalState | state) != State.Playing)
		{
			return;
		}
		clipTime += deltaTime * clipFps;
		int prev = previousFrame;
		switch (currentClip.wrapMode)
		{
		case tk2dSpriteAnimationClip.WrapMode.Loop:
		case tk2dSpriteAnimationClip.WrapMode.RandomLoop:
		{
			int currFrame = (int)clipTime % currentClip.frames.Length;
			SetFrameInternal(currFrame);
			if (currFrame < prev)
			{
				ProcessEvents(prev, currentClip.frames.Length - 1, 1);
				ProcessEvents(-1, currFrame, 1);
			}
			else
			{
				ProcessEvents(prev, currFrame, 1);
			}
			break;
		}
		case tk2dSpriteAnimationClip.WrapMode.LoopSection:
		{
			int currFrame = (int)clipTime;
			int looped = currentClip.loopStart + (currFrame - currentClip.loopStart) % (currentClip.frames.Length - currentClip.loopStart);
			if (currFrame >= currentClip.loopStart)
			{
				SetFrameInternal(looped);
				currFrame = looped;
				if (prev < currentClip.loopStart)
				{
					ProcessEvents(prev, currentClip.loopStart - 1, 1);
					ProcessEvents(currentClip.loopStart - 1, currFrame, 1);
				}
				else if (currFrame < prev)
				{
					ProcessEvents(prev, currentClip.frames.Length - 1, 1);
					ProcessEvents(currentClip.loopStart - 1, currFrame, 1);
				}
				else
				{
					ProcessEvents(prev, currFrame, 1);
				}
			}
			else
			{
				SetFrameInternal(currFrame);
				ProcessEvents(prev, currFrame, 1);
			}
			break;
		}
		case tk2dSpriteAnimationClip.WrapMode.PingPong:
		{
			int currFrame = (currentClip.frames.Length > 1) ? ((int)clipTime % (currentClip.frames.Length + currentClip.frames.Length - 2)) : 0;
			int dir = 1;
			if (currFrame >= currentClip.frames.Length)
			{
				currFrame = 2 * currentClip.frames.Length - 2 - currFrame;
				dir = -1;
			}
			if (currFrame < prev)
			{
				dir = -1;
			}
			SetFrameInternal(currFrame);
			ProcessEvents(prev, currFrame, dir);
			break;
		}
		case tk2dSpriteAnimationClip.WrapMode.Once:
		{
			int currFrame = (int)clipTime;
			if (currFrame >= currentClip.frames.Length)
			{
				SetFrameInternal(currentClip.frames.Length - 1);
				state &= ~State.Playing;
				ProcessEvents(prev, currentClip.frames.Length - 1, 1);
				OnAnimationCompleted();
			}
			else
			{
				SetFrameInternal(currFrame);
				ProcessEvents(prev, currFrame, 1);
			}
			break;
		}
		}
	}

	private void ClipNameError(string name)
	{
		Debug.LogError("Unable to find clip named '" + name + "' in library");
	}

	private void ClipIdError(int id)
	{
		Debug.LogError("Play - Invalid clip id '" + id.ToString() + "' in library");
	}

	private void WarpClipToLocalTime(tk2dSpriteAnimationClip clip, float time)
	{
		clipTime = time;
		int frameId = (int)clipTime % clip.frames.Length;
		tk2dSpriteAnimationFrame frame = clip.frames[frameId];
		SetSprite(frame.spriteCollection, frame.spriteId);
		if (frame.triggerEvent && AnimationEventTriggered != null)
		{
			AnimationEventTriggered(this, clip, frameId);
		}
		previousFrame = frameId;
	}

	private void SetFrameInternal(int currFrame)
	{
		if (previousFrame != currFrame)
		{
			SetSprite(currentClip.frames[currFrame].spriteCollection, currentClip.frames[currFrame].spriteId);
			previousFrame = currFrame;
		}
	}

	private void ProcessEvents(int start, int last, int direction)
	{
		if (start == last || AnimationEventTriggered == null || Mathf.Sign(last - start) != Mathf.Sign(direction))
		{
			return;
		}
		int realLast = last + direction;
		tk2dSpriteAnimationFrame[] frames = currentClip.frames;
		for (int frame = start + direction; frame != realLast; frame += direction)
		{
			if (frames[frame].triggerEvent && AnimationEventTriggered != null)
			{
				AnimationEventTriggered(this, currentClip, frame);
			}
		}
	}

	private void OnAnimationCompleted()
	{
		previousFrame = -1;
		if (AnimationCompleted != null)
		{
			AnimationCompleted(this, currentClip);
		}
	}

	public virtual void LateUpdate()
	{
		UpdateAnimation(Time.deltaTime);
	}

	public virtual void SetSprite(tk2dSpriteCollectionData spriteCollection, int spriteId)
	{
		Sprite.SetSprite(spriteCollection, spriteId);
	}
}
