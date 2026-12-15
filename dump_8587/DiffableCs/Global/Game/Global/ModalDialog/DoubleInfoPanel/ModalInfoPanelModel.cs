namespace Game.Global.ModalDialog.DoubleInfoPanel;

public class ModalInfoPanelModel : IEquatable<ModalInfoPanelModel>
{
	[CompilerGenerated]
	private readonly bool <IsWarningPanelActive>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocalizedString <Header>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IText <Text>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public LocalizedString Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsWarningPanelActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IText Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalInfoPanelModel(bool IsWarningPanelActive, LocalizedString Header, IText Text) { }

	[CompilerGenerated]
	protected ModalInfoPanelModel(ModalInfoPanelModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ModalInfoPanelModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out bool IsWarningPanelActive, out LocalizedString Header, out IText Text) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalInfoPanelModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public LocalizedString get_Header() { }

	[CompilerGenerated]
	public bool get_IsWarningPanelActive() { }

	[CompilerGenerated]
	public IText get_Text() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalInfoPanelModel left, ModalInfoPanelModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalInfoPanelModel left, ModalInfoPanelModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Header(LocalizedString value) { }

	[CompilerGenerated]
	public void set_IsWarningPanelActive(bool value) { }

	[CompilerGenerated]
	public void set_Text(IText value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

