namespace Game.Battle;

public class BattleCloseScreenOnKnockOutStartUpdater : IUpdater
{
	private readonly ScreenModel _screenModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private BattleCharacterState _state; //Field offset: 0x20

	public BattleCloseScreenOnKnockOutStartUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

