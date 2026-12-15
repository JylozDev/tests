namespace Game.Global.SkinCenter.ViewDescriptions;

[CreateAssetMenu(fileName = "ClanLogsViewDescription", menuName = "ScriptableObjects/ViewDescription/Clan/ClanLogsViewDescription")]
public class ClanLogsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _clanAddCashEventView; //Field offset: 0x18
	[SerializeField]
	private AssetReference _clanPrimaryEventView; //Field offset: 0x20
	[SerializeField]
	private AssetReference _clanSimpleEventView; //Field offset: 0x28
	[SerializeField]
	private AssetReference _clanCashEventView; //Field offset: 0x30
	[SerializeField]
	private AssetReference _clanDate; //Field offset: 0x38
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanLogAddedCashLineView> <ClanAddCashEventView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanLogPrimaryLineView> <ClanPrimaryEventView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanLogSimpleLineView> <ClanSimpleEventView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private PooledLoadedComponentContent<ClanLogCashLineView> <ClanCashEventView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private PooledLoadedComponentContent<LogDateView> <ClanDate>k__BackingField; //Field offset: 0x60

	public private PooledLoadedComponentContent<ClanLogAddedCashLineView> ClanAddCashEventView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ClanLogCashLineView> ClanCashEventView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<LogDateView> ClanDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ClanLogPrimaryLineView> ClanPrimaryEventView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ClanLogSimpleLineView> ClanSimpleEventView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanLogsViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanLogAddedCashLineView> get_ClanAddCashEventView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanLogCashLineView> get_ClanCashEventView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<LogDateView> get_ClanDate() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanLogPrimaryLineView> get_ClanPrimaryEventView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ClanLogSimpleLineView> get_ClanSimpleEventView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_ClanAddCashEventView(PooledLoadedComponentContent<ClanLogAddedCashLineView> value) { }

	[CompilerGenerated]
	private void set_ClanCashEventView(PooledLoadedComponentContent<ClanLogCashLineView> value) { }

	[CompilerGenerated]
	private void set_ClanDate(PooledLoadedComponentContent<LogDateView> value) { }

	[CompilerGenerated]
	private void set_ClanPrimaryEventView(PooledLoadedComponentContent<ClanLogPrimaryLineView> value) { }

	[CompilerGenerated]
	private void set_ClanSimpleEventView(PooledLoadedComponentContent<ClanLogSimpleLineView> value) { }

}

