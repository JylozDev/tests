namespace Game.Global.Tutorial;

public class PrisonLeaveTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x18

	public PrisonLeaveTutorialUpdater(TutorialModel tutorialModel, RegionUserModel regionUserModel) { }

	public override void Update() { }

}

