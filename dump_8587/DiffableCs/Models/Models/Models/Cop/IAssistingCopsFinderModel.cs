namespace Models.Models.Cop;

public interface IAssistingCopsFinderModel
{

	public void Find(float x, float z, IEventsSet<FoundCopData> copsResult, long now) { }

}

