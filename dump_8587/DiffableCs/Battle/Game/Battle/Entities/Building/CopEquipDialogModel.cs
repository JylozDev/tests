namespace Game.Battle.Entities.Building;

public class CopEquipDialogModel : ScreenModel
{
	internal enum Mode : int
	{
		ChangePreset = 0,
		BecomeCop = 1,
		Death = 2,
	}

	[CompilerGenerated]
	private Mode <DialogMode>k__BackingField; //Field offset: 0x18

	public private Mode DialogMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CopEquipDialogModel() { }

	[CompilerGenerated]
	public Mode get_DialogMode() { }

	public void Open(Mode mode) { }

	[CompilerGenerated]
	private void set_DialogMode(Mode value) { }

}

