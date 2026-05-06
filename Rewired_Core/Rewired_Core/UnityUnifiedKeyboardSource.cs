using System;
using Rewired.Data.Mapping;
using Rewired.Interfaces;

namespace Rewired
{
	// Token: 0x020000E9 RID: 233
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class UnityUnifiedKeyboardSource : IDisposable, IGetSetEnabled, IUnifiedKeyboardSource
	{
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00017460 File Offset: 0x00015660
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00017468 File Offset: 0x00015668
		public bool enabled
		{
			get
			{
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				if (this.rxtlvrHnUnMbylxERfREDYZtKkxg == value)
				{
					return;
				}
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
				this.Clear();
				ThreadSafeUnityInput.keyboard.Monitor(value);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0001748C File Offset: 0x0001568C
		public InputSource inputSource
		{
			get
			{
				return InputSource.UnityKeyboardAndMouse;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x00017490 File Offset: 0x00015690
		public HardwareControllerMap_Game hardwareMap
		{
			get
			{
				if (UnityUnifiedKeyboardSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA == null)
				{
					UnityUnifiedKeyboardSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA = UnityUnifiedKeyboardSource.YOyCoaiHqxsFaAlGTcCWdSheDIJIb();
				}
				return UnityUnifiedKeyboardSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00012C57 File Offset: 0x00010E57
		public int buttonCount
		{
			get
			{
				return 132;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0001534B File Offset: 0x0001354B
		public Controller.Extension controllerExtension
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000174A8 File Offset: 0x000156A8
		public UnityUnifiedKeyboardSource()
		{
			this.enabled = true;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000174B7 File Offset: 0x000156B7
		public void UpdateInputData(ControllerDataUpdater dataUpdater)
		{
			if (!this.rxtlvrHnUnMbylxERfREDYZtKkxg)
			{
				return;
			}
			ThreadSafeUnityInput.keyboard.GetKeyValues(dataUpdater.buttonValues);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00011D31 File Offset: 0x0000FF31
		public void Clear()
		{
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000484D0 File Offset: 0x000466D0
		private static HardwareControllerMap_Game YOyCoaiHqxsFaAlGTcCWdSheDIJIb()
		{
			ControllerElementIdentifier[] array = new ControllerElementIdentifier[132];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new ControllerElementIdentifier(i, Consts.keyboardKeyNames[i], Consts.keyboardKeyNames[i], string.Empty, ControllerElementType.Button, true);
			}
			int[] array2 = new int[132];
			for (int j = 0; j < 132; j++)
			{
				array2[j] = array[j].id;
			}
			HardwareButtonInfo[] array3 = new HardwareButtonInfo[132];
			for (int k = 0; k < 132; k++)
			{
				array3[k] = new HardwareButtonInfo();
			}
			return new HardwareControllerMap_Game("Keyboard", default(HardwareControllerMapIdentifier), array, array2, new int[0], new AxisCalibrationData[0], new AxisRange[0], new HardwareAxisInfo[0], array3, null);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000174D2 File Offset: 0x000156D2
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000485A0 File Offset: 0x000467A0
		~UnityUnifiedKeyboardSource()
		{
			this.Dispose(false);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000174E1 File Offset: 0x000156E1
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing && this.rxtlvrHnUnMbylxERfREDYZtKkxg)
			{
				ThreadSafeUnityInput.keyboard.Monitor(false);
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00017509 File Offset: 0x00015709
		public static ControllerElementType GetHardwareElementType(int elementIdentifierId)
		{
			if (UnityUnifiedKeyboardSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA == null)
			{
				UnityUnifiedKeyboardSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA = UnityUnifiedKeyboardSource.YOyCoaiHqxsFaAlGTcCWdSheDIJIb();
			}
			return UnityUnifiedKeyboardSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA.GetElementType(elementIdentifierId);
		}

		// Token: 0x04000612 RID: 1554
		private const int RfajnNvMMoSEWFoqHmimCwnFpkOI = 132;

		// Token: 0x04000613 RID: 1555
		private static HardwareControllerMap_Game IpPXTywmqKqMQzKOUhMXGgIhIVfWA;

		// Token: 0x04000614 RID: 1556
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x04000615 RID: 1557
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
