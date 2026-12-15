namespace Game.Global.Clan.ClanDialog;

public class ClanLogPrimaryLineView : ClanLogLineView
{
	internal enum ClanLogPrimaryLineImageType : int
	{
		ConquestObject = 0,
		ConquestSector = 1,
	}

	internal enum ClanLogPrimaryLineType : int
	{
		Won = 0,
		Lost = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ClanLogPrimaryLineType> <WinState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ClanLogPrimaryLineImageType> <ImageState>k__BackingField; //Field offset: 0x38

	public private EnumStateElement<ClanLogPrimaryLineImageType> ImageState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ClanLogPrimaryLineType> WinState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanLogPrimaryLineView() { }

	[CompilerGenerated]
	public EnumStateElement<ClanLogPrimaryLineImageType> get_ImageState() { }

	[CompilerGenerated]
	public EnumStateElement<ClanLogPrimaryLineType> get_WinState() { }

	[CompilerGenerated]
	private void set_ImageState(EnumStateElement<ClanLogPrimaryLineImageType> value) { }

	[CompilerGenerated]
	private void set_WinState(EnumStateElement<ClanLogPrimaryLineType> value) { }

}

