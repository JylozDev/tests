namespace Game.Battle.Surrender.InputModel;

public class SurrenderInputModel
{
	internal class KeyboardInputModel
	{
		[CompilerGenerated]
		private readonly InputModel <StartSurrender>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly InputModel <StopSurrender>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly InputModel <StopSurrenderWithBackAction>k__BackingField; //Field offset: 0x20

		public InputModel StartSurrender
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public InputModel StopSurrender
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public InputModel StopSurrenderWithBackAction
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public KeyboardInputModel() { }

		[CompilerGenerated]
		public InputModel get_StartSurrender() { }

		[CompilerGenerated]
		public InputModel get_StopSurrender() { }

		[CompilerGenerated]
		public InputModel get_StopSurrenderWithBackAction() { }

	}

	internal class TouchInputModel
	{
		[CompilerGenerated]
		private readonly InputModel <Surrender>k__BackingField; //Field offset: 0x10

		public InputModel Surrender
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public TouchInputModel() { }

		[CompilerGenerated]
		public InputModel get_Surrender() { }

	}

	[CompilerGenerated]
	private readonly KeyboardInputModel <KeyboardInput>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TouchInputModel <TouchInput>k__BackingField; //Field offset: 0x18

	public KeyboardInputModel KeyboardInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TouchInputModel TouchInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SurrenderInputModel() { }

	[CompilerGenerated]
	public KeyboardInputModel get_KeyboardInput() { }

	[CompilerGenerated]
	public TouchInputModel get_TouchInput() { }

}

