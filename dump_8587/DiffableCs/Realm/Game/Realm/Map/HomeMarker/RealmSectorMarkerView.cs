namespace Game.Realm.Map.HomeMarker;

public class RealmSectorMarkerView : MonoBehaviour
{
	internal enum BurningState : int
	{
		Default = 0,
		Burned = 1,
	}

	internal enum HasClanState : int
	{
		HasClan = 0,
		HasNoClan = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<HasClanState> <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<BurningState> <Burn>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ImageView <Emblem>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private LocalizeStringEvent _name; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <Tier>k__BackingField; //Field offset: 0x40
	[SerializeField]
	public TweenGroup DetailAnimation; //Field offset: 0x48

	public private EnumStateElement<BurningState> Burn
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

	public private EnumStateElement<HasClanState> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> Tier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmSectorMarkerView() { }

	[CompilerGenerated]
	public EnumStateElement<BurningState> get_Burn() { }

	[CompilerGenerated]
	public ImageView get_Emblem() { }

	[CompilerGenerated]
	public EnumStateElement<HasClanState> get_State() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_Tier() { }

	[CompilerGenerated]
	private void set_Burn(EnumStateElement<BurningState> value) { }

	[CompilerGenerated]
	private void set_Emblem(ImageView value) { }

	[CompilerGenerated]
	private void set_State(EnumStateElement<HasClanState> value) { }

	[CompilerGenerated]
	private void set_Tier(TextLabel<Int32> value) { }

	public void SetText(LocalizedString name) { }

}

