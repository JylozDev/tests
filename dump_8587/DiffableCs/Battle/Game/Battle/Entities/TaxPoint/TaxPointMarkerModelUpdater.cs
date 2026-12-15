namespace Game.Battle.Entities.TaxPoint;

public class TaxPointMarkerModelUpdater : IUpdater
{
	private readonly TaxPointMarkerModel _model; //Field offset: 0x10
	private readonly OwnedSettlementData _ownedSettlementData; //Field offset: 0x18
	private readonly SettlementModel _settlementModel; //Field offset: 0x20
	private readonly ClanModel _clanModel; //Field offset: 0x28
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x30
	private readonly ISetNow _now; //Field offset: 0x38

	public TaxPointMarkerModelUpdater(TaxPointMarkerModel model, SettlementModel settlementModel, ClanModel clanModel, PublicIdModel publicIdModel, ISetNow now, OwnedSettlementData ownedSettlementData) { }

	public override void Update() { }

}

