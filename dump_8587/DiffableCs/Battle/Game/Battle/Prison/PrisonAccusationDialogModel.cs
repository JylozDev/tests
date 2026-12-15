namespace Game.Battle.Prison;

public class PrisonAccusationDialogModel : ScreenModel
{
	internal enum AccusationStep : int
	{
		None = 0,
		RunAwayOrSurrender = 1,
		Surrender = 2,
		Accusation = 3,
		Deviation = 4,
		BlackScreenToImprisonment = 5,
		Imprisonment = 6,
		Done = 7,
	}

	public bool IsActive; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsOpened>k__BackingField; //Field offset: 0x19
	public int LastImprisonmentYears; //Field offset: 0x1C
	public AccusationStep Step; //Field offset: 0x20

	public private bool IsOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public PrisonAccusationDialogModel() { }

	public void Close() { }

	[CompilerGenerated]
	public bool get_IsOpened() { }

	public void OpenAfterConfiscation() { }

	public void OpenSelfSurrender() { }

	[CompilerGenerated]
	private void set_IsOpened(bool value) { }

}

