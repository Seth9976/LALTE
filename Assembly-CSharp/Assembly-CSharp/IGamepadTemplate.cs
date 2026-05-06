using System;

namespace Rewired
{
	// Token: 0x020001B4 RID: 436
	public interface IGamepadTemplate : IControllerTemplate
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06001709 RID: 5897
		IControllerTemplateButton actionBottomRow1 { get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600170A RID: 5898
		IControllerTemplateButton a { get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600170B RID: 5899
		IControllerTemplateButton actionBottomRow2 { get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600170C RID: 5900
		IControllerTemplateButton b { get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600170D RID: 5901
		IControllerTemplateButton actionBottomRow3 { get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600170E RID: 5902
		IControllerTemplateButton c { get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600170F RID: 5903
		IControllerTemplateButton actionTopRow1 { get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06001710 RID: 5904
		IControllerTemplateButton x { get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06001711 RID: 5905
		IControllerTemplateButton actionTopRow2 { get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06001712 RID: 5906
		IControllerTemplateButton y { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06001713 RID: 5907
		IControllerTemplateButton actionTopRow3 { get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06001714 RID: 5908
		IControllerTemplateButton z { get; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06001715 RID: 5909
		IControllerTemplateButton leftShoulder1 { get; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06001716 RID: 5910
		IControllerTemplateButton leftBumper { get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06001717 RID: 5911
		IControllerTemplateAxis leftShoulder2 { get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06001718 RID: 5912
		IControllerTemplateAxis leftTrigger { get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06001719 RID: 5913
		IControllerTemplateButton rightShoulder1 { get; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600171A RID: 5914
		IControllerTemplateButton rightBumper { get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600171B RID: 5915
		IControllerTemplateAxis rightShoulder2 { get; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600171C RID: 5916
		IControllerTemplateAxis rightTrigger { get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600171D RID: 5917
		IControllerTemplateButton center1 { get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600171E RID: 5918
		IControllerTemplateButton back { get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600171F RID: 5919
		IControllerTemplateButton center2 { get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06001720 RID: 5920
		IControllerTemplateButton start { get; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06001721 RID: 5921
		IControllerTemplateButton center3 { get; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06001722 RID: 5922
		IControllerTemplateButton guide { get; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06001723 RID: 5923
		IControllerTemplateThumbStick leftStick { get; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06001724 RID: 5924
		IControllerTemplateThumbStick rightStick { get; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06001725 RID: 5925
		IControllerTemplateDPad dPad { get; }
	}
}
