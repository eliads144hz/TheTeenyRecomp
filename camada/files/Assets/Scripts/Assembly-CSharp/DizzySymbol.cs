using UnityEngine;

public class DizzySymbol : MonoBehaviour, IPoolable
{
	private Camera lookAtCamera;

	private Transform followTrans;

	private Vector3 followOffset = new Vector3(0f, 1.55f, 0f);

	private BattleCharacter _battleCharacter;

	public BattleCharacter battleCharacter
	{
		get
		{
			return _battleCharacter;
		}
		set
		{
			Init(value);
		}
	}

	private void LateUpdate()
	{
		if (lookAtCamera != null)
		{
			base.transform.LookAt(lookAtCamera.transform);
		}
		if (followTrans != null)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, followTrans.position + followOffset, Time.deltaTime * 12f);
		}
	}

	public void Init(BattleCharacter battleCharacter)
	{
		if (battleCharacter == _battleCharacter)
		{
			return;
		}
		_battleCharacter = battleCharacter;
		if (battleCharacter != null)
		{
			BattleCamera battleCamera = (_battleCharacter == BattleController.instance.playerCharacter) ? BattleController.instance.playerBattleCamera : BattleController.instance.enemyBattleCamera;
			if (battleCamera != null)
			{
				lookAtCamera = battleCamera.camera;
				followTrans = _battleCharacter.tofuAnchor;
				base.transform.position = followTrans.position + followOffset;
			}
		}
	}

	public void ResetObject()
	{
		_battleCharacter = null;
	}
}
