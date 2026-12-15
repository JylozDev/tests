namespace Game.Battle.Fines;

public class FinesProgressUpdater : IUpdater
{
	private readonly FinesView _finesView; //Field offset: 0x10
	private readonly DetentionPointsConfig _detentionPointsConfig; //Field offset: 0x18
	private readonly DetentionPointsModel _detentionPointsModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private int _amount; //Field offset: 0x30

	public FinesProgressUpdater(FinesView finesView, DetentionPointsConfig detentionPointsConfig, DetentionPointsModel detentionPointsModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

