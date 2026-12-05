using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class CNCustomCinematic : MonoBehaviour
{
	public string CustomIntroMovieName;

	public string nextScene;

	public int controlMod; // FullScreenMovieControlMode only exists on mobile targets; the serialized enum value is kept as int

	public int scalingMod; // FullScreenMovieScalingMode, same reason

	public Color backgroundMovieColor;

	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}

	protected virtual void onCustomMovieEnded()
	{
	}

	public void PlayCustomMovie()
	{
	}

	[DebuggerHidden]
	private IEnumerator playCustomMovie()
	{
		return null;
	}
}
