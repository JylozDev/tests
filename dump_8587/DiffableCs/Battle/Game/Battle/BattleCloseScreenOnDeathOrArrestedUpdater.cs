namespace Game.Battle;

public class BattleCloseScreenOnDeathOrArrestedUpdater : IUpdater
{
	private readonly ScreenModel _screenModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private bool _isDead; //Field offset: 0x20

	public BattleCloseScreenOnDeathOrArrestedUpdater(ScreenModel screenModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

