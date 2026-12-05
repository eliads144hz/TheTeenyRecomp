using System.Collections;
using System.Diagnostics;

public class Tutorial_TitanTower_Enhancement : TutorialBase
{
	public TitanTowerController titanTowerController;

	private CharacterSelect characterSelect;

	private CharacterView characterView;

	private CombineScreen combineScreen;

	protected override bool CanRunTutorial()
	{
		return false;
	}

	[DebuggerHidden]
	protected override IEnumerator RunTutorial()
	{
		return null;
	}
}
