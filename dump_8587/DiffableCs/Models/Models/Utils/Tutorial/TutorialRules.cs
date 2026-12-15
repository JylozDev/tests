namespace Models.Utils.Tutorial;

public static class TutorialRules
{

	public static bool IsFinished(TutorialStepDescription step) { }

	public static bool IsHubTraderStep(TutorialStepDescription step) { }

	public static bool IsPrisonTattooMasterStep(TutorialStepDescription step) { }

	public static bool IsStepCompleted(TutorialStepDescription currentStep, TutorialStepDescription requiredStep) { }

	public static bool IsStepReached(TutorialStepDescription currentStep, TutorialStepDescription requiredStep) { }

}

