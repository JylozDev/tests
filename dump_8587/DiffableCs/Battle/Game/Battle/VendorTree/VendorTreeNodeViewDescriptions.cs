namespace Game.Battle.VendorTree;

public class VendorTreeNodeViewDescriptions : ViewDescriptions<VendorTreeNodeDescription, VendorTreeNodeViewDescription>
{
	[SerializeField]
	private int _realmVersion; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <StartCoordsX>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private Action BecomeDirty; //Field offset: 0x30

	public event Action BecomeDirty
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public RealmVersion RealmVersion
	{
		 get { } //Length: 4
	}

	public private int StartCoordsX
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public VendorTreeNodeViewDescriptions() { }

	[CompilerGenerated]
	public void add_BecomeDirty(Action value) { }

	protected virtual void AfterDeserialize() { }

	public RealmVersion get_RealmVersion() { }

	[CompilerGenerated]
	public int get_StartCoordsX() { }

	[CompilerGenerated]
	public void remove_BecomeDirty(Action value) { }

	[CompilerGenerated]
	private void set_StartCoordsX(int value) { }

}

