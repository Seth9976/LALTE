using System;
using Rewired.Utils.Classes.Data;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000496 RID: 1174
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class LowLevelInputEventQueue : IDisposable
	{
		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x00032633 File Offset: 0x00030833
		public int Count
		{
			get
			{
				return this.xDtfOOgscmqLGjKCutQdsGaJPKhM.BytesInBuffer / this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002F4E RID: 12110 RVA: 0x00032647 File Offset: 0x00030847
		public int Capacity
		{
			get
			{
				return this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
		}

		// Token: 0x17000A40 RID: 2624
		public LowLevelInputEvent this[int index]
		{
			get
			{
				return new LowLevelInputEvent(this.xDtfOOgscmqLGjKCutQdsGaJPKhM.GetPointerFromReadPosition(index * this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq), this.BZVSKUJVRdfoDJCddaZACisreGWS, this.hgqYhFLxgucdgoKhjEtPwOXlDpvT, this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn);
			}
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000B5084 File Offset: 0x000B3284
		public LowLevelInputEventQueue(int A_1, int A_2, int A_3, int A_4)
		{
			this.bNvVsHFioErMByZsarmsYkrJbJBJA = A_1;
			this.BZVSKUJVRdfoDJCddaZACisreGWS = A_2;
			this.hgqYhFLxgucdgoKhjEtPwOXlDpvT = A_3;
			this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn = A_4;
			this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq = LowLevelInputEvent.GetReportSize(A_2, A_3, A_4);
			this.xDtfOOgscmqLGjKCutQdsGaJPKhM = new NativeRingBuffer(this.bNvVsHFioErMByZsarmsYkrJbJBJA * this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq);
			this.whFGwdaQxqNytGqeSXNXGJdxgrDiA = new LowLevelInputEvent(IntPtr.Zero, this.BZVSKUJVRdfoDJCddaZACisreGWS, this.hgqYhFLxgucdgoKhjEtPwOXlDpvT, A_4);
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000B50FC File Offset: 0x000B32FC
		public LowLevelInputEvent CreateEvent()
		{
			uint num;
			IntPtr intPtr = this.xDtfOOgscmqLGjKCutQdsGaJPKhM.Allocate(this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq, false, out num);
			LowLevelInputEvent lowLevelInputEvent = new LowLevelInputEvent(intPtr, this.BZVSKUJVRdfoDJCddaZACisreGWS, this.hgqYhFLxgucdgoKhjEtPwOXlDpvT, this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn);
			lowLevelInputEvent.SetId(this.lPHPOugRmnHFnxkIgcEBEXpVNKFA = MiscTools.Tick(this.lPHPOugRmnHFnxkIgcEBEXpVNKFA));
			return lowLevelInputEvent;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000B5154 File Offset: 0x000B3354
		public int FindNextIndex(uint id)
		{
			int num = this.xDtfOOgscmqLGjKCutQdsGaJPKhM.BytesInBuffer / this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq;
			if (num == 0)
			{
				return -1;
			}
			this.whFGwdaQxqNytGqeSXNXGJdxgrDiA._buffer = this.xDtfOOgscmqLGjKCutQdsGaJPKhM.GetPointerFromReadPosition(0);
			uint num2 = this.whFGwdaQxqNytGqeSXNXGJdxgrDiA.GetId();
			int num3 = 0;
			if (MiscTools.IsTickNewer(id, num2))
			{
				num3 = (int)MiscTools.TickDifference(id, num2) + 1;
				num2 = MiscTools.Tick(id);
			}
			for (int i = num3; i < num; i++)
			{
				if (MiscTools.IsTickNewer(num2, id))
				{
					return i;
				}
				num2 = MiscTools.Tick(num2);
			}
			return -1;
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000B51DC File Offset: 0x000B33DC
		public bool TryGetNext(int index, out LowLevelInputEvent @event)
		{
			if (index < 0 || index >= this.xDtfOOgscmqLGjKCutQdsGaJPKhM.BytesInBuffer / this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq)
			{
				@event = default(LowLevelInputEvent);
				return false;
			}
			@event = new LowLevelInputEvent(this.xDtfOOgscmqLGjKCutQdsGaJPKhM.GetPointerFromReadPosition(index * this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq), this.BZVSKUJVRdfoDJCddaZACisreGWS, this.hgqYhFLxgucdgoKhjEtPwOXlDpvT, this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn);
			return true;
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x0003267B File Offset: 0x0003087B
		public void Clear()
		{
			this.xDtfOOgscmqLGjKCutQdsGaJPKhM.Reset();
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x00032688 File Offset: 0x00030888
		public void CopyAllFrom(LowLevelInputEventQueue other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			this.xDtfOOgscmqLGjKCutQdsGaJPKhM.CopyFrom(other.xDtfOOgscmqLGjKCutQdsGaJPKhM);
			this.lPHPOugRmnHFnxkIgcEBEXpVNKFA = other.lPHPOugRmnHFnxkIgcEBEXpVNKFA;
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000B523C File Offset: 0x000B343C
		public void CopyNewEventsFrom(LowLevelInputEventQueue other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			int count = this.Count;
			int count2 = other.Count;
			if (count2 == 0)
			{
				return;
			}
			if (count == 0)
			{
				this.CopyAllFrom(other);
				return;
			}
			uint id = new LowLevelInputEvent(this.xDtfOOgscmqLGjKCutQdsGaJPKhM.GetPointerFromReadPosition((count - 1) * this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq), this.BZVSKUJVRdfoDJCddaZACisreGWS, this.hgqYhFLxgucdgoKhjEtPwOXlDpvT, this.uSXGNsWIxLtPhHmzcLBlXfvgXgdn).GetId();
			int num = other.FindNextIndex(id);
			if (num < 0)
			{
				return;
			}
			int num2 = count2 - num;
			if (num2 == 0)
			{
				return;
			}
			for (int i = 0; i < num2; i++)
			{
				uint num3;
				IntPtr intPtr = this.xDtfOOgscmqLGjKCutQdsGaJPKhM.Allocate(this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq, false, out num3);
				other.xDtfOOgscmqLGjKCutQdsGaJPKhM.RandomRead(intPtr, this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq, this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq, other.xDtfOOgscmqLGjKCutQdsGaJPKhM.GetOffsetFromReadPosition((num + i) * this.IIVhsUxAIrGQrEQLxGjOtWNzNCuq));
			}
			this.lPHPOugRmnHFnxkIgcEBEXpVNKFA = other.lPHPOugRmnHFnxkIgcEBEXpVNKFA;
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x000326B5 File Offset: 0x000308B5
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x000B5324 File Offset: 0x000B3524
		~LowLevelInputEventQueue()
		{
			this.Dispose(false);
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x000326C4 File Offset: 0x000308C4
		protected void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				this.xDtfOOgscmqLGjKCutQdsGaJPKhM.Dispose();
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x04001BEE RID: 7150
		private LowLevelInputEvent whFGwdaQxqNytGqeSXNXGJdxgrDiA;

		// Token: 0x04001BEF RID: 7151
		private readonly NativeRingBuffer xDtfOOgscmqLGjKCutQdsGaJPKhM;

		// Token: 0x04001BF0 RID: 7152
		private readonly int BZVSKUJVRdfoDJCddaZACisreGWS;

		// Token: 0x04001BF1 RID: 7153
		private readonly int hgqYhFLxgucdgoKhjEtPwOXlDpvT;

		// Token: 0x04001BF2 RID: 7154
		private readonly int uSXGNsWIxLtPhHmzcLBlXfvgXgdn;

		// Token: 0x04001BF3 RID: 7155
		private readonly int IIVhsUxAIrGQrEQLxGjOtWNzNCuq;

		// Token: 0x04001BF4 RID: 7156
		private readonly int bNvVsHFioErMByZsarmsYkrJbJBJA;

		// Token: 0x04001BF5 RID: 7157
		private uint lPHPOugRmnHFnxkIgcEBEXpVNKFA;

		// Token: 0x04001BF6 RID: 7158
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
