namespace Models.Replication.EntityStreamReader;

public class MetalDetectorEntityStreamReader : LocationEntityStreamReader<LocationMetalDetectorDescription>
{

	public MetalDetectorEntityStreamReader(ReadOnlyEnum<LocationMetalDetectorDescription> enum) { }

	protected virtual int GetEntityId(LocationMetalDetectorDescription description) { }

}

