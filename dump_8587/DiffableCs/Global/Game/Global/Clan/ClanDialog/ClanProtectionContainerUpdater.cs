namespace Game.Global.Clan.ClanDialog;

public class ClanProtectionContainerUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public ClickableItemsModel<EnumValue`1<ClanConquestObjectTypeDescription>> protectionsClickableModel; //Field offset: 0x10
		public ClickableItemsModel<EnumValue`1<SectorDescription>> protectionsSectorsClickableModel; //Field offset: 0x18
		public ClanProtectionContainerUpdater <>4__this; //Field offset: 0x20

		public <>c__DisplayClass15_0() { }

		internal void <.ctor>b__0() { }

	}

	private static readonly float _profitPeriodsPerHour; //Field offset: 0x0
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly RealmVersion _realmVersion; //Field offset: 0x18
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly ClanProtectionContainerView _view; //Field offset: 0x30
	private readonly IComponentInstantiateContent<ClanProtectionLineView> _protectionLineView; //Field offset: 0x38
	private readonly ClickableItemsModel<EnumValue`1<ClanConquestObjectTypeDescription>> _protectionsClickableModel; //Field offset: 0x40
	private readonly ClickableItemsModel<EnumValue`1<SectorDescription>> _protectionsSectorsClickableModel; //Field offset: 0x48
	private readonly ClanConquestObjectTypeViewDescriptions _clanConquestObjectTypeViewDescriptions; //Field offset: 0x50
	private readonly ClanBattleCompetitorsTeamsSizeViewDescriptions _clanBattleCompetitorsTeamsSizeViewDescriptions; //Field offset: 0x58
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x60
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "content"})]
	private readonly List<ValueTuple`2<EnumValue`1<ClanConquestObjectTypeDescription>, IDisposableContent`1<ClanProtectionLineView>>> _linesObjects; //Field offset: 0x70
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "content"})]
	private readonly List<ValueTuple`2<EnumValue`1<SectorDescription>, IDisposableContent`1<ClanProtectionLineView>>> _linesSectors; //Field offset: 0x78

	private static ClanProtectionContainerUpdater() { }

	public ClanProtectionContainerUpdater(ClanModel clanModel, ClanDialogModel dialogModel, INow now, ClanProtectionContainerView view, IComponentInstantiateContent<ClanProtectionLineView> protectionLineView, ClickableItemsModel<EnumValue`1<ClanConquestObjectTypeDescription>> protectionsClickableModel, IRegisterDisposable registerDisposable, ClickableItemsModel<EnumValue`1<SectorDescription>> protectionsSectorsClickableModel, GlobalScreenContent globalScreenContent, RealmVersion realmVersion) { }

	private bool IsBattlePhase(ClanBattleAppointmentModel appointment, long now, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig) { }

	private void Reorder() { }

	public override void Update() { }

	private void UpdateTopPanel() { }

}

