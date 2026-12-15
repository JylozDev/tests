namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[Union(0, typeof(BendModifierDataPack))]
[Union(1, typeof(FFD2x2x2ModifierDataPack))]
[Union(2, typeof(FFD3x3x3ModifierDataPack))]
[Union(3, typeof(FFD4x4x4ModifierDataPack))]
[Union(4, typeof(MirrorModifierDataPack))]
[Union(5, typeof(PushModifierDataPack))]
[Union(6, typeof(ShellModifierDataPack))]
[Union(7, typeof(SubdivideModifierDataPack))]
public interface UMXModifierDataPack
{

	public Type ModifierType
	{
		 get { } //Length: 0
	}

	public void Deserialize(UMXModifier modifier) { }

	public Type get_ModifierType() { }

}

