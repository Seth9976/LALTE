using System;
using System.Runtime.CompilerServices;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000EA RID: 234
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class UnityUnifiedMouseSource : IDisposable, IGetSetEnabled, IUnifiedMouseSource
	{
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00017527 File Offset: 0x00015727
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x0001752F File Offset: 0x0001572F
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
				ThreadSafeUnityInput.mouse.Monitor(value);
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0001748C File Offset: 0x0001568C
		public InputSource inputSource
		{
			get
			{
				return InputSource.UnityKeyboardAndMouse;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00017553 File Offset: 0x00015753
		public HardwareControllerMap_Game hardwareMap
		{
			get
			{
				if (UnityUnifiedMouseSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA == null)
				{
					UnityUnifiedMouseSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA = UnityUnifiedMouseSource.YOyCoaiHqxsFaAlGTcCWdSheDIJIb();
				}
				return UnityUnifiedMouseSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0001756B File Offset: 0x0001576B
		public int buttonCount
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0001756E File Offset: 0x0001576E
		public int axisCount
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x000485D0 File Offset: 0x000467D0
		public Vector2 mousePosition
		{
			get
			{
				if (!this.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					return default(Vector2);
				}
				return ThreadSafeUnityInput.mouse.mousePosition;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0001534B File Offset: 0x0001354B
		public Controller.Extension controllerExtension
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00048600 File Offset: 0x00046800
		public UnityUnifiedMouseSource()
		{
			this.SWpKhPyOJAQFCSpBqpicxdJecbYn = new UpdateLoopDataSet<UnityUnifiedMouseSource.uIJzLPGICatiUPURWcnwWDsSpIVo>(ReInput.configVars.updateLoop, new Func<UnityUnifiedMouseSource.uIJzLPGICatiUPURWcnwWDsSpIVo>(UnityUnifiedMouseSource.wtaHyBPgIVeHJEeTTJKiIjOkxLESA.<>9.ZTmFaJsknNRaFuPvVcQKjljcqeFvA));
			this.BboDsGbtuyrKOYSUIdspqGNSeJmn = new float[4];
			this.bzhrysPEAbQNMufkybSSbkwyWCzz = new bool[7];
			this.enabled = true;
			ReInput.UpdateEndedEvent += new Action<UpdateLoopType>(this.WZLsUwyKgVDuiDQbxxdUQwIyOBFG);
			ReInput.EarlyUpdateEvent += new Action(this.QpbIpcgkILdItJCnRcnSHXYnvDdZ);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00017571 File Offset: 0x00015771
		public void UpdateInputData(ControllerDataUpdater dataUpdater)
		{
			this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Get(ReInput.currentUpdateLoop).jCwzftLkFiKbyGQvUdeoeNZafBvI(dataUpdater);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00048688 File Offset: 0x00046888
		public void Clear()
		{
			int count = this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Count;
			for (int i = 0; i < count; i++)
			{
				this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Get(i).XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x000486C0 File Offset: 0x000468C0
		private void QpbIpcgkILdItJCnRcnSHXYnvDdZ()
		{
			if (!this.rxtlvrHnUnMbylxERfREDYZtKkxg)
			{
				return;
			}
			ThreadSafeUnityInput.mouse.GetAxisRawValues(this.BboDsGbtuyrKOYSUIdspqGNSeJmn);
			ThreadSafeUnityInput.mouse.GetButtonValues(this.bzhrysPEAbQNMufkybSSbkwyWCzz);
			int count = this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Count;
			for (int i = 0; i < count; i++)
			{
				this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Get(i).bzrBegZUJPhQlqXHdgIdiYRcfMdJ(this.bzhrysPEAbQNMufkybSSbkwyWCzz, this.BboDsGbtuyrKOYSUIdspqGNSeJmn);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00017589 File Offset: 0x00015789
		private void WZLsUwyKgVDuiDQbxxdUQwIyOBFG(UpdateLoopType A_1)
		{
			this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Get(A_1).CHTBpSHyarXqqiKxFonOZtBSKxot();
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0004872C File Offset: 0x0004692C
		private static HardwareControllerMap_Game YOyCoaiHqxsFaAlGTcCWdSheDIJIb()
		{
			ControllerElementIdentifier[] array = new ControllerElementIdentifier[Consts.unityUnifiedMouseElementIdentifiers.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new ControllerElementIdentifier(Consts.unityUnifiedMouseElementIdentifiers[i]);
			}
			int[] array2 = new int[7];
			int[] array3 = new int[4];
			int num = 0;
			int num2 = 0;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].elementType == ControllerElementType.Axis)
				{
					array3[num2++] = array[j].id;
				}
				else if (array[j].elementType == ControllerElementType.Button)
				{
					array2[num++] = array[j].id;
				}
			}
			AxisCalibrationData[] array4 = new AxisCalibrationData[4];
			AxisRange[] array5 = new AxisRange[4];
			HardwareAxisInfo[] array6 = new HardwareAxisInfo[4];
			HardwareButtonInfo[] array7 = new HardwareButtonInfo[7];
			for (int k = 0; k < 4; k++)
			{
				array4[k] = AxisCalibrationData.Raw;
				array5[k] = AxisRange.Full;
				float num3;
				if (k <= 1)
				{
					num3 = 100f;
				}
				else
				{
					num3 = 2f;
				}
				array6[k] = new HardwareAxisInfo(AxisCoordinateMode.Relative, false, num3, SpecialAxisType.None);
			}
			for (int l = 0; l < 7; l++)
			{
				array7[l] = new HardwareButtonInfo();
			}
			return new HardwareControllerMap_Game("Mouse", default(HardwareControllerMapIdentifier), array, array2, array3, array4, array5, array6, array7, null);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0001759C File Offset: 0x0001579C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00048874 File Offset: 0x00046A74
		~UnityUnifiedMouseSource()
		{
			this.Dispose(false);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x000488A4 File Offset: 0x00046AA4
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				if (this.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					ThreadSafeUnityInput.mouse.Monitor(false);
				}
				ReInput.UpdateEndedEvent -= new Action<UpdateLoopType>(this.WZLsUwyKgVDuiDQbxxdUQwIyOBFG);
				ReInput.EarlyUpdateEvent -= new Action(this.QpbIpcgkILdItJCnRcnSHXYnvDdZ);
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x000175AB File Offset: 0x000157AB
		public static ControllerElementType GetHardwareElementType(int elementIdentifierId)
		{
			if (UnityUnifiedMouseSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA == null)
			{
				UnityUnifiedMouseSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA = UnityUnifiedMouseSource.YOyCoaiHqxsFaAlGTcCWdSheDIJIb();
			}
			return UnityUnifiedMouseSource.IpPXTywmqKqMQzKOUhMXGgIhIVfWA.GetElementType(elementIdentifierId);
		}

		// Token: 0x04000616 RID: 1558
		private static HardwareControllerMap_Game IpPXTywmqKqMQzKOUhMXGgIhIVfWA;

		// Token: 0x04000617 RID: 1559
		private UpdateLoopDataSet<UnityUnifiedMouseSource.uIJzLPGICatiUPURWcnwWDsSpIVo> SWpKhPyOJAQFCSpBqpicxdJecbYn;

		// Token: 0x04000618 RID: 1560
		private float[] BboDsGbtuyrKOYSUIdspqGNSeJmn;

		// Token: 0x04000619 RID: 1561
		private bool[] bzhrysPEAbQNMufkybSSbkwyWCzz;

		// Token: 0x0400061A RID: 1562
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x0400061B RID: 1563
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

		// Token: 0x020000EB RID: 235
		private class uIJzLPGICatiUPURWcnwWDsSpIVo
		{
			// Token: 0x0600079E RID: 1950 RVA: 0x000175C9 File Offset: 0x000157C9
			public uIJzLPGICatiUPURWcnwWDsSpIVo(int A_1, int A_2)
			{
				this.bzhrysPEAbQNMufkybSSbkwyWCzz = new bool[A_1];
				this.BboDsGbtuyrKOYSUIdspqGNSeJmn = new float[A_2];
			}

			// Token: 0x0600079F RID: 1951 RVA: 0x000488FC File Offset: 0x00046AFC
			public void bzrBegZUJPhQlqXHdgIdiYRcfMdJ(bool[] A_1, float[] A_2)
			{
				Array.Copy(A_1, this.bzhrysPEAbQNMufkybSSbkwyWCzz, A_1.Length);
				for (int i = 0; i < this.BboDsGbtuyrKOYSUIdspqGNSeJmn.Length; i++)
				{
					this.BboDsGbtuyrKOYSUIdspqGNSeJmn[i] += A_2[i];
				}
			}

			// Token: 0x060007A0 RID: 1952 RVA: 0x000175E9 File Offset: 0x000157E9
			public void jCwzftLkFiKbyGQvUdeoeNZafBvI(ControllerDataUpdater A_1)
			{
				Array.Copy(this.BboDsGbtuyrKOYSUIdspqGNSeJmn, A_1.axisValues, this.BboDsGbtuyrKOYSUIdspqGNSeJmn.Length);
				Array.Copy(this.bzhrysPEAbQNMufkybSSbkwyWCzz, A_1.buttonValues, this.bzhrysPEAbQNMufkybSSbkwyWCzz.Length);
			}

			// Token: 0x060007A1 RID: 1953 RVA: 0x0001761D File Offset: 0x0001581D
			public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
			{
				Array.Clear(this.BboDsGbtuyrKOYSUIdspqGNSeJmn, 0, this.BboDsGbtuyrKOYSUIdspqGNSeJmn.Length);
				Array.Clear(this.bzhrysPEAbQNMufkybSSbkwyWCzz, 0, this.bzhrysPEAbQNMufkybSSbkwyWCzz.Length);
			}

			// Token: 0x060007A2 RID: 1954 RVA: 0x00017647 File Offset: 0x00015847
			public void CHTBpSHyarXqqiKxFonOZtBSKxot()
			{
				Array.Clear(this.BboDsGbtuyrKOYSUIdspqGNSeJmn, 0, this.BboDsGbtuyrKOYSUIdspqGNSeJmn.Length);
			}

			// Token: 0x0400061C RID: 1564
			private float[] BboDsGbtuyrKOYSUIdspqGNSeJmn;

			// Token: 0x0400061D RID: 1565
			private bool[] bzhrysPEAbQNMufkybSSbkwyWCzz;
		}

		// Token: 0x020000EC RID: 236
		[CompilerGenerated]
		[Serializable]
		private sealed class wtaHyBPgIVeHJEeTTJKiIjOkxLESA
		{
			// Token: 0x060007A5 RID: 1957 RVA: 0x00017669 File Offset: 0x00015869
			internal UnityUnifiedMouseSource.uIJzLPGICatiUPURWcnwWDsSpIVo ZTmFaJsknNRaFuPvVcQKjljcqeFvA()
			{
				return new UnityUnifiedMouseSource.uIJzLPGICatiUPURWcnwWDsSpIVo(7, 4);
			}

			// Token: 0x0400061E RID: 1566
			public static readonly UnityUnifiedMouseSource.wtaHyBPgIVeHJEeTTJKiIjOkxLESA <>9 = new UnityUnifiedMouseSource.wtaHyBPgIVeHJEeTTJKiIjOkxLESA();

			// Token: 0x0400061F RID: 1567
			public static Func<UnityUnifiedMouseSource.uIJzLPGICatiUPURWcnwWDsSpIVo> <>9__20_0;
		}
	}
}
