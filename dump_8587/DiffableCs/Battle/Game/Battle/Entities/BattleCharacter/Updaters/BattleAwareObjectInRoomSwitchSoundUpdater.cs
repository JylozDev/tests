namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class BattleAwareObjectInRoomSwitchSoundUpdater : UpdaterPoolItem, IUpdater
{
	private AkRoomAwareObject _roomVisitor; //Field offset: 0x20
	private GameObject _soundEmitter; //Field offset: 0x28
	private Switch _insideRoomSwitch; //Field offset: 0x30
	private Switch _outsideRoomSwitch; //Field offset: 0x38
	private bool _inRoom; //Field offset: 0x40

	public BattleAwareObjectInRoomSwitchSoundUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BattleAwareObjectInRoomSwitchSoundUpdater Init(AkRoomAwareObject roomVisitor, GameObject soundEmitter, Switch insideRoomSwitch, Switch outsideRoomSwitch) { }

	protected virtual void OnUpdate() { }

}

