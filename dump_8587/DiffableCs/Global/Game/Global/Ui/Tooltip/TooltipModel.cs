namespace Game.Global.UI.Tooltip;

public class TooltipModel
{
	internal enum ScreenIntention : int
	{
		None = 0,
		Open = 1,
		Close = 2,
	}

	[CompilerGenerated]
	private Vector2 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector2 <ItemSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsActionsOpen>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private bool <IsDescriptionOpen>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private ScreenIntention <Intention>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private ITooltipContext <Context>k__BackingField; //Field offset: 0x28

	public private ITooltipContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ScreenIntention Intention
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private bool IsActionsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsDescriptionOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private Vector2 ItemSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public TooltipModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public ITooltipContext get_Context() { }

	[CompilerGenerated]
	public ScreenIntention get_Intention() { }

	[CompilerGenerated]
	public bool get_IsActionsOpen() { }

	[CompilerGenerated]
	public bool get_IsDescriptionOpen() { }

	[CompilerGenerated]
	public bool get_IsOpen() { }

	[CompilerGenerated]
	public Vector2 get_ItemSize() { }

	[CompilerGenerated]
	public Vector2 get_Position() { }

	public void Open(ITooltipContext context, Vector2 position, Vector2 itemSize, bool isDescriptionOpen, bool isActionsOpen) { }

	[CompilerGenerated]
	private void set_Context(ITooltipContext value) { }

	[CompilerGenerated]
	public void set_Intention(ScreenIntention value) { }

	[CompilerGenerated]
	private void set_IsActionsOpen(bool value) { }

	[CompilerGenerated]
	private void set_IsDescriptionOpen(bool value) { }

	[CompilerGenerated]
	public void set_IsOpen(bool value) { }

	[CompilerGenerated]
	private void set_ItemSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_Position(Vector2 value) { }

}

