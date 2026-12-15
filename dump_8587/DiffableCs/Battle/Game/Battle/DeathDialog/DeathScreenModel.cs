namespace Game.Battle.DeathDialog;

public class DeathScreenModel : ScreenModel
{
	internal enum DeathType : int
	{
		Death = 0,
		Arrest = 1,
		Bribe = 2,
	}

	internal enum ScreenShowState : int
	{
		Hided = 0,
		Loading = 1,
		Showed = 2,
		Disposed = 3,
	}

	[CompilerGenerated]
	private DeathType <Type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <CooldownEndTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <SoftAutoRespawnTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <ForceAutoRespawnTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ScreenShowState <ShowState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ReviveButtonModel[] <Buttons>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ReviveCommand <AutoReviveCommand>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <NeedClientAutoRespawnMessage>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <WithUnitedCooldown>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private bool <IsContextOpen>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private bool <IsSurrenderedOnDeath>k__BackingField; //Field offset: 0x53
	[CompilerGenerated]
	private long <KillerPublicId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <KillerNickname>k__BackingField; //Field offset: 0x60

	public ReviveCommand AutoReviveCommand
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ReviveButtonModel[] Buttons
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long CooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long ForceAutoRespawnTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public bool IsContextOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSurrenderedOnDeath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private string KillerNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long KillerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public bool NeedClientAutoRespawnMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ScreenShowState ShowState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long SoftAutoRespawnTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public private DeathType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool WithUnitedCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DeathScreenModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public ReviveCommand get_AutoReviveCommand() { }

	[CompilerGenerated]
	public ReviveButtonModel[] get_Buttons() { }

	[CompilerGenerated]
	public long get_CooldownEndTs() { }

	[CompilerGenerated]
	public long get_ForceAutoRespawnTs() { }

	[CompilerGenerated]
	public bool get_IsContextOpen() { }

	[CompilerGenerated]
	public bool get_IsSurrenderedOnDeath() { }

	[CompilerGenerated]
	public string get_KillerNickname() { }

	[CompilerGenerated]
	public long get_KillerPublicId() { }

	[CompilerGenerated]
	public bool get_NeedClientAutoRespawnMessage() { }

	[CompilerGenerated]
	public ScreenShowState get_ShowState() { }

	[CompilerGenerated]
	public long get_SoftAutoRespawnTs() { }

	[CompilerGenerated]
	public DeathType get_Type() { }

	[CompilerGenerated]
	public bool get_WithUnitedCooldown() { }

	public void Open(DeathType type) { }

	[CompilerGenerated]
	public void set_AutoReviveCommand(ReviveCommand value) { }

	[CompilerGenerated]
	public void set_Buttons(ReviveButtonModel[] value) { }

	[CompilerGenerated]
	public void set_CooldownEndTs(long value) { }

	[CompilerGenerated]
	public void set_ForceAutoRespawnTs(long value) { }

	[CompilerGenerated]
	public void set_IsContextOpen(bool value) { }

	[CompilerGenerated]
	public void set_IsSurrenderedOnDeath(bool value) { }

	[CompilerGenerated]
	private void set_KillerNickname(string value) { }

	[CompilerGenerated]
	private void set_KillerPublicId(long value) { }

	[CompilerGenerated]
	public void set_NeedClientAutoRespawnMessage(bool value) { }

	[CompilerGenerated]
	public void set_ShowState(ScreenShowState value) { }

	[CompilerGenerated]
	public void set_SoftAutoRespawnTs(long value) { }

	[CompilerGenerated]
	private void set_Type(DeathType value) { }

	[CompilerGenerated]
	public void set_WithUnitedCooldown(bool value) { }

	public void SetKiller(long killerPublicId, string killerNickname) { }

}

