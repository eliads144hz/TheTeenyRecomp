using UnityEngine;

public class ShopFigureModel : MonoBehaviour
{
	public Renderer renderer;

	public Renderer faceRenderer;

	public GameObject figureBase;

	public GameObject figureFace;

	public Renderer baseRenderer;

	private ModChipSelectPortrait _modChipModel;

	private Character _character;

	public Character character
	{
		get
		{
			return _character;
		}
		set
		{
			if (_character != value)
			{
				if (_character != null)
				{
					_character.Updated -= HandleCharacterUpdated;
				}
				_character = value;
				if (_character != null)
				{
					_character.Updated += HandleCharacterUpdated;
				}
				HandleCharacterUpdated();
			}
		}
	}

	private void Awake()
	{
		if (baseRenderer == null && figureBase != null)
		{
			baseRenderer = figureBase.GetComponent<Renderer>();
		}
		if (faceRenderer == null && figureFace != null)
		{
			faceRenderer = figureFace.GetComponent<Renderer>();
		}
	}

	public void Init(Character newCharacter)
	{
		character = newCharacter;
	}

	private void HandleCharacterUpdated()
	{
		if (_character != null && _character.modChip != null)
		{
			if (_modChipModel == null)
			{
				_modChipModel = ObjectPool.GetObjectFromResource<ModChipSelectPortrait>("Prefabs/Shop/ModChipShop", Vector3.zero, true);
				_modChipModel.gameObject.SetLayerRecursively(LayerMask.NameToLayer("Default"));
				_modChipModel.transform.parent = base.transform;
				_modChipModel.modelContainer.localScale = new Vector3(0.755f, 0.755f, 0.57f);
				_modChipModel.transform.localPosition = new Vector3(0f, 0.05f, 0f);
				_modChipModel.transform.localRotation = Quaternion.Euler(270f, 180f, 0f);
			}
			_modChipModel.Init(_character.modChip);
		}
		else if (_modChipModel != null)
		{
			ObjectPool.PoolObject(_modChipModel.gameObject, false);
			_modChipModel = null;
		}
	}
}
