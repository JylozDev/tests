namespace Game.Start;

public class GameErrorHandler
{
	private readonly LogoScreenView _logoScreenView; //Field offset: 0x10
	private readonly ErrorScreenView _errorScreenView; //Field offset: 0x18
	private readonly BanScreenView _banScreenView; //Field offset: 0x20
	private readonly BuiltInLocalization _builtInLocalization; //Field offset: 0x28
	private readonly BanReasonViewDescriptions _banReasonViewDescriptions; //Field offset: 0x30
	private readonly BuiltInModel _builtInModel; //Field offset: 0x38

	public GameErrorHandler(BuiltInModel builtInModel, ViewContainer viewContainer) { }

	[CompilerGenerated]
	private void <ShowExitScreen>b__11_0() { }

	private static string BuildCopyText(StartGameError result) { }

	private string BuildLocalizedText(StartGameError result) { }

	private string BuildScreenText(StartGameError result) { }

	private LocalizedString GetCategoryText(StartGameErrorCategory category) { }

	private string GetPreciseMessage(StartGameError result) { }

	private Text GetRecommendationMessage(StartGameErrorCode code) { }

	private void LogError(StartGameError result) { }

	private void ShowAntiCheatViolation(StartGameError result, ReadOnly<String> violationTemplate, string localizedReason) { }

	public void ShowError(StartGameError result) { }

	private void ShowExitScreen(StartGameError result) { }

	private void ShowExitScreen(string error, string copyText) { }

}

