namespace Game.Battle.Surrender.Updaters;

public class SurrenderAnimationUpdater : IUpdater
{
	private readonly SurrenderHighlightAnimationView _surrenderHighlightAnimationView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly PlayerSurrenderArrestViewDescription _surrenderViewDescription; //Field offset: 0x28

	public SurrenderAnimationUpdater(SurrenderHighlightAnimationView surrenderHighlightAnimationView, IBattleEntitiesModel battleEntitiesModel, INow now, PlayerSurrenderArrestViewDescription surrenderViewDescription) { }

	private bool GetIsDistanceBetweenCharactersCorrect(BattleCharacterModel first, BattleCharacterModel second) { }

	public override void Update() { }

}

