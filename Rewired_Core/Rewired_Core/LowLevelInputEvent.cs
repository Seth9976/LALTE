using System;
using System.Runtime.InteropServices;

namespace Rewired
{
	// Token: 0x02000042 RID: 66
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal struct LowLevelInputEvent
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00012E7C File Offset: 0x0001107C
		public bool isValid
		{
			get
			{
				return this._buffer != IntPtr.Zero;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00012E8E File Offset: 0x0001108E
		public int buttonCount
		{
			get
			{
				return this.BZVSKUJVRdfoDJCddaZACisreGWS;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00012E96 File Offset: 0x00011096
		public int axisCount
		{
			get
			{
				return this.hgqYhFLxgucdgoKhjEtPwOXlDpvT;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00012E9E File Offset: 0x0001109E
		public int byteIndex_axesStart
		{
			get
			{
				return this.qShkErsuZmwXMuGkdZwTcavbxohK;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00012EA6 File Offset: 0x000110A6
		public int byteIndex_buttonsStart
		{
			get
			{
				return this.CagtmSIINeNxOWHIwuwjkgzggkqo;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00012EAE File Offset: 0x000110AE
		public int byteIndex_hatsStart
		{
			get
			{
				return this.OfxbrrAkBTGWGguKaUtOWLubyUgWB;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0003AF68 File Offset: 0x00039168
		public LowLevelInputEvent(IntPtr A_1, int A_2, int A_3, int A_4)
		{
			if (A_2 == 0 && A_3 == 0)
			{
				throw new ArgumentOutOfRangeException("No elements defined in event.");
			}
			this._buffer = A_1;
			this.BZVSKUJVRdfoDJCddaZACisreGWS = A_2;
			this.hgqYhFLxgucdgoKhjEtPwOXlDpvT = A_3;
			this.CagtmSIINeNxOWHIwuwjkgzggkqo = 12;
			this.qShkErsuZmwXMuGkdZwTcavbxohK = this.CagtmSIINeNxOWHIwuwjkgzggkqo + ((A_2 > 0) ? (((A_2 - 1) / 32 + 1) * 4) : 0);
			this.OfxbrrAkBTGWGguKaUtOWLubyUgWB = this.qShkErsuZmwXMuGkdZwTcavbxohK + A_3 * 4;
			this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj = LowLevelInputEvent.GetReportSize(A_2, A_3, A_4);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00012EB6 File Offset: 0x000110B6
		public void SetButtonsBitMask(int bitMask, int startButtonIndex)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return;
			}
			if (startButtonIndex % 32 != 0)
			{
				throw new Exception("startIndex must be divisible by 32.");
			}
			Marshal.WriteInt32(this._buffer, this.CagtmSIINeNxOWHIwuwjkgzggkqo + startButtonIndex / 4, bitMask);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00012EE9 File Offset: 0x000110E9
		public void SetAxisValue(int index, float value)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return;
			}
			Marshal.WriteInt32(this._buffer, this.qShkErsuZmwXMuGkdZwTcavbxohK + index * 4, new XgJzKnOlumeWLmnAuBreoQTAqnER(value).kWBBvspTkqNWHItPuqXqdilfVjYE);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00012F15 File Offset: 0x00011115
		public void SetId(uint id)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return;
			}
			Marshal.WriteInt32(this._buffer, 0, (int)id);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00012F2E File Offset: 0x0001112E
		public void SetTimestamp(double value)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return;
			}
			Marshal.WriteInt64(this._buffer, 4, new QmRddWtMIjGPtVtrsftyLeUiVojR(value).UzEgDKBLjRnLVplzudfCChJKWovrB);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0003AFE0 File Offset: 0x000391E0
		public bool GetButtonValue(int index)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return false;
			}
			if (this.buttonCount == 0)
			{
				return false;
			}
			int num = index / 32;
			int num2 = (index - num * 32) / 8;
			int num3 = index % 8;
			return ((int)Marshal.ReadByte(this._buffer, this.CagtmSIINeNxOWHIwuwjkgzggkqo + num * 4 + num2) & (1 << num3)) != 0;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00012F51 File Offset: 0x00011151
		public int GetButtonsBitMask(int startButtonIndex)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return 0;
			}
			if (startButtonIndex % 32 != 0)
			{
				throw new Exception("startIndex must be divisible by 32.");
			}
			return Marshal.ReadInt32(this._buffer, this.CagtmSIINeNxOWHIwuwjkgzggkqo + startButtonIndex / 4);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00012F84 File Offset: 0x00011184
		public float GetAxisValue(int index)
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return 0f;
			}
			return new XgJzKnOlumeWLmnAuBreoQTAqnER(Marshal.ReadInt32(this._buffer, this.qShkErsuZmwXMuGkdZwTcavbxohK + index * 4)).pXQKmCrGltfPCKKtMpLLFtkibZDkc;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00012FB4 File Offset: 0x000111B4
		public uint GetId()
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return 0U;
			}
			return (uint)Marshal.ReadInt32(this._buffer, 0);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00012FCD File Offset: 0x000111CD
		public double GetTimestamp()
		{
			if (this.wnlIYmwYHnAkWPIrQzWtlaMXTjgj <= 0)
			{
				return 0.0;
			}
			return new QmRddWtMIjGPtVtrsftyLeUiVojR(Marshal.ReadInt64(this._buffer, 4)).gknhhrQvHOCeFmTypOiBvllheQqEA;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00012FF8 File Offset: 0x000111F8
		public static int GetReportSize(int buttonCount, int axisCount, int hatCount)
		{
			return 12 + ((buttonCount > 0) ? (((buttonCount - 1) / 32 + 1) * 4) : 0) + axisCount * 4 + hatCount * 4;
		}

		// Token: 0x04000122 RID: 290
		private const int wXzEvJcRFvSRMfTxaAJGFfoRGsLLB = 4;

		// Token: 0x04000123 RID: 291
		private const int GqiTWnxSZAKhgHVVBmPYSUNuJYUN = 8;

		// Token: 0x04000124 RID: 292
		private const int VyUZccLpIycNfIHESpOtIGRTnoBUA = 12;

		// Token: 0x04000125 RID: 293
		public const int buttonsPerPage = 32;

		// Token: 0x04000126 RID: 294
		public const int bytesPerButtonPage = 4;

		// Token: 0x04000127 RID: 295
		private const int yDZVSFCROyGRZDpaNpuBOnxWtGik = 4;

		// Token: 0x04000128 RID: 296
		private const int ZTiFkbKBMdJTAAqnGMfhPsMnWKbYB = 4;

		// Token: 0x04000129 RID: 297
		public const int byteIndex_id = 0;

		// Token: 0x0400012A RID: 298
		public const int byteIndex_timestamp = 4;

		// Token: 0x0400012B RID: 299
		public const int byteIndex_elementsStart = 12;

		// Token: 0x0400012C RID: 300
		public IntPtr _buffer;

		// Token: 0x0400012D RID: 301
		private int wnlIYmwYHnAkWPIrQzWtlaMXTjgj;

		// Token: 0x0400012E RID: 302
		private int BZVSKUJVRdfoDJCddaZACisreGWS;

		// Token: 0x0400012F RID: 303
		private int hgqYhFLxgucdgoKhjEtPwOXlDpvT;

		// Token: 0x04000130 RID: 304
		private int qShkErsuZmwXMuGkdZwTcavbxohK;

		// Token: 0x04000131 RID: 305
		private int CagtmSIINeNxOWHIwuwjkgzggkqo;

		// Token: 0x04000132 RID: 306
		private int OfxbrrAkBTGWGguKaUtOWLubyUgWB;
	}
}
