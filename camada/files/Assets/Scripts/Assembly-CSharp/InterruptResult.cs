public class InterruptResult
{
	public bool isInterrupted;

	public bool isCausedByDamage;

	public InterruptResult(bool isInterrupted = true, bool isCausedByDamage = true)
	{
		this.isCausedByDamage = isCausedByDamage;
		this.isInterrupted = isInterrupted;
	}
}
