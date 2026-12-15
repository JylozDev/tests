namespace Game.Global.ModalDialog.IconInfoPanel;

public class ModalIconInfoPanelModel : ModalComponentModel, IEquatable<ModalIconInfoPanelModel>
{
	[CompilerGenerated]
	private IText <NameLabel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IText <ValueLabel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Sprite <Icon>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public private Sprite Icon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IText NameLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IText ValueLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[CompilerGenerated]
	protected ModalIconInfoPanelModel(ModalIconInfoPanelModel original) { }

	public ModalIconInfoPanelModel(IText nameLabel, IText valueLabel, Sprite icon) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalIconInfoPanelModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public Sprite get_Icon() { }

	[CompilerGenerated]
	public IText get_NameLabel() { }

	[CompilerGenerated]
	public IText get_ValueLabel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalIconInfoPanelModel left, ModalIconInfoPanelModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalIconInfoPanelModel left, ModalIconInfoPanelModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	private void set_Icon(Sprite value) { }

	[CompilerGenerated]
	private void set_NameLabel(IText value) { }

	[CompilerGenerated]
	private void set_ValueLabel(IText value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

