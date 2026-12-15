namespace Game.Battle;

public class ObserverRequestModel
{
	private bool _canOpenObserveDialog; //Field offset: 0x10
	[CompilerGenerated]
	private int <EntityId>k__BackingField; //Field offset: 0x14

	public private int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool HasObserverToOpen
	{
		 get { } //Length: 17
	}

	public ObserverRequestModel() { }

	public void ClearObserver() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	public bool get_HasObserverToOpen() { }

	[CompilerGenerated]
	private void set_EntityId(int value) { }

	public void SetCanOpenObserverDialog(bool value) { }

	public void SetObserver(int entityId) { }

}

