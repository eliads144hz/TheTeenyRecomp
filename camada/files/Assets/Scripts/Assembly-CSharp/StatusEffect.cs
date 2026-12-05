using System;

public abstract class StatusEffect
{
	private Action<StatusEffect> Removed__BackingField;

	public abstract StatusEffectType type { get; }

	public abstract bool isStackable { get; }

	public abstract bool isResettable { get; }

	public abstract bool isZoomedOut { get; }

	public bool isInitialized { get; private set; }

	public bool isRemoved { get; private set; }

	public event Action<StatusEffect> Removed
	{
		add
		{
			Removed__BackingField = (Action<StatusEffect>)Delegate.Combine(Removed__BackingField, value);
		}
		remove
		{
			Removed__BackingField = (Action<StatusEffect>)Delegate.Remove(Removed__BackingField, value);
		}
	}

	public void Init()
	{
		if (!isInitialized && !isRemoved)
		{
			isInitialized = true;
			InitEffect();
		}
	}

	public void Update()
	{
		if (isInitialized)
		{
			UpdateEffect();
		}
	}

	public void Reset()
	{
		ResetEffect();
	}

	public void Remove()
	{
		if (isRemoved)
		{
			return;
		}
		if (isInitialized)
		{
			RemoveEffect();
		}
		CleanUp();
		isRemoved = true;
		if (Removed__BackingField != null)
		{
			Removed__BackingField(this);
		}
	}

	protected abstract void InitEffect();

	protected abstract void UpdateEffect();

	protected abstract void ResetEffect();

	protected abstract void RemoveEffect();

	protected abstract void CleanUp();

	protected void OnRemoved()
	{
		if (Removed__BackingField != null)
		{
			Removed__BackingField(this);
		}
	}
}
