namespace Game.Global.TooltipMini;

public class TooltipMiniModel
{
	[CompilerGenerated]
	private Vector2 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector2 <ItemSize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TooltipMiniContext <Context>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TooltipPositionSettings <PositionSettings>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; //Field offset: 0x58

	public private TooltipMiniContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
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

	public private TooltipPositionSettings PositionSettings
	{
		[CompilerGenerated]
		 get { } //Length: 27
		[CompilerGenerated]
		private set { } //Length: 34
	}

	public TooltipMiniModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public TooltipMiniContext get_Context() { }

	[CompilerGenerated]
	public bool get_IsOpen() { }

	[CompilerGenerated]
	public Vector2 get_ItemSize() { }

	[CompilerGenerated]
	public Vector2 get_Position() { }

	[CompilerGenerated]
	public TooltipPositionSettings get_PositionSettings() { }

	public void Open(Vector2 targetTopLeftCorner, Vector2 targetSize, TooltipMiniContext context, TooltipPositionSettings positionSettings) { }

	[CompilerGenerated]
	private void set_Context(TooltipMiniContext value) { }

	[CompilerGenerated]
	private void set_IsOpen(bool value) { }

	[CompilerGenerated]
	private void set_ItemSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_Position(Vector2 value) { }

	[CompilerGenerated]
	private void set_PositionSettings(TooltipPositionSettings value) { }

}

