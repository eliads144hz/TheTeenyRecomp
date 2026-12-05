using System.Collections;
using System.Diagnostics;

public class Tutorial_City_EnhancementUnlocked : TutorialBase
{
	public CityController cityController;

	public TitleScreenController titleScreenController;

	private bool isTitleScreenClosed;

	protected override bool CanRunTutorial()
	{
		return false;
	}

	[DebuggerHidden]
	protected override IEnumerator RunTutorial()
	{
		return null;
	}

	private void HandleTitleScreenClosed()
	{
	}
}
