using System;
using Rewired.ControllerExtensions;

namespace Rewired.HID.Drivers
{
	// Token: 0x02000204 RID: 516
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal interface IDriver_RailDriver : IControllerDriver, IHIDControllerExtension
	{
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060018F1 RID: 6385
		// (set) Token: 0x060018F2 RID: 6386
		bool SpeakerEnabled { get; set; }

		// Token: 0x060018F3 RID: 6387
		void SetLEDDisplay(int digitIndex, byte digitBitValues);

		// Token: 0x060018F4 RID: 6388
		void SetLEDDisplay(byte digit1BitValues, byte digit2BitValues, byte digit3BitValues);
	}
}
