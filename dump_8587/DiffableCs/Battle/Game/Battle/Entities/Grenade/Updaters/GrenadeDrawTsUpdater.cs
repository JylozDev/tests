namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeDrawTsUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDrawTsModel _drawTsModel; //Field offset: 0x20
	private TimeModel _time; //Field offset: 0x28
	private GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x30
	private GrenadeDescription _description; //Field offset: 0x38
	private IReadOnlyDictionary<Int32, BattleCharacterEntityView> _characterEntityViews; //Field offset: 0x40
	private GrenadeOwnerModel _grenadeOwner; //Field offset: 0x48
	private ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x50
	private long _startTs; //Field offset: 0x58
	private long _operativeDelayedDrawStartTs; //Field offset: 0x60

	public GrenadeDrawTsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeDrawTsUpdater Init(GrenadeDrawTsModel drawTsModel, TimeModel time, GrenadeModel grenade, GrenadeViewDescriptions grenadeViewDescriptions, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterEntityViews, ICharacterSlotsModel characterSlotsModel) { }

	protected virtual void OnUpdate() { }

}

