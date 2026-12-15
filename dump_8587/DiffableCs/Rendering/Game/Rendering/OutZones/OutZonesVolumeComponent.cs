namespace Game.Rendering.OutZones;

[VolumeComponentMenu("Kefir/OutZones")]
public class OutZonesVolumeComponent : VolumeComponent, IPostProcessComponent
{
	internal sealed class MaterialParameter : VolumeParameter<Material>
	{

		public MaterialParameter(Material value, bool overrideState = false) { }

	}

	public MaterialParameter Material; //Field offset: 0x38
	public Vector2Parameter ZoneCenterXZ; //Field offset: 0x40
	public Vector2Parameter ZoneSizeXZ; //Field offset: 0x48
	public MinFloatParameter CullDistance; //Field offset: 0x50

	public OutZonesVolumeComponent() { }

	public override bool IsActive() { }

	public override bool IsTileCompatible() { }

}

