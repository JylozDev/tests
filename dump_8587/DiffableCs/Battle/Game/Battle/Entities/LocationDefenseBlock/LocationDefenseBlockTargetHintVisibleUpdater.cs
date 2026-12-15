namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockTargetHintVisibleUpdater : IUpdater
{
	private readonly ITargetObject _targetObject; //Field offset: 0x10
	private readonly DefenseBlockPublicModel _defenseBlock; //Field offset: 0x18
	private readonly DefenseBlockModel _defenseBlockModel; //Field offset: 0x20
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private bool _shouldBeAdded; //Field offset: 0x30

	public LocationDefenseBlockTargetHintVisibleUpdater(BattleModel battleModel, ITargetObject targetObject, DefenseBlockPublicModel defenseBlock, DefenseBlockModel defenseBlockModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

