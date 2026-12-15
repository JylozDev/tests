namespace Game.Battle.Entities.TaxPoint;

public class TaxPointGlobalNotificationUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly LocalizedString _takeSettlementTaxReady; //Field offset: 0x28
	private readonly Text _hiddenInfoLabel; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sector", "settlement"})]
	private readonly Dictionary<ValueTuple`2<SectorDescription, SettlementDescription>, Boolean> _ownedSettlements; //Field offset: 0x38
	private readonly Object[] _takeSettlementTaxReadyArguments; //Field offset: 0x40

	public TaxPointGlobalNotificationUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, LocalizationKeys localizationKeys) { }

	private string GetSettlementName(SectorDescription sector, SettlementDescription settlement) { }

	public override void Update() { }

}

