namespace Game.Battle;

public class ScrollInputUpdater : IUpdater
{
	private readonly SelectedScrollModel _scroll; //Field offset: 0x10
	private readonly InputAction _lootNext; //Field offset: 0x18
	private readonly InputAction _lootPrev; //Field offset: 0x20

	public ScrollInputUpdater(SelectedScrollModel scroll, InputAction lootNext, InputAction lootPrev) { }

	public override void Update() { }

}

