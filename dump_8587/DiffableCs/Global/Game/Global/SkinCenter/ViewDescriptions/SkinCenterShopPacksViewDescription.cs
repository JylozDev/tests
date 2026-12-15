namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterShopPacksViewDescription : IIdentified, ISerializationCallbackReceiver
{
	internal class GradientData
	{
		[ColorUsage(True, True)]
		[CompilerGenerated]
		[SerializeField]
		private Color <LeftColor>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private float <LeftArea>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <LeftPosition>k__BackingField; //Field offset: 0x24
		[ColorUsage(True, True)]
		[CompilerGenerated]
		[SerializeField]
		private Color <RightColor>k__BackingField; //Field offset: 0x2C
		[CompilerGenerated]
		[SerializeField]
		private float <RightArea>k__BackingField; //Field offset: 0x3C
		[CompilerGenerated]
		[SerializeField]
		private Vector2 <RightPosition>k__BackingField; //Field offset: 0x40

		public private float LeftArea
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public private Color LeftColor
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private Vector2 LeftPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private float RightArea
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public private Color RightColor
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private Vector2 RightPosition
		{
			[CompilerGenerated]
			 get { } //Length: 19
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public GradientData() { }

		[CompilerGenerated]
		public float get_LeftArea() { }

		[CompilerGenerated]
		public Color get_LeftColor() { }

		[CompilerGenerated]
		public Vector2 get_LeftPosition() { }

		[CompilerGenerated]
		public float get_RightArea() { }

		[CompilerGenerated]
		public Color get_RightColor() { }

		[CompilerGenerated]
		public Vector2 get_RightPosition() { }

		[CompilerGenerated]
		private void set_LeftArea(float value) { }

		[CompilerGenerated]
		private void set_LeftColor(Color value) { }

		[CompilerGenerated]
		private void set_LeftPosition(Vector2 value) { }

		[CompilerGenerated]
		private void set_RightArea(float value) { }

		[CompilerGenerated]
		private void set_RightColor(Color value) { }

		[CompilerGenerated]
		private void set_RightPosition(Vector2 value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ShopPackDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Header>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GradientData <Gradient>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private AssetReferenceSprite _backgroundSprite; //Field offset: 0x30
	[SerializeField]
	private AssetReferenceSprite _itemSprite; //Field offset: 0x38
	[CompilerGenerated]
	private ILoadedContent<Sprite> <BackgroundSprite>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ILoadedContent<Sprite> <ItemSprite>k__BackingField; //Field offset: 0x48

	public private ILoadedContent<Sprite> BackgroundSprite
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

	public private GradientData Gradient
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Header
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

	public private IdentifiedProperty<ShopPackDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ILoadedContent<Sprite> ItemSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterShopPacksViewDescription() { }

	[CompilerGenerated]
	public ILoadedContent<Sprite> get_BackgroundSprite() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	[CompilerGenerated]
	public GradientData get_Gradient() { }

	[CompilerGenerated]
	public LocalizedString get_Header() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<ShopPackDescription> get_Identified() { }

	[CompilerGenerated]
	public ILoadedContent<Sprite> get_ItemSprite() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BackgroundSprite(ILoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Gradient(GradientData value) { }

	[CompilerGenerated]
	private void set_Header(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<ShopPackDescription> value) { }

	[CompilerGenerated]
	private void set_ItemSprite(ILoadedContent<Sprite> value) { }

}

