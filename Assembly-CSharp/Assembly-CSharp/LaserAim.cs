using System;

// Token: 0x0200000C RID: 12
public class LaserAim
{
	// Token: 0x020001CC RID: 460
	public enum MODE
	{
		// Token: 0x04001EE2 RID: 7906
		NONE = -1,
		// Token: 0x04001EE3 RID: 7907
		FIRSTPERSON
	}

	// Token: 0x020001CD RID: 461
	public enum FirstPersonMode
	{
		// Token: 0x04001EE5 RID: 7909
		Undefined = -1,
		// Token: 0x04001EE6 RID: 7910
		LookAround,
		// Token: 0x04001EE7 RID: 7911
		StrafeAndTurn,
		// Token: 0x04001EE8 RID: 7912
		RailAndZoom,
		// Token: 0x04001EE9 RID: 7913
		TankControl
	}
}
