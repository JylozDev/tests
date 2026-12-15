namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationMessage : IEquatable<ResourceNotificationMessage>
{
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Text>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RarityItem <Rarity>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Sprite <Icon>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InventoryItemType <Type>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly NotificationIconType <Notify>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly bool <HasSound>k__BackingField; //Field offset: 0x38

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public bool HasSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Sprite Icon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public NotificationIconType Notify
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RarityItem Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InventoryItemType Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ResourceNotificationMessage(int Count, string Text, RarityItem Rarity, Sprite Icon, InventoryItemType Type, NotificationIconType Notify, bool HasSound = true) { }

	[CompilerGenerated]
	protected ResourceNotificationMessage(ResourceNotificationMessage original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ResourceNotificationMessage <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int Count, out string Text, out RarityItem Rarity, out Sprite Icon, out InventoryItemType Type, out NotificationIconType Notify, out bool HasSound) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ResourceNotificationMessage other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public bool get_HasSound() { }

	[CompilerGenerated]
	public Sprite get_Icon() { }

	[CompilerGenerated]
	public NotificationIconType get_Notify() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

	[CompilerGenerated]
	public string get_Text() { }

	[CompilerGenerated]
	public InventoryItemType get_Type() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ResourceNotificationMessage left, ResourceNotificationMessage right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ResourceNotificationMessage left, ResourceNotificationMessage right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Count(int value) { }

	[CompilerGenerated]
	public void set_HasSound(bool value) { }

	[CompilerGenerated]
	public void set_Icon(Sprite value) { }

	[CompilerGenerated]
	public void set_Notify(NotificationIconType value) { }

	[CompilerGenerated]
	public void set_Rarity(RarityItem value) { }

	[CompilerGenerated]
	public void set_Text(string value) { }

	[CompilerGenerated]
	public void set_Type(InventoryItemType value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

