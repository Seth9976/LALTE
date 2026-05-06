using System;

namespace Rewired
{
	// Token: 0x020001B5 RID: 437
	public interface IRacingWheelTemplate : IControllerTemplate
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06001726 RID: 5926
		IControllerTemplateAxis wheel { get; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06001727 RID: 5927
		IControllerTemplateAxis accelerator { get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06001728 RID: 5928
		IControllerTemplateAxis brake { get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06001729 RID: 5929
		IControllerTemplateAxis clutch { get; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600172A RID: 5930
		IControllerTemplateButton shiftDown { get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600172B RID: 5931
		IControllerTemplateButton shiftUp { get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600172C RID: 5932
		IControllerTemplateButton wheelButton1 { get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600172D RID: 5933
		IControllerTemplateButton wheelButton2 { get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600172E RID: 5934
		IControllerTemplateButton wheelButton3 { get; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600172F RID: 5935
		IControllerTemplateButton wheelButton4 { get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06001730 RID: 5936
		IControllerTemplateButton wheelButton5 { get; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06001731 RID: 5937
		IControllerTemplateButton wheelButton6 { get; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06001732 RID: 5938
		IControllerTemplateButton wheelButton7 { get; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06001733 RID: 5939
		IControllerTemplateButton wheelButton8 { get; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06001734 RID: 5940
		IControllerTemplateButton wheelButton9 { get; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06001735 RID: 5941
		IControllerTemplateButton wheelButton10 { get; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06001736 RID: 5942
		IControllerTemplateButton consoleButton1 { get; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06001737 RID: 5943
		IControllerTemplateButton consoleButton2 { get; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06001738 RID: 5944
		IControllerTemplateButton consoleButton3 { get; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06001739 RID: 5945
		IControllerTemplateButton consoleButton4 { get; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600173A RID: 5946
		IControllerTemplateButton consoleButton5 { get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600173B RID: 5947
		IControllerTemplateButton consoleButton6 { get; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600173C RID: 5948
		IControllerTemplateButton consoleButton7 { get; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600173D RID: 5949
		IControllerTemplateButton consoleButton8 { get; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600173E RID: 5950
		IControllerTemplateButton consoleButton9 { get; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600173F RID: 5951
		IControllerTemplateButton consoleButton10 { get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06001740 RID: 5952
		IControllerTemplateButton shifter1 { get; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06001741 RID: 5953
		IControllerTemplateButton shifter2 { get; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06001742 RID: 5954
		IControllerTemplateButton shifter3 { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06001743 RID: 5955
		IControllerTemplateButton shifter4 { get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06001744 RID: 5956
		IControllerTemplateButton shifter5 { get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06001745 RID: 5957
		IControllerTemplateButton shifter6 { get; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06001746 RID: 5958
		IControllerTemplateButton shifter7 { get; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06001747 RID: 5959
		IControllerTemplateButton shifter8 { get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06001748 RID: 5960
		IControllerTemplateButton shifter9 { get; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06001749 RID: 5961
		IControllerTemplateButton shifter10 { get; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600174A RID: 5962
		IControllerTemplateButton reverseGear { get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600174B RID: 5963
		IControllerTemplateButton select { get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600174C RID: 5964
		IControllerTemplateButton start { get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600174D RID: 5965
		IControllerTemplateButton systemButton { get; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600174E RID: 5966
		IControllerTemplateButton horn { get; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600174F RID: 5967
		IControllerTemplateDPad dPad { get; }
	}
}
