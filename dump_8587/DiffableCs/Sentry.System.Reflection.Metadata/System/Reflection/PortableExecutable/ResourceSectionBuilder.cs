namespace System.Reflection.PortableExecutable;

internal abstract class ResourceSectionBuilder
{

	protected ResourceSectionBuilder() { }

	[NullableContext(1)]
	protected private abstract void Serialize(BlobBuilder builder, SectionLocation location) { }

}

