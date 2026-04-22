using System.ComponentModel;

namespace GymTracker.Enums;

public enum SetType
{
	[Description("Aquecimento")]
	WarmUp,
	[Description("Reconhecimento")]
	Feeder,
	[Description("Valida")]
	Working
}
