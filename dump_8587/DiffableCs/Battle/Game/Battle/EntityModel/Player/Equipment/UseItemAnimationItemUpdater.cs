namespace Game.Battle.EntityModel.Player.Equipment;

public class UseItemAnimationItemUpdater : IUpdater
{
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x10
	private readonly TweenAnimation _tweenAnimation; //Field offset: 0x18
	private int _minSoundEvent; //Field offset: 0x20
	private bool _isInCast; //Field offset: 0x24

	public UseItemAnimationItemUpdater(ItemActionProcessModel itemActionProcessModel, IRegisterDisposable registerDisposable, TweenAnimation tweenAnimation) { }

	private void Stop() { }

	public override void Update() { }

}

