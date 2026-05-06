using System;
using System.Collections.Generic;
using Rewired.Interfaces;

namespace Rewired
{
	// Token: 0x02000030 RID: 48
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal class InputSourceWrapper<T> : IDisposable, IInputSource
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00012716 File Offset: 0x00010916
		public T source
		{
			get
			{
				return this.hMLncridNvodxaJbGlkcSYRGdtgb;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001271E File Offset: 0x0001091E
		public InputSourceWrapper(T A_1)
		{
			this.hMLncridNvodxaJbGlkcSYRGdtgb = A_1;
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060001D7 RID: 471 RVA: 0x0001272D File Offset: 0x0001092D
		// (remove) Token: 0x060001D8 RID: 472 RVA: 0x0001272D File Offset: 0x0001092D
		public event Action DeviceChangedEvent
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00011D31 File Offset: 0x0000FF31
		public void SystemDeviceConnected()
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00011D31 File Offset: 0x0000FF31
		public void SystemDeviceDisconnected()
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0001272D File Offset: 0x0001092D
		public void Update()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001272D File Offset: 0x0001092D
		public void UpdateDevices(UpdateLoopType updateLoop)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0001272D File Offset: 0x0001092D
		public void UpdateFinished()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001272D File Offset: 0x0001092D
		public IList<TJoy> GetJoysticks<TJoy>() where TJoy : class
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00012734 File Offset: 0x00010934
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0003A17C File Offset: 0x0003837C
		~InputSourceWrapper()
		{
			this.Dispose(false);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00012743 File Offset: 0x00010943
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x040000D3 RID: 211
		private T hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x040000D4 RID: 212
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
