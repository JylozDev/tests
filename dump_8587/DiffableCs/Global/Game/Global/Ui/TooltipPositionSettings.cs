namespace Game.Global.Ui;

[IsReadOnly]
public struct TooltipPositionSettings
{
	[CompilerGenerated]
	private readonly HorizontalAnchor <HorizontalAnchor>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly VerticalAlignment <VerticalTooltipAlignment>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly VerticalAlignment <VerticalTargetAlignment>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly VerticalAnchor <VerticalAnchor>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly HorizontalAlignment <HorizontalTooltipAlignment>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HorizontalAlignment <HorizontalTargetAlignment>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <Padding>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TooltipMarginModel <Margin>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <FlipAnchorWhenNoSpace>k__BackingField; //Field offset: 0x28

	public bool FlipAnchorWhenNoSpace
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HorizontalAnchor HorizontalAnchor
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public HorizontalAlignment HorizontalTargetAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public HorizontalAlignment HorizontalTooltipAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public bool IsHorizontalAnchor
	{
		 get { } //Length: 7
	}

	public bool IsVerticalAnchor
	{
		 get { } //Length: 8
	}

	public static TooltipPositionSettings Item
	{
		 get { } //Length: 152
	}

	public TooltipMarginModel Margin
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static TooltipPositionSettings MiniInfo
	{
		 get { } //Length: 148
	}

	public float Padding
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public VerticalAnchor VerticalAnchor
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VerticalAlignment VerticalTargetAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VerticalAlignment VerticalTooltipAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TooltipPositionSettings(HorizontalAnchor horizontalAnchor, VerticalAlignment tooltipAlignment, VerticalAlignment targetAlignment, float padding = 8, TooltipMarginModel margin = null, bool flipAnchorWhenNoSpace = true) { }

	public TooltipPositionSettings(VerticalAnchor verticalAnchor, HorizontalAlignment tooltipAlignment, HorizontalAlignment targetAlignment, float padding = 8, TooltipMarginModel margin = null, bool flipAnchorWhenNoSpace = true) { }

	[CompilerGenerated]
	public bool get_FlipAnchorWhenNoSpace() { }

	[CompilerGenerated]
	public HorizontalAnchor get_HorizontalAnchor() { }

	[CompilerGenerated]
	public HorizontalAlignment get_HorizontalTargetAlignment() { }

	[CompilerGenerated]
	public HorizontalAlignment get_HorizontalTooltipAlignment() { }

	public bool get_IsHorizontalAnchor() { }

	public bool get_IsVerticalAnchor() { }

	public static TooltipPositionSettings get_Item() { }

	[CompilerGenerated]
	public TooltipMarginModel get_Margin() { }

	public static TooltipPositionSettings get_MiniInfo() { }

	[CompilerGenerated]
	public float get_Padding() { }

	[CompilerGenerated]
	public VerticalAnchor get_VerticalAnchor() { }

	[CompilerGenerated]
	public VerticalAlignment get_VerticalTargetAlignment() { }

	[CompilerGenerated]
	public VerticalAlignment get_VerticalTooltipAlignment() { }

}

