namespace Core;

public abstract class EnumViewDescriptions : ScriptableObject
{

	protected EnumViewDescriptions() { }

	public abstract IEnumerable<String> GetIds() { }

	public abstract bool TryGetGuidById(string id, out string guid) { }

	public abstract bool TryGetIdByGuid(string guid, out string id) { }

}

