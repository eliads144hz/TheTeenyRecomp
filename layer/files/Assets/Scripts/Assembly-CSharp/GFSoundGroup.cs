using System.Collections.Generic;
using UnityEngine;

public class GFSoundGroup
{
	private List<AudioSource> _sources = new List<AudioSource>();

	private float _volume = 1f;

	private bool _isMuted;

	public List<AudioSource> sources
	{
		get
		{
			return _sources;
		}
	}

	public float volume
	{
		get
		{
			if (!_isMuted)
			{
				return _volume;
			}
			return 0f;
		}
		set
		{
			if (_volume != value)
			{
				_volume = value;
			}
		}
	}

	public bool isMuted
	{
		get
		{
			return _isMuted;
		}
		set
		{
			if (_isMuted != value)
			{
				_isMuted = value;
			}
		}
	}

	public bool isAnyPlaying
	{
		get
		{
			for (int i = 0; i < _sources.Count; i++)
			{
				if (_sources[i].isPlaying)
				{
					return true;
				}
			}
			return false;
		}
	}

	public GFSoundGroup(float volume = 1f)
	{
		_sources = new List<AudioSource>();
		_volume = volume;
	}
}
