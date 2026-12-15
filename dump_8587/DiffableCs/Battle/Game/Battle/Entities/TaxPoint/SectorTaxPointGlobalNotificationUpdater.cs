namespace Game.Battle.Entities.TaxPoint;

public class SectorTaxPointGlobalNotificationUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly LocalizedString _takeConquestSettlementTaxReady; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private Nullable<Boolean> _isReady; //Field offset: 0x30

	public SectorTaxPointGlobalNotificationUpdater(GlobalModel globalModel, LocalizationKeys localizationKeys) { }

	private long GetTimeLeft() { }

	public override void Update() { }

}

