namespace Game.Global.ModalDialog.LayoutItems;

public class ModalLayoutItemModel : IEquatable<ModalLayoutItemModel>
{
	[CompilerGenerated]
	private readonly Func<Sprite> <GetIcon>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RarityItem <Rarity>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ModalLayoutItemSize <Size>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Vector2 <IconSizeDelta>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector2 <IconPivot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector2 <IconAnchoredPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Nullable<Money> <Price>k__BackingField; //Field offset: 0x38

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public Func<Sprite> GetIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Vector2 IconAnchoredPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Vector2 IconPivot
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Vector2 IconSizeDelta
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Money> Price
	{
		[CompilerGenerated]
		 get { } //Length: 29
		[CompilerGenerated]
		 set { } //Length: 36
	}

	public RarityItem Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ModalLayoutItemSize Size
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ModalLayoutItemModel(Func<Sprite> GetIcon, RarityItem Rarity, ModalLayoutItemSize Size, Vector2 IconSizeDelta, Vector2 IconPivot, Vector2 IconAnchoredPosition, Nullable<Money> Price = null) { }

	[CompilerGenerated]
	protected ModalLayoutItemModel(ModalLayoutItemModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ModalLayoutItemModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Func<Sprite>& GetIcon, out RarityItem Rarity, out ModalLayoutItemSize Size, out Vector2 IconSizeDelta, out Vector2 IconPivot, out Vector2 IconAnchoredPosition, out Nullable<Money>& Price) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalLayoutItemModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public Func<Sprite> get_GetIcon() { }

	[CompilerGenerated]
	public Vector2 get_IconAnchoredPosition() { }

	[CompilerGenerated]
	public Vector2 get_IconPivot() { }

	[CompilerGenerated]
	public Vector2 get_IconSizeDelta() { }

	[CompilerGenerated]
	public Nullable<Money> get_Price() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

	[CompilerGenerated]
	public ModalLayoutItemSize get_Size() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalLayoutItemModel left, ModalLayoutItemModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalLayoutItemModel left, ModalLayoutItemModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_GetIcon(Func<Sprite> value) { }

	[CompilerGenerated]
	public void set_IconAnchoredPosition(Vector2 value) { }

	[CompilerGenerated]
	public void set_IconPivot(Vector2 value) { }

	[CompilerGenerated]
	public void set_IconSizeDelta(Vector2 value) { }

	[CompilerGenerated]
	public void set_Price(Nullable<Money> value) { }

	[CompilerGenerated]
	public void set_Rarity(RarityItem value) { }

	[CompilerGenerated]
	public void set_Size(ModalLayoutItemSize value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

