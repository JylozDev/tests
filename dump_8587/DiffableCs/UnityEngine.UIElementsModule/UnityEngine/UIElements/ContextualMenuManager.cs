namespace UnityEngine.UIElements;

public abstract class ContextualMenuManager
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <displayMenuHandledOSX>k__BackingField; //Field offset: 0x10

	internal bool displayMenuHandledOSX
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	protected ContextualMenuManager() { }

	internal void AfterPointerUp() { }

	internal void BeforePointerDown() { }

	internal override bool CheckIfEventMatches(EventBase evt) { }

	public void DisplayMenu(EventBase triggerEvent, IEventHandler target) { }

	internal void DisplayMenu(EventBase triggerEvent, IEventHandler target, DropdownMenu menu) { }

	protected private abstract void DoDisplayMenu(DropdownMenu menu, EventBase triggerEvent) { }

	[CompilerGenerated]
	internal bool get_displayMenuHandledOSX() { }

	internal static void ResetPointerDown(int pointerId) { }

	[CompilerGenerated]
	internal void set_displayMenuHandledOSX(bool value) { }

}

