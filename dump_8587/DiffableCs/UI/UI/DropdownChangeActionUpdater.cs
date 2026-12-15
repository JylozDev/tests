namespace UI;

public class DropdownChangeActionUpdater : IUpdater
{
	private readonly Action<Int32> _action; //Field offset: 0x10
	private readonly DropdownView _dropdown; //Field offset: 0x18
	private int _selectedIndex; //Field offset: 0x20

	public DropdownChangeActionUpdater(Action<Int32> action, DropdownView dropdown) { }

	public override void Update() { }

}

