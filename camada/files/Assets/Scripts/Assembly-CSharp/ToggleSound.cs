using UnityEngine;

[RequireComponent(typeof(tk2dUIItem))]
public class ToggleSound : MonoBehaviour
{
	public enum SoundType
	{
		Music = 0,
		SoundEffect = 1,
		VoiceOver = 2
	}

	public SoundType soundTypeToMute;

	public tk2dBaseSprite iconSprite;

	private tk2dUIItem uiItem;

	private void Start()
	{
		uiItem = GetComponentInChildren<tk2dUIItem>();
		uiItem.OnClick += ToggleMute;
	}

	private void OnEnable()
	{
		int @int = PlayerPrefs.GetInt(GetPropertyName());
		UpdateIconSprite();
		tk2dBaseSprite[] componentsInChildren = GetComponentsInChildren<tk2dBaseSprite>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = ((@int != 1) ? Color.white : new Color(0.5f, 0.5f, 0.5f));
		}
	}

	private void OnDestroy()
	{
		if (uiItem != null)
		{
			uiItem.OnClick -= ToggleMute;
		}
	}

	private void ToggleMute()
	{
		if (!(GFAudioManager.instance == null))
		{
			string propertyName = GetPropertyName();
			int @int = PlayerPrefs.GetInt(propertyName);
			PlayerPrefs.SetInt(propertyName, (@int == 0) ? 1 : 0);
			tk2dBaseSprite[] componentsInChildren = GetComponentsInChildren<tk2dBaseSprite>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].color = ((@int != 0) ? Color.white : new Color(0.5f, 0.5f, 0.5f));
			}
			GFAudioManager.instance.MuteGroup(GetSoundGroupName(), @int == 0);
		}
	}

	private string GetPropertyName()
	{
		switch (soundTypeToMute)
		{
		case SoundType.Music:
			return "Game_Music_Off";
		case SoundType.SoundEffect:
			return "Game_Sfx_Off";
		case SoundType.VoiceOver:
			return "Game_DialogueAudio_Off";
		default:
			return string.Empty;
		}
	}

	private string GetSoundGroupName()
	{
		switch (soundTypeToMute)
		{
		case SoundType.VoiceOver:
			return GFAudioManager.VOICEOVER_GROUP;
		case SoundType.SoundEffect:
			return GFAudioManager.SFX_GROUP;
		case SoundType.Music:
			return GFAudioManager.MUSIC_GROUP;
		default:
			return string.Empty;
		}
	}

	private void UpdateIconSprite()
	{
		switch (soundTypeToMute)
		{
		case SoundType.VoiceOver:
			iconSprite.SetSprite("mainmenu_muteVO");
			break;
		case SoundType.SoundEffect:
			iconSprite.SetSprite("mainmenu_muteSound");
			break;
		case SoundType.Music:
			iconSprite.SetSprite("mainmenu_muteMusic");
			break;
		}
	}
}
