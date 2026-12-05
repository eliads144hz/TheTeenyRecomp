using System.Collections;
using System.Diagnostics;

public class Tutorial_TitanTower_ModChip : TutorialBase
{
	public TitanTowerController titanTowerController;

	private CharacterSelect characterSelect;

	private CharacterView characterView;

	private ModChipScreen modChipScreen;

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
