namespace Game.Battle.Entities.Player.Talks.Updaters;

internal class TalkPhraseViewUpdater : IUpdater
{
	private readonly TalkInternalModel _model; //Field offset: 0x10
	private readonly TalkDialogView _view; //Field offset: 0x18
	private readonly TalkViewDescriptions _talkViewDescriptions; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly int _nameSymbols; //Field offset: 0x30
	private int _phraseSymbols; //Field offset: 0x34
	private int _maxSymbols; //Field offset: 0x38
	private long _startPrintTime; //Field offset: 0x40
	private long _finishPrintTime; //Field offset: 0x48
	private long _showVariantsTime; //Field offset: 0x50

	private bool HasVoiceOver
	{
		private get { } //Length: 140
	}

	internal TalkPhraseViewUpdater(TalkInternalModel model, TalkDialogModel dialogModel, BattleScreenContent battleScreenContent, TalkDialogView view, INow now) { }

	private void ApplyPhraseTextStyle(bool hasVoiceOver) { }

	private void ApplyVisibleSymbols(int totalVisible) { }

	private bool get_HasVoiceOver() { }

	private void PrintFullPhrase(bool delayVariants) { }

	private void ShowVariants() { }

	public override void Update() { }

}

