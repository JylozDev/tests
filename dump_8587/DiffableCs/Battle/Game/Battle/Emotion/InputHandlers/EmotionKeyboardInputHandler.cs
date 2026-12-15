namespace Game.Battle.Emotion.InputHandlers;

public class EmotionKeyboardInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public EmotionButtonActions emotionButtonActions; //Field offset: 0x10
		public SectorInputModel sectorInputModel; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x10

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public EmotionKeyboardInputHandler(BattleActions inputActionsBattle, KeyboardEmotionDialogView keyboardEmotionDialogView, EmotionButtonActions emotionButtonActions, SectorInputModel sectorInputModel, InputAction[] emotionActions, int defaultSectorAmount) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

}

