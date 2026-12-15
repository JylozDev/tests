namespace Game.Battle.EntityModel.Player;

public class PlayerArmorBarUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly SegmentedHealthBarView _healthBarView; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private int _oldArmorSegments; //Field offset: 0x28
	private int _oldArmorAmount; //Field offset: 0x2C
	private bool _isInited; //Field offset: 0x30

	public PlayerArmorBarUpdater(INow now, SegmentedHealthBarView healthBarView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

