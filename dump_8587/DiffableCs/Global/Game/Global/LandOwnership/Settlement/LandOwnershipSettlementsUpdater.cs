namespace Game.Global.LandOwnership.Settlement;

public class LandOwnershipSettlementsUpdater : IUpdater
{
	private class SettlementCard
	{
		[CompilerGenerated]
		private readonly SettlementCardView <View>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly long <TaxEndTs>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <SettlementName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly LocalizedString <SectorName>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly string <TierSymbol>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly int <SettlementNumber>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly Sprite <Sprite>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private long <ShownSecondsLeft>k__BackingField; //Field offset: 0x48

		public LocalizedString SectorName
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public string SettlementName
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public int SettlementNumber
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public long ShownSecondsLeft
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public Sprite Sprite
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public long TaxEndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public string TierSymbol
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public SettlementCardView View
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public SettlementCard(SettlementCardView view, long taxEndTs, string settlementName, LocalizedString sectorName, string tierSymbol, int settlementNumber, Sprite sprite) { }

		[CompilerGenerated]
		public LocalizedString get_SectorName() { }

		[CompilerGenerated]
		public string get_SettlementName() { }

		[CompilerGenerated]
		public int get_SettlementNumber() { }

		[CompilerGenerated]
		public long get_ShownSecondsLeft() { }

		[CompilerGenerated]
		public Sprite get_Sprite() { }

		[CompilerGenerated]
		public long get_TaxEndTs() { }

		[CompilerGenerated]
		public string get_TierSymbol() { }

		[CompilerGenerated]
		public SettlementCardView get_View() { }

		[CompilerGenerated]
		public void set_ShownSecondsLeft(long value) { }

	}

	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x10
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly string _hiddenInfo; //Field offset: 0x28
	private readonly List<SettlementCard> _settlementCards; //Field offset: 0x30
	private bool _shouldHideInfo; //Field offset: 0x38

	public LandOwnershipSettlementsUpdater(GlobalModel globalModel, LandOwnershipSettlementView planningSettlementView, PooledLoadedComponentContent<SettlementCardView> template, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, SettlementBuildingViewDescriptions settlementBuildingViewDescriptions) { }

	public override void Update() { }

	private void UpdateSettlementCards() { }

}

