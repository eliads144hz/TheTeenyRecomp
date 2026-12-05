using UnityEngine;

public class ModChipSelectPortrait : MonoBehaviour, IPoolable
{
	public Animator animator;

	public tk2dUIItem uiItem;

	public Collider2D uiItemCollider;

	public Renderer bodyRenderer;

	public Renderer faceRenderer;

	public Transform modelContainer;

	private ModChipDefinition _modChip;

	public ModChipDefinition modChip
	{
		get
		{
			return _modChip;
		}
		set
		{
			if (!(value == _modChip))
			{
				_modChip = value;
				Refresh();
			}
		}
	}

	public void Init(ModChipDefinition modChip)
	{
		this.modChip = modChip;
	}

	private void Refresh()
	{
		if (!(_modChip == null))
		{
			bodyRenderer.material.SetTextureOffset("_MainTex", new Vector2(0f, (_modChip.quality == ModChipQuality.Common) ? 0f : ((_modChip.quality == ModChipQuality.Legendary) ? 0.33f : 0.66f)));
			faceRenderer.material.SetTextureOffset("_MainTex", new Vector2((float)_modChip.iconColumn / 6f, 1f - (float)_modChip.iconRow / 6f));
		}
	}

	public void ResetObject()
	{
		base.gameObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
		uiItemCollider.enabled = true;
	}
}
