namespace Game.Global.ModalDialog.DoubleInfoPanel;

public class ModalDoubleInfoPanelModel : ModalComponentModel, IEquatable<ModalDoubleInfoPanelModel>
{
	[CompilerGenerated]
	private readonly ModalInfoPanelModel <LeftInfoIconPanel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ModalInfoPanelModel <RightInfoIconPanel>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public ModalInfoPanelModel LeftInfoIconPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalInfoPanelModel RightInfoIconPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalDoubleInfoPanelModel(ModalInfoPanelModel LeftInfoIconPanel, ModalInfoPanelModel RightInfoIconPanel) { }

	[CompilerGenerated]
	protected ModalDoubleInfoPanelModel(ModalDoubleInfoPanelModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out ModalInfoPanelModel LeftInfoIconPanel, out ModalInfoPanelModel RightInfoIconPanel) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalDoubleInfoPanelModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public ModalInfoPanelModel get_LeftInfoIconPanel() { }

	[CompilerGenerated]
	public ModalInfoPanelModel get_RightInfoIconPanel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalDoubleInfoPanelModel left, ModalDoubleInfoPanelModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalDoubleInfoPanelModel left, ModalDoubleInfoPanelModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_LeftInfoIconPanel(ModalInfoPanelModel value) { }

	[CompilerGenerated]
	public void set_RightInfoIconPanel(ModalInfoPanelModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

