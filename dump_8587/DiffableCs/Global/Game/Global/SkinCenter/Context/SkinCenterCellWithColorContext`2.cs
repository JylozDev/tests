namespace Game.Global.SkinCenter.Context;

public class SkinCenterCellWithColorContext : ISkinCenterColorContext, ISkinCenterSelectableContext
{
	private readonly ITemporaryIdentified _colorModel; //Field offset: 0x0
	private readonly ITemporaryIdentified _cellWithColorModel; //Field offset: 0x0
	private readonly string _id; //Field offset: 0x0
	private readonly SkinCenterCellViewDescriptions<TDescription, TViewDescription> _cellsWithColorsViewDescription; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x0

	public override Color Color
	{
		 get { } //Length: 330
	}

	public override bool Confirmed
	{
		 get { } //Length: 88
	}

	public override bool IsClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool Selected
	{
		 get { } //Length: 85
	}

	public SkinCenterCellWithColorContext`2(ITemporaryIdentified colorModel, ITemporaryIdentified cellWithColorModel, string id, SkinCenterCellViewDescriptions<TDescription, TViewDescription> cellsWithColorsViewDescription) { }

	public override Color get_Color() { }

	public override bool get_Confirmed() { }

	[CompilerGenerated]
	public override bool get_IsClicked() { }

	public override bool get_Selected() { }

	public override void OnSelect() { }

	[CompilerGenerated]
	public override void set_IsClicked(bool value) { }

}

