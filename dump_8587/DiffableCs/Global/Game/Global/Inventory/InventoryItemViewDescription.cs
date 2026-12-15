namespace Game.Global.Inventory;

public class InventoryItemViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<InventoryItemDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private Sprite _sprite; //Field offset: 0x18
	[SerializeField]
	private List<InventoryItemStackSprite> _stackSprites; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private SelectedItemIconType <SelectedItemIconType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private int <AnimatorItemIndex>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private NotificationIconType <NotificationIconType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ConsumableItemUseName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <ConsumableItemUseSound>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Event <OverrideDragEvent>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <OverrideDropEvent>k__BackingField; //Field offset: 0x60
	[SerializeField]
	private string _pictogram; //Field offset: 0x68
	[CompilerGenerated]
	private string <Pictogram>k__BackingField; //Field offset: 0x70

	public private int AnimatorItemIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString ConsumableItemUseName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ConsumableItemUseSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<InventoryItemDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotificationIconType NotificationIconType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Event OverrideDragEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OverrideDropEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string Pictogram
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RarityItem Rarity
	{
		 get { } //Length: 184
	}

	public private SelectedItemIconType SelectedItemIconType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public InventoryItemViewDescription() { }

	[CompilerGenerated]
	public int get_AnimatorItemIndex() { }

	[CompilerGenerated]
	public LocalizedString get_ConsumableItemUseName() { }

	[CompilerGenerated]
	public Event get_ConsumableItemUseSound() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<InventoryItemDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public NotificationIconType get_NotificationIconType() { }

	[CompilerGenerated]
	public Event get_OverrideDragEvent() { }

	[CompilerGenerated]
	public Event get_OverrideDropEvent() { }

	[CompilerGenerated]
	public string get_Pictogram() { }

	public RarityItem get_Rarity() { }

	[CompilerGenerated]
	public SelectedItemIconType get_SelectedItemIconType() { }

	public Sprite GetSprite(int count) { }

	[CompilerGenerated]
	private void set_AnimatorItemIndex(int value) { }

	[CompilerGenerated]
	private void set_ConsumableItemUseName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ConsumableItemUseSound(Event value) { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<InventoryItemDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotificationIconType(NotificationIconType value) { }

	[CompilerGenerated]
	private void set_OverrideDragEvent(Event value) { }

	[CompilerGenerated]
	private void set_OverrideDropEvent(Event value) { }

	[CompilerGenerated]
	private void set_Pictogram(string value) { }

	[CompilerGenerated]
	private void set_SelectedItemIconType(SelectedItemIconType value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

