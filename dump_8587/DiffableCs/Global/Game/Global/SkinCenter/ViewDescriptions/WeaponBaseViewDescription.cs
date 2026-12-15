namespace Game.Global.SkinCenter.ViewDescriptions;

public class WeaponBaseViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<WeaponBaseDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterWeaponType <WeaponType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Header("Skin Center")]
	[SerializeField]
	private float <SkinCenterZoomInDistance>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <SkinCenterZoomOutDistance>k__BackingField; //Field offset: 0x2C

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<WeaponBaseDescription> Identified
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

	public private float SkinCenterZoomInDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SkinCenterZoomOutDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private SkinCenterWeaponType WeaponType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public WeaponBaseViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<WeaponBaseDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public float get_SkinCenterZoomInDistance() { }

	[CompilerGenerated]
	public float get_SkinCenterZoomOutDistance() { }

	[CompilerGenerated]
	public SkinCenterWeaponType get_WeaponType() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<WeaponBaseDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SkinCenterZoomInDistance(float value) { }

	[CompilerGenerated]
	private void set_SkinCenterZoomOutDistance(float value) { }

	[CompilerGenerated]
	private void set_WeaponType(SkinCenterWeaponType value) { }

}

