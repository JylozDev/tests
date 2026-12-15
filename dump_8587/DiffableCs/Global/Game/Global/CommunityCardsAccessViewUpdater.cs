namespace Game.Global;

public class CommunityCardsAccessViewUpdater : IUpdater
{
	private readonly List<CommunityCard> _cards; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x20

	public CommunityCardsAccessViewUpdater(List<CommunityCard> cards, IReadOnlyList<CommunityCardViews> upcomingCards, GlobalModel globalModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel) { }

	private static void SetState(CommunityCardViews views, CommunityAccessState accessState, RequirementState requirementState, bool isSelectable, AntiCheatCommonClientSystemConfig systemConfig) { }

	public override void Update() { }

}

