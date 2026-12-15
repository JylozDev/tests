namespace Models.Models.SafeClosePanel;

public class SafeClosePanelModel
{
	private readonly IPrimitiveData<Boolean> _isInProcess; //Field offset: 0x10
	private readonly HashSet<Int32> _initiators; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SafeClosePanelDescription <Description>k__BackingField; //Field offset: 0x20

	public SafeClosePanelDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsInProcess
	{
		 get { } //Length: 70
	}

	public SafeClosePanelModel(SafeClosePanelData data, SafeClosePanelDescription description) { }

	public void Finish() { }

	[CompilerGenerated]
	public SafeClosePanelDescription get_Description() { }

	public bool get_IsInProcess() { }

	public void Interrupt(int initiator) { }

	public void Reset() { }

	public void Start(int initiator) { }

}

