namespace Game.Battle.Inventory.Reveal;

[DefaultMember("Item")]
public class InventoryRevealViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	private struct Pair : ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id; //Field offset: 0x0
		public RarityItem Rarity; //Field offset: 0x8
		public RevealViewDescription Description; //Field offset: 0x10

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}

	internal class RevealViewDescription
	{
		[CompilerGenerated]
		[SerializeField]
		private Event <Sound>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private RevealShineFxSettings <ShineSettings>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private IconRevealFxSettings <IconRevealSettings>k__BackingField; //Field offset: 0x50

		public IconRevealFxSettings IconRevealSettings
		{
			[CompilerGenerated]
			 get { } //Length: 29
			[CompilerGenerated]
			 set { } //Length: 36
		}

		public RevealShineFxSettings ShineSettings
		{
			[CompilerGenerated]
			 get { } //Length: 37
			[CompilerGenerated]
			 set { } //Length: 44
		}

		public private Event Sound
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public RevealViewDescription() { }

		[CompilerGenerated]
		public IconRevealFxSettings get_IconRevealSettings() { }

		[CompilerGenerated]
		public RevealShineFxSettings get_ShineSettings() { }

		[CompilerGenerated]
		public Event get_Sound() { }

		[CompilerGenerated]
		public void set_IconRevealSettings(IconRevealFxSettings value) { }

		[CompilerGenerated]
		public void set_ShineSettings(RevealShineFxSettings value) { }

		[CompilerGenerated]
		private void set_Sound(Event value) { }

	}

	[SerializeField]
	private List<Pair> _list; //Field offset: 0x18
	private Dictionary<RarityItem, RevealViewDescription> _dictionary; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Sprite <HideBackgroundSprite>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <ScanBackgroundColor>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <PreviewBackgroundColor>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Material <RevealShineFxMaterial>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Material <RevealIconFxMaterial>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <RevealingEvent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Space(10)]
	private float <TimeToOneCellBorder>k__BackingField; //Field offset: 0x58

	[Header("---Background Settings---")]
	public private Sprite HideBackgroundSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RevealViewDescription Item
	{
		 get { } //Length: 81
	}

	public private PaletteColor PreviewBackgroundColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Material RevealIconFxMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Header("---Other Settings---")]
	public private Event RevealingEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Header("---Materials Settings---")]
	public private Material RevealShineFxMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PaletteColor ScanBackgroundColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float TimeToOneCellBorder
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public InventoryRevealViewDescriptions() { }

	[CompilerGenerated]
	public Sprite get_HideBackgroundSprite() { }

	public RevealViewDescription get_Item(RarityItem rarity) { }

	[CompilerGenerated]
	public PaletteColor get_PreviewBackgroundColor() { }

	[CompilerGenerated]
	public Material get_RevealIconFxMaterial() { }

	[CompilerGenerated]
	public Event get_RevealingEvent() { }

	[CompilerGenerated]
	public Material get_RevealShineFxMaterial() { }

	[CompilerGenerated]
	public PaletteColor get_ScanBackgroundColor() { }

	[CompilerGenerated]
	public float get_TimeToOneCellBorder() { }

	[CompilerGenerated]
	private void set_HideBackgroundSprite(Sprite value) { }

	[CompilerGenerated]
	private void set_PreviewBackgroundColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_RevealIconFxMaterial(Material value) { }

	[CompilerGenerated]
	private void set_RevealingEvent(Event value) { }

	[CompilerGenerated]
	private void set_RevealShineFxMaterial(Material value) { }

	[CompilerGenerated]
	private void set_ScanBackgroundColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_TimeToOneCellBorder(float value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

