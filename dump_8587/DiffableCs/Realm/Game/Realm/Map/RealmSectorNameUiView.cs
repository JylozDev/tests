namespace Game.Realm.Map;

public class RealmSectorNameUiView : MonoBehaviour
{
	internal enum ClanType : int
	{
		HasNoClan = 0,
		HasClan = 1,
	}

	internal enum ZoneType : int
	{
		Sector = 0,
		Location = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ZoneType> <ZoneState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <TierState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <SectorName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <LocationName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ImageView <Emblem>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ClanType> <ClanState>k__BackingField; //Field offset: 0x48

	public private EnumStateElement<ClanType> ClanState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ImageView Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<LocalizedString> LocationName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent SectorName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateElementBase TierState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ZoneType> ZoneState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmSectorNameUiView() { }

	[CompilerGenerated]
	public EnumStateElement<ClanType> get_ClanState() { }

	[CompilerGenerated]
	public ImageView get_Emblem() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_LocationName() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_SectorName() { }

	[CompilerGenerated]
	public StateElementBase get_TierState() { }

	[CompilerGenerated]
	public EnumStateElement<ZoneType> get_ZoneState() { }

	[CompilerGenerated]
	private void set_ClanState(EnumStateElement<ClanType> value) { }

	[CompilerGenerated]
	private void set_Emblem(ImageView value) { }

	[CompilerGenerated]
	private void set_LocationName(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_SectorName(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_TierState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_ZoneState(EnumStateElement<ZoneType> value) { }

}

