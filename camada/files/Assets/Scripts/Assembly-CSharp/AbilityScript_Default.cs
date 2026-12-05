using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class AbilityScript_Default : AbilityScript
{
	private List<GameObject> addedObjects = new List<GameObject>();

	[DebuggerHidden]
	public override IEnumerator Play()
	{
		if (string.IsNullOrEmpty(_abilityData.animName))
		{
			yield return new WaitForSeconds(0.1f);
			ProcessAbility();
			yield return new WaitForSeconds(0.1f);
		}
		else
		{
			_caster.Play(_abilityData.animName, 0f);
			_casterCamera.Play(_abilityData.animName, 0f);
		}
	}

	protected override void HandleEventTriggered(AnimationEvent evt)
	{
		string[] parts = evt.stringParameter.Split(':');
		string command = parts[0];
		UnityEngine.Debug.Log("[PortBattle] abilEvent " + _abilityData.abilityName + " evt=" + evt.stringParameter); // PORTDEBUG-TEMP
		if (command == null)
		{
			return;
		}
		if (command == "hit")
		{
			ProcessAbility();
			if (parts.Length >= 2 && parts[1].Equals("shake"))
			{
				ShakeCamera(_casterCamera, evt.floatParameter);
			}
		}
		else if (command == "shake")
		{
			ShakeCamera(_casterCamera, evt.floatParameter);
		}
		else if (command == "addObject")
		{
			if (parts.Length > 1)
			{
				GameObject obj = ObjectPool.GetObjectFromResource(parts[1], _caster.model.position, true);
				if (obj != null)
				{
					obj.transform.localScale = _caster.transform.localScale;
					addedObjects.Add(obj);
				}
			}
			else if (evt.objectReferenceParameter != null)
			{
				ObjectPool.instance.AddType(evt.objectReferenceParameter as GameObject, 1);
				GameObject obj2 = ObjectPool.GetObject(evt.objectReferenceParameter.name, _caster.model.position, true);
				if (obj2 != null)
				{
					obj2.transform.localScale = _caster.transform.localScale;
					addedObjects.Add(obj2);
				}
			}
		}
		else if (command == "addObjectTo")
		{
			if (parts.Length >= 2 && evt.objectReferenceParameter != null)
			{
				ObjectPool.instance.AddType(evt.objectReferenceParameter as GameObject, 1);
				GameObject obj3 = ObjectPool.GetObject(evt.objectReferenceParameter.name, _caster.model.position, true);
				if (obj3 != null)
				{
					Transform parent = _caster.transform.Find(parts[1]);
					UnityEngine.Debug.Log(parts[1] + "     " + parent);
					obj3.transform.parent = parent;
					obj3.transform.localPosition = Vector3.zero;
					obj3.transform.localRotation = Quaternion.identity;
					obj3.transform.localScale = Vector3.one;
					addedObjects.Add(obj3);
				}
			}
		}
		else if (command == "playHit")
		{
			_target.PlayHit();
		}
		else if (command == "playSmallHit")
		{
			_target.PlaySmallHit();
		}
	}

	protected override void HandleExtrasEventTriggered(AnimationEvent evt)
	{
		string[] parts = evt.stringParameter.Split(':');
		string command = parts[0];
		if (command == null)
		{
			return;
		}
		if (command == "enable")
		{
			if (parts.Length > 1)
			{
				Transform child = _caster.extrasAnimator.transform.Find(parts[1]);
				if (child != null)
				{
					child.gameObject.SetActive(true);
				}
			}
		}
		else if (command == "disable" && parts.Length > 1)
		{
			Transform child2 = _caster.extrasAnimator.transform.Find(parts[1]);
			if (child2 != null)
			{
				child2.gameObject.SetActive(false);
			}
		}
	}

	public override void CleanUp()
	{
		base.CleanUp();
		while (addedObjects.Count > 0)
		{
			ObjectPool.PoolObject(addedObjects.Pop(), false);
		}
	}
}
