namespace Models.Models.GrenadeTriggerQueueModels;

public struct GrenadeTriggerLightEffectItem
{
	public GrenadeTriggerLightEffectItemType Type; //Field offset: 0x0
	public GrenadeDescription GrenadeDescription; //Field offset: 0x8
	public GrenadeTransformModel Transform; //Field offset: 0x10
	public GrenadeOwnerModel Owner; //Field offset: 0x18
	public PhysicsBodyId TargetRigidBodyId; //Field offset: 0x20

}

