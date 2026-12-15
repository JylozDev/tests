namespace Models.Models.Cop;

public class DummyAssistingCopsFinderModel : IAssistingCopsFinderModel
{

	public DummyAssistingCopsFinderModel() { }

	public override void Find(float x, float z, IEventsSet<FoundCopData> copsResult, long now) { }

}

