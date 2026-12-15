namespace Game.Battle.Afak;

public class AfakSuppliesViewUpdater : IUpdater
{
	private enum State : int
	{
		None = 0,
		Syringe = 1,
		Stapler = 2,
		Bandage = 3,
	}

	private readonly CharacterUseItemModel _useItemModel; //Field offset: 0x10
	private readonly AfakSuppliesView _afakSuppliesView; //Field offset: 0x18
	private readonly UsableItemViewDescriptions _usableItemViewDescriptions; //Field offset: 0x20
	private State _state; //Field offset: 0x28

	public AfakSuppliesViewUpdater(CharacterUseItemModel useItemModel, AfakSuppliesView afakSuppliesView, UsableItemViewDescriptions usableItemViewDescriptions, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

