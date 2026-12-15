namespace Game.Battle.Entities.MetalDetector.Models;

public class MetalDetectorEntityModel : EntityModel
{
	public readonly MetalDetectorModel ServerModel; //Field offset: 0x18
	public readonly MetalDetectorClientModel ClientModel; //Field offset: 0x20

	public MetalDetectorEntityModel(int id, MetalDetectorModel metalDetectorModel) { }

}

