namespace Game.Battle.EntityModel.Player.Equipment;

public class ItemActionSoundUpdater : IUpdater
{
	private readonly GameObject _soundEmitter; //Field offset: 0x10
	private readonly Event _soundEvent; //Field offset: 0x18
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x20
	private readonly Switch _itemTypeSwitch; //Field offset: 0x28
	private int _minSoundEvent; //Field offset: 0x30
	private bool _isInCast; //Field offset: 0x34

	public ItemActionSoundUpdater(ItemActionProcessModel itemActionProcessModel, Switch itemTypeSwitch, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void PlaySound() { }

	private void StopSound() { }

	public override void Update() { }

}

