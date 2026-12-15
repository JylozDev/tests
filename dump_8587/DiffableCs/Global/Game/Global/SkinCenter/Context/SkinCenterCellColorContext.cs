namespace Game.Global.SkinCenter.Context;

public class SkinCenterCellColorContext : ISkinCenterColorContext, ISkinCenterSelectableContext
{
	private readonly ITemporaryIdentified _model; //Field offset: 0x10
	private readonly string _id; //Field offset: 0x18
	private readonly ISkinCenterCellColorViewDescription _colorViewDescription; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x28

	public override Color Color
	{
		 get { } //Length: 199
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

	public SkinCenterCellColorContext(ITemporaryIdentified model, string id, ISkinCenterCellColorViewDescription colorViewDescription) { }

	public override Color get_Color() { }

	public override bool get_Confirmed() { }

	[CompilerGenerated]
	public override bool get_IsClicked() { }

	public override bool get_Selected() { }

	public override void OnSelect() { }

	[CompilerGenerated]
	public override void set_IsClicked(bool value) { }

}

