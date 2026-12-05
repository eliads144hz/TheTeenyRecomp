public class tk2dUISpriteAnimator : tk2dSpriteAnimator
{
	public override void LateUpdate()
	{
		UpdateAnimation(tk2dUITime.deltaTime);
	}
}
