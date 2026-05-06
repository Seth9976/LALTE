using System;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003D2 RID: 978
	[CustomObfuscation(rename = false)]
	internal enum SteamControllerActionOrigin
	{
		// Token: 0x040017A7 RID: 6055
		None,
		// Token: 0x040017A8 RID: 6056
		A,
		// Token: 0x040017A9 RID: 6057
		B,
		// Token: 0x040017AA RID: 6058
		X,
		// Token: 0x040017AB RID: 6059
		Y,
		// Token: 0x040017AC RID: 6060
		LeftBumper,
		// Token: 0x040017AD RID: 6061
		RightBumper,
		// Token: 0x040017AE RID: 6062
		LeftGrip,
		// Token: 0x040017AF RID: 6063
		RightGrip,
		// Token: 0x040017B0 RID: 6064
		Start,
		// Token: 0x040017B1 RID: 6065
		Back,
		// Token: 0x040017B2 RID: 6066
		LeftPad_Touch,
		// Token: 0x040017B3 RID: 6067
		LeftPad_Swipe,
		// Token: 0x040017B4 RID: 6068
		LeftPad_Click,
		// Token: 0x040017B5 RID: 6069
		LeftPad_DPadNorth,
		// Token: 0x040017B6 RID: 6070
		LeftPad_DPadSouth,
		// Token: 0x040017B7 RID: 6071
		LeftPad_DPadWest,
		// Token: 0x040017B8 RID: 6072
		LeftPad_DPadEast,
		// Token: 0x040017B9 RID: 6073
		RightPad_Touch,
		// Token: 0x040017BA RID: 6074
		RightPad_Swipe,
		// Token: 0x040017BB RID: 6075
		RightPad_Click,
		// Token: 0x040017BC RID: 6076
		RightPad_DPadNorth,
		// Token: 0x040017BD RID: 6077
		RightPad_DPadSouth,
		// Token: 0x040017BE RID: 6078
		RightPad_DPadWest,
		// Token: 0x040017BF RID: 6079
		RightPad_DPadEast,
		// Token: 0x040017C0 RID: 6080
		LeftTrigger_Pull,
		// Token: 0x040017C1 RID: 6081
		LeftTrigger_Click,
		// Token: 0x040017C2 RID: 6082
		RightTrigger_Pull,
		// Token: 0x040017C3 RID: 6083
		RightTrigger_Click,
		// Token: 0x040017C4 RID: 6084
		LeftStick_Move,
		// Token: 0x040017C5 RID: 6085
		LeftStick_Click,
		// Token: 0x040017C6 RID: 6086
		LeftStick_DPadNorth,
		// Token: 0x040017C7 RID: 6087
		LeftStick_DPadSouth,
		// Token: 0x040017C8 RID: 6088
		LeftStick_DPadWest,
		// Token: 0x040017C9 RID: 6089
		LeftStick_DPadEast,
		// Token: 0x040017CA RID: 6090
		Gyro_Move,
		// Token: 0x040017CB RID: 6091
		Gyro_Pitch,
		// Token: 0x040017CC RID: 6092
		Gyro_Yaw,
		// Token: 0x040017CD RID: 6093
		Gyro_Roll,
		// Token: 0x040017CE RID: 6094
		PS4_X,
		// Token: 0x040017CF RID: 6095
		PS4_Circle,
		// Token: 0x040017D0 RID: 6096
		PS4_Triangle,
		// Token: 0x040017D1 RID: 6097
		PS4_Square,
		// Token: 0x040017D2 RID: 6098
		PS4_LeftBumper,
		// Token: 0x040017D3 RID: 6099
		PS4_RightBumper,
		// Token: 0x040017D4 RID: 6100
		PS4_Options,
		// Token: 0x040017D5 RID: 6101
		PS4_Share,
		// Token: 0x040017D6 RID: 6102
		PS4_LeftPad_Touch,
		// Token: 0x040017D7 RID: 6103
		PS4_LeftPad_Swipe,
		// Token: 0x040017D8 RID: 6104
		PS4_LeftPad_Click,
		// Token: 0x040017D9 RID: 6105
		PS4_LeftPad_DPadNorth,
		// Token: 0x040017DA RID: 6106
		PS4_LeftPad_DPadSouth,
		// Token: 0x040017DB RID: 6107
		PS4_LeftPad_DPadWest,
		// Token: 0x040017DC RID: 6108
		PS4_LeftPad_DPadEast,
		// Token: 0x040017DD RID: 6109
		PS4_RightPad_Touch,
		// Token: 0x040017DE RID: 6110
		PS4_RightPad_Swipe,
		// Token: 0x040017DF RID: 6111
		PS4_RightPad_Click,
		// Token: 0x040017E0 RID: 6112
		PS4_RightPad_DPadNorth,
		// Token: 0x040017E1 RID: 6113
		PS4_RightPad_DPadSouth,
		// Token: 0x040017E2 RID: 6114
		PS4_RightPad_DPadWest,
		// Token: 0x040017E3 RID: 6115
		PS4_RightPad_DPadEast,
		// Token: 0x040017E4 RID: 6116
		PS4_CenterPad_Touch,
		// Token: 0x040017E5 RID: 6117
		PS4_CenterPad_Swipe,
		// Token: 0x040017E6 RID: 6118
		PS4_CenterPad_Click,
		// Token: 0x040017E7 RID: 6119
		PS4_CenterPad_DPadNorth,
		// Token: 0x040017E8 RID: 6120
		PS4_CenterPad_DPadSouth,
		// Token: 0x040017E9 RID: 6121
		PS4_CenterPad_DPadWest,
		// Token: 0x040017EA RID: 6122
		PS4_CenterPad_DPadEast,
		// Token: 0x040017EB RID: 6123
		PS4_LeftTrigger_Pull,
		// Token: 0x040017EC RID: 6124
		PS4_LeftTrigger_Click,
		// Token: 0x040017ED RID: 6125
		PS4_RightTrigger_Pull,
		// Token: 0x040017EE RID: 6126
		PS4_RightTrigger_Click,
		// Token: 0x040017EF RID: 6127
		PS4_LeftStick_Move,
		// Token: 0x040017F0 RID: 6128
		PS4_LeftStick_Click,
		// Token: 0x040017F1 RID: 6129
		PS4_LeftStick_DPadNorth,
		// Token: 0x040017F2 RID: 6130
		PS4_LeftStick_DPadSouth,
		// Token: 0x040017F3 RID: 6131
		PS4_LeftStick_DPadWest,
		// Token: 0x040017F4 RID: 6132
		PS4_LeftStick_DPadEast,
		// Token: 0x040017F5 RID: 6133
		PS4_RightStick_Move,
		// Token: 0x040017F6 RID: 6134
		PS4_RightStick_Click,
		// Token: 0x040017F7 RID: 6135
		PS4_RightStick_DPadNorth,
		// Token: 0x040017F8 RID: 6136
		PS4_RightStick_DPadSouth,
		// Token: 0x040017F9 RID: 6137
		PS4_RightStick_DPadWest,
		// Token: 0x040017FA RID: 6138
		PS4_RightStick_DPadEast,
		// Token: 0x040017FB RID: 6139
		PS4_DPad_North,
		// Token: 0x040017FC RID: 6140
		PS4_DPad_South,
		// Token: 0x040017FD RID: 6141
		PS4_DPad_West,
		// Token: 0x040017FE RID: 6142
		PS4_DPad_East,
		// Token: 0x040017FF RID: 6143
		PS4_Gyro_Move,
		// Token: 0x04001800 RID: 6144
		PS4_Gyro_Pitch,
		// Token: 0x04001801 RID: 6145
		PS4_Gyro_Yaw,
		// Token: 0x04001802 RID: 6146
		PS4_Gyro_Roll,
		// Token: 0x04001803 RID: 6147
		XBoxOne_A,
		// Token: 0x04001804 RID: 6148
		XBoxOne_B,
		// Token: 0x04001805 RID: 6149
		XBoxOne_X,
		// Token: 0x04001806 RID: 6150
		XBoxOne_Y,
		// Token: 0x04001807 RID: 6151
		XBoxOne_LeftBumper,
		// Token: 0x04001808 RID: 6152
		XBoxOne_RightBumper,
		// Token: 0x04001809 RID: 6153
		XBoxOne_Menu,
		// Token: 0x0400180A RID: 6154
		XBoxOne_View,
		// Token: 0x0400180B RID: 6155
		XBoxOne_LeftTrigger_Pull,
		// Token: 0x0400180C RID: 6156
		XBoxOne_LeftTrigger_Click,
		// Token: 0x0400180D RID: 6157
		XBoxOne_RightTrigger_Pull,
		// Token: 0x0400180E RID: 6158
		XBoxOne_RightTrigger_Click,
		// Token: 0x0400180F RID: 6159
		XBoxOne_LeftStick_Move,
		// Token: 0x04001810 RID: 6160
		XBoxOne_LeftStick_Click,
		// Token: 0x04001811 RID: 6161
		XBoxOne_LeftStick_DPadNorth,
		// Token: 0x04001812 RID: 6162
		XBoxOne_LeftStick_DPadSouth,
		// Token: 0x04001813 RID: 6163
		XBoxOne_LeftStick_DPadWest,
		// Token: 0x04001814 RID: 6164
		XBoxOne_LeftStick_DPadEast,
		// Token: 0x04001815 RID: 6165
		XBoxOne_RightStick_Move,
		// Token: 0x04001816 RID: 6166
		XBoxOne_RightStick_Click,
		// Token: 0x04001817 RID: 6167
		XBoxOne_RightStick_DPadNorth,
		// Token: 0x04001818 RID: 6168
		XBoxOne_RightStick_DPadSouth,
		// Token: 0x04001819 RID: 6169
		XBoxOne_RightStick_DPadWest,
		// Token: 0x0400181A RID: 6170
		XBoxOne_RightStick_DPadEast,
		// Token: 0x0400181B RID: 6171
		XBoxOne_DPad_North,
		// Token: 0x0400181C RID: 6172
		XBoxOne_DPad_South,
		// Token: 0x0400181D RID: 6173
		XBoxOne_DPad_West,
		// Token: 0x0400181E RID: 6174
		XBoxOne_DPad_East,
		// Token: 0x0400181F RID: 6175
		XBox360_A,
		// Token: 0x04001820 RID: 6176
		XBox360_B,
		// Token: 0x04001821 RID: 6177
		XBox360_X,
		// Token: 0x04001822 RID: 6178
		XBox360_Y,
		// Token: 0x04001823 RID: 6179
		XBox360_LeftBumper,
		// Token: 0x04001824 RID: 6180
		XBox360_RightBumper,
		// Token: 0x04001825 RID: 6181
		XBox360_Start,
		// Token: 0x04001826 RID: 6182
		XBox360_Back,
		// Token: 0x04001827 RID: 6183
		XBox360_LeftTrigger_Pull,
		// Token: 0x04001828 RID: 6184
		XBox360_LeftTrigger_Click,
		// Token: 0x04001829 RID: 6185
		XBox360_RightTrigger_Pull,
		// Token: 0x0400182A RID: 6186
		XBox360_RightTrigger_Click,
		// Token: 0x0400182B RID: 6187
		XBox360_LeftStick_Move,
		// Token: 0x0400182C RID: 6188
		XBox360_LeftStick_Click,
		// Token: 0x0400182D RID: 6189
		XBox360_LeftStick_DPadNorth,
		// Token: 0x0400182E RID: 6190
		XBox360_LeftStick_DPadSouth,
		// Token: 0x0400182F RID: 6191
		XBox360_LeftStick_DPadWest,
		// Token: 0x04001830 RID: 6192
		XBox360_LeftStick_DPadEast,
		// Token: 0x04001831 RID: 6193
		XBox360_RightStick_Move,
		// Token: 0x04001832 RID: 6194
		XBox360_RightStick_Click,
		// Token: 0x04001833 RID: 6195
		XBox360_RightStick_DPadNorth,
		// Token: 0x04001834 RID: 6196
		XBox360_RightStick_DPadSouth,
		// Token: 0x04001835 RID: 6197
		XBox360_RightStick_DPadWest,
		// Token: 0x04001836 RID: 6198
		XBox360_RightStick_DPadEast,
		// Token: 0x04001837 RID: 6199
		XBox360_DPad_North,
		// Token: 0x04001838 RID: 6200
		XBox360_DPad_South,
		// Token: 0x04001839 RID: 6201
		XBox360_DPad_West,
		// Token: 0x0400183A RID: 6202
		XBox360_DPad_East,
		// Token: 0x0400183B RID: 6203
		SteamV2_A,
		// Token: 0x0400183C RID: 6204
		SteamV2_B,
		// Token: 0x0400183D RID: 6205
		SteamV2_X,
		// Token: 0x0400183E RID: 6206
		SteamV2_Y,
		// Token: 0x0400183F RID: 6207
		SteamV2_LeftBumper,
		// Token: 0x04001840 RID: 6208
		SteamV2_RightBumper,
		// Token: 0x04001841 RID: 6209
		SteamV2_LeftGrip,
		// Token: 0x04001842 RID: 6210
		SteamV2_RightGrip,
		// Token: 0x04001843 RID: 6211
		SteamV2_LeftGrip_Upper,
		// Token: 0x04001844 RID: 6212
		SteamV2_RightGrip_Upper,
		// Token: 0x04001845 RID: 6213
		SteamV2_LeftBumper_Pressure,
		// Token: 0x04001846 RID: 6214
		SteamV2_RightBumper_Pressure,
		// Token: 0x04001847 RID: 6215
		SteamV2_LeftGrip_Pressure,
		// Token: 0x04001848 RID: 6216
		SteamV2_RightGrip_Pressure,
		// Token: 0x04001849 RID: 6217
		SteamV2_LeftGrip_Upper_Pressure,
		// Token: 0x0400184A RID: 6218
		SteamV2_RightGrip_Upper_Pressure,
		// Token: 0x0400184B RID: 6219
		SteamV2_Start,
		// Token: 0x0400184C RID: 6220
		SteamV2_Back,
		// Token: 0x0400184D RID: 6221
		SteamV2_LeftPad_Touch,
		// Token: 0x0400184E RID: 6222
		SteamV2_LeftPad_Swipe,
		// Token: 0x0400184F RID: 6223
		SteamV2_LeftPad_Click,
		// Token: 0x04001850 RID: 6224
		SteamV2_LeftPad_Pressure,
		// Token: 0x04001851 RID: 6225
		SteamV2_LeftPad_DPadNorth,
		// Token: 0x04001852 RID: 6226
		SteamV2_LeftPad_DPadSouth,
		// Token: 0x04001853 RID: 6227
		SteamV2_LeftPad_DPadWest,
		// Token: 0x04001854 RID: 6228
		SteamV2_LeftPad_DPadEast,
		// Token: 0x04001855 RID: 6229
		SteamV2_RightPad_Touch,
		// Token: 0x04001856 RID: 6230
		SteamV2_RightPad_Swipe,
		// Token: 0x04001857 RID: 6231
		SteamV2_RightPad_Click,
		// Token: 0x04001858 RID: 6232
		SteamV2_RightPad_Pressure,
		// Token: 0x04001859 RID: 6233
		SteamV2_RightPad_DPadNorth,
		// Token: 0x0400185A RID: 6234
		SteamV2_RightPad_DPadSouth,
		// Token: 0x0400185B RID: 6235
		SteamV2_RightPad_DPadWest,
		// Token: 0x0400185C RID: 6236
		SteamV2_RightPad_DPadEast,
		// Token: 0x0400185D RID: 6237
		SteamV2_LeftTrigger_Pull,
		// Token: 0x0400185E RID: 6238
		SteamV2_LeftTrigger_Click,
		// Token: 0x0400185F RID: 6239
		SteamV2_RightTrigger_Pull,
		// Token: 0x04001860 RID: 6240
		SteamV2_RightTrigger_Click,
		// Token: 0x04001861 RID: 6241
		SteamV2_LeftStick_Move,
		// Token: 0x04001862 RID: 6242
		SteamV2_LeftStick_Click,
		// Token: 0x04001863 RID: 6243
		SteamV2_LeftStick_DPadNorth,
		// Token: 0x04001864 RID: 6244
		SteamV2_LeftStick_DPadSouth,
		// Token: 0x04001865 RID: 6245
		SteamV2_LeftStick_DPadWest,
		// Token: 0x04001866 RID: 6246
		SteamV2_LeftStick_DPadEast,
		// Token: 0x04001867 RID: 6247
		SteamV2_Gyro_Move,
		// Token: 0x04001868 RID: 6248
		SteamV2_Gyro_Pitch,
		// Token: 0x04001869 RID: 6249
		SteamV2_Gyro_Yaw,
		// Token: 0x0400186A RID: 6250
		SteamV2_Gyro_Roll,
		// Token: 0x0400186B RID: 6251
		Count
	}
}
