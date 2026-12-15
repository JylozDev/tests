namespace UnityEngine.LowLevelPhysics2D;

public struct PhysicsWorldDefinition
{
	[SerializeField]
	private Vector2 m_Gravity; //Field offset: 0x0
	[FormerlySerializedAs("m_SimulationMode")]
	[SerializeField]
	private SimulationType m_SimulationType; //Field offset: 0x8
	[Min(1)]
	[SerializeField]
	private int m_SimulationSubSteps; //Field offset: 0xC
	[Range(1, 64)]
	[SerializeField]
	private int m_SimulationWorkers; //Field offset: 0x10
	[SerializeField]
	private TransformWriteMode m_TransformWriteMode; //Field offset: 0x14
	[SerializeField]
	private TransformPlane m_TransformPlane; //Field offset: 0x18
	[SerializeField]
	private bool m_TransformTweening; //Field offset: 0x1C
	[SerializeField]
	private bool m_SleepingAllowed; //Field offset: 0x1D
	[SerializeField]
	private bool m_ContinuousAllowed; //Field offset: 0x1E
	[SerializeField]
	private bool m_ContactFilterCallbacks; //Field offset: 0x1F
	[SerializeField]
	private bool m_PreSolveCallbacks; //Field offset: 0x20
	[SerializeField]
	private bool m_AutoBodyUpdateCallbacks; //Field offset: 0x21
	[SerializeField]
	private bool m_AutoContactCallbacks; //Field offset: 0x22
	[SerializeField]
	private bool m_AutoTriggerCallbacks; //Field offset: 0x23
	[SerializeField]
	private bool m_AutoJointThresholdCallbacks; //Field offset: 0x24
	[Min(0)]
	[SerializeField]
	private float m_BounceThreshold; //Field offset: 0x28
	[Min(0)]
	[SerializeField]
	private float m_ContactHitEventThreshold; //Field offset: 0x2C
	[Min(0)]
	[SerializeField]
	private float m_ContactFrequency; //Field offset: 0x30
	[Min(0)]
	[SerializeField]
	private float m_ContactDamping; //Field offset: 0x34
	[Min(0)]
	[SerializeField]
	private float m_ContactSpeed; //Field offset: 0x38
	[Min(0)]
	[SerializeField]
	private float m_ContactRecycleDistance; //Field offset: 0x3C
	[Min(0)]
	[SerializeField]
	private float m_MaximumLinearSpeed; //Field offset: 0x40
	[SerializeField]
	private DrawOptions m_DrawOptions; //Field offset: 0x44
	[SerializeField]
	private DrawFillOptions m_DrawFillOptions; //Field offset: 0x48
	[SerializeField]
	private DrawContactType m_DrawContactType; //Field offset: 0x4C
	[Range(1, 5)]
	[SerializeField]
	private float m_DrawThickness; //Field offset: 0x50
	[Range(0, 1)]
	[SerializeField]
	private float m_DrawFillAlpha; //Field offset: 0x54
	[Range(0.001, 10)]
	[SerializeField]
	private float m_DrawPointScale; //Field offset: 0x58
	[Range(0.001, 10)]
	[SerializeField]
	private float m_DrawNormalScale; //Field offset: 0x5C
	[Range(0.001, 10)]
	[SerializeField]
	private float m_DrawImpulseScale; //Field offset: 0x60
	[Min(0)]
	[SerializeField]
	private int m_DrawCapacity; //Field offset: 0x64
	[SerializeField]
	private DrawColors m_DrawColors; //Field offset: 0x68

	public static PhysicsWorldDefinition defaultDefinition
	{
		 get { } //Length: 221
	}

	public PhysicsWorldDefinition() { }

	public PhysicsWorldDefinition(bool useSettings) { }

	public static PhysicsWorldDefinition get_defaultDefinition() { }

}

