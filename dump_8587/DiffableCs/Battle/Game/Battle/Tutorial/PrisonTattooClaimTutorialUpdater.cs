namespace Game.Battle.Tutorial;

public class PrisonTattooClaimTutorialUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly ImprisonmentAwardClaimStateModel _claimStateModel; //Field offset: 0x20
	private ImprisonmentAwardItemDescription _resolvedAwardItemDescription; //Field offset: 0x28
	private TattooDescription _resolvedTattooDescription; //Field offset: 0x30

	public PrisonTattooClaimTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, ImprisonmentAwardClaimStateModel claimStateModel) { }

	private bool IsAwardGranted(ImprisonmentAwardItemDescription awardItemDescription) { }

	public override void Update() { }

}

