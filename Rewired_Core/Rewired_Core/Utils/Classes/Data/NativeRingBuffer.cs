using System;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004C9 RID: 1225
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class NativeRingBuffer : IDisposable
	{
		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06003222 RID: 12834 RVA: 0x00034B1E File Offset: 0x00032D1E
		public int Capacity
		{
			get
			{
				return this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x00034B26 File Offset: 0x00032D26
		public int BytesInBuffer
		{
			get
			{
				return this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x00034B2E File Offset: 0x00032D2E
		public bool BufferOverrun
		{
			get
			{
				return this.jWzzeVqroYxJexrXXbdbmqvPFuVb;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x00034B36 File Offset: 0x00032D36
		public int ReadPosition
		{
			get
			{
				return (int)this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x00034B3F File Offset: 0x00032D3F
		public long WritePosition
		{
			get
			{
				return this.OHBbQyACipDiCqJpeqNZIExXySDA;
			}
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x00034B47 File Offset: 0x00032D47
		public NativeRingBuffer(int A_1)
		{
			this.bNvVsHFioErMByZsarmsYkrJbJBJA = A_1;
			if (A_1 <= 0)
			{
				throw new ArgumentOutOfRangeException("sizeInBytes");
			}
			this.pxuWnwxXhpOdhREDcWDRYZLPmxDG = new NativeBuffer(A_1);
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x000BD1D0 File Offset: 0x000BB3D0
		public IntPtr Allocate(int bufferLength, bool zeroFill, out uint passId)
		{
			IntPtr pointer = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.GetPointer((int)this.OHBbQyACipDiCqJpeqNZIExXySDA);
			passId = this.stxvNsmEKIUmTeXOGqRtYAGDAiFv;
			if (zeroFill)
			{
				int num = 0;
				this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryFill(0, bufferLength, (int)this.OHBbQyACipDiCqJpeqNZIExXySDA);
				if (num == 0)
				{
					return IntPtr.Zero;
				}
				if (num < bufferLength)
				{
					num += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryFill(0, bufferLength - num, num);
				}
			}
			this.fJlqgYJvMaDyelSZLRpMHLdcOAOJ(bufferLength);
			return pointer;
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x000BD23C File Offset: 0x000BB43C
		public int Write(IntPtr buffer, int bufferLength, int numBytesToWrite, out int startOffset, out uint passId)
		{
			startOffset = (int)this.OHBbQyACipDiCqJpeqNZIExXySDA;
			passId = this.stxvNsmEKIUmTeXOGqRtYAGDAiFv;
			if (buffer == IntPtr.Zero || bufferLength <= 0 || numBytesToWrite <= 0)
			{
				return 0;
			}
			if (numBytesToWrite > bufferLength)
			{
				numBytesToWrite = bufferLength;
			}
			int num = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryWriteBytes(buffer, bufferLength, numBytesToWrite, (int)this.OHBbQyACipDiCqJpeqNZIExXySDA, 0);
			if (num == 0)
			{
				return 0;
			}
			if (num < numBytesToWrite)
			{
				num += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryWriteBytes(buffer, bufferLength, numBytesToWrite - num, 0, num);
			}
			this.fJlqgYJvMaDyelSZLRpMHLdcOAOJ(num);
			return num;
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x000BD2B8 File Offset: 0x000BB4B8
		public int Write(byte[] buffer, int numBytesToWrite, out int startOffset, out uint passId)
		{
			startOffset = (int)this.OHBbQyACipDiCqJpeqNZIExXySDA;
			passId = this.stxvNsmEKIUmTeXOGqRtYAGDAiFv;
			if (buffer == null)
			{
				return 0;
			}
			int num = buffer.Length;
			if (num <= 0 || numBytesToWrite <= 0)
			{
				return 0;
			}
			if (numBytesToWrite > num)
			{
				numBytesToWrite = num;
			}
			int num2 = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryWriteBytes(buffer, numBytesToWrite, (int)this.OHBbQyACipDiCqJpeqNZIExXySDA, 0);
			if (num2 == 0)
			{
				return 0;
			}
			if (num2 < numBytesToWrite)
			{
				num2 += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryWriteBytes(buffer, numBytesToWrite - num2, 0, num2);
			}
			this.fJlqgYJvMaDyelSZLRpMHLdcOAOJ(num2);
			return num2;
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x000BD32C File Offset: 0x000BB52C
		public int Write(IntPtr buffer, int bufferLength, int numBytesToWrite)
		{
			int num;
			uint num2;
			return this.Write(buffer, bufferLength, numBytesToWrite, out num, out num2);
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x000BD348 File Offset: 0x000BB548
		public int Write(byte[] buffer, int numBytesToWrite)
		{
			int num;
			uint num2;
			return this.Write(buffer, numBytesToWrite, out num, out num2);
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x000BD364 File Offset: 0x000BB564
		public int Read(IntPtr buffer, int bufferLength, int numBytesToRead)
		{
			if (buffer == IntPtr.Zero || bufferLength <= 0 || numBytesToRead <= 0 || this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA == 0)
			{
				return 0;
			}
			if (numBytesToRead > bufferLength)
			{
				numBytesToRead = bufferLength;
			}
			if (numBytesToRead > this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA)
			{
				numBytesToRead = this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA;
			}
			int num = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, bufferLength, numBytesToRead, (int)this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY, 0);
			if (num <= 0)
			{
				return 0;
			}
			if (num < numBytesToRead)
			{
				num += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, bufferLength, numBytesToRead - num, 0, num);
			}
			this.LwhelpufbCNDEkwsFOowGsWnaKJu(num);
			return num;
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x000BD3E8 File Offset: 0x000BB5E8
		public int Read(byte[] buffer, int numBytesToRead)
		{
			if (buffer == null)
			{
				return 0;
			}
			int num = buffer.Length;
			if (num <= 0 || numBytesToRead <= 0 || this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA == 0)
			{
				return 0;
			}
			if (numBytesToRead > num)
			{
				numBytesToRead = num;
			}
			if (numBytesToRead > this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA)
			{
				numBytesToRead = this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA;
			}
			int num2 = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, numBytesToRead, (int)this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY, 0);
			if (num2 <= 0)
			{
				return 0;
			}
			if (num2 < numBytesToRead)
			{
				num2 += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, numBytesToRead - num2, 0, num2);
			}
			this.LwhelpufbCNDEkwsFOowGsWnaKJu(num2);
			return num2;
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x000BD464 File Offset: 0x000BB664
		public int RandomRead(IntPtr buffer, int bufferLength, int numBytesToRead, int readStartIndex)
		{
			if (buffer == IntPtr.Zero || bufferLength <= 0 || numBytesToRead <= 0 || this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA == 0 || readStartIndex < 0 || readStartIndex >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return 0;
			}
			if (numBytesToRead > bufferLength)
			{
				numBytesToRead = bufferLength;
			}
			if (numBytesToRead > this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA)
			{
				numBytesToRead = this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA;
			}
			int num = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, bufferLength, numBytesToRead, readStartIndex, 0);
			if (num <= 0)
			{
				return 0;
			}
			if (num < numBytesToRead)
			{
				num += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, bufferLength, numBytesToRead - num, 0, num);
			}
			return num;
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x000BD4EC File Offset: 0x000BB6EC
		public int RandomRead(byte[] buffer, int numBytesToRead, int readStartIndex)
		{
			if (buffer == null)
			{
				return 0;
			}
			int num = buffer.Length;
			if (num <= 0 || numBytesToRead <= 0 || this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA == 0 || readStartIndex < 0 || readStartIndex >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return 0;
			}
			if (numBytesToRead > num)
			{
				numBytesToRead = num;
			}
			if (numBytesToRead > this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA)
			{
				numBytesToRead = this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA;
			}
			int num2 = this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, numBytesToRead, readStartIndex, 0);
			if (num2 <= 0)
			{
				return 0;
			}
			if (num2 < numBytesToRead)
			{
				num2 += this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.TryReadBytes(buffer, numBytesToRead - num2, 0, num2);
			}
			return num2;
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x000BD568 File Offset: 0x000BB768
		public IntPtr GetPointerFromReadPosition(int offset)
		{
			int offsetFromReadPosition = this.GetOffsetFromReadPosition(offset);
			if (offsetFromReadPosition < 0)
			{
				return IntPtr.Zero;
			}
			return this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.GetPointer(offsetFromReadPosition);
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x000BD594 File Offset: 0x000BB794
		public int GetOffsetFromReadPosition(int offset)
		{
			int num = (int)this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY + offset;
			if (num >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				num -= this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
			else if (num < 0)
			{
				num += this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
			if (num < 0 || num >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x000BD5DC File Offset: 0x000BB7DC
		public bool IsValid(int startIndex, uint passId)
		{
			if (startIndex < 0 || startIndex >= this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				return false;
			}
			if ((long)startIndex < this.OHBbQyACipDiCqJpeqNZIExXySDA)
			{
				if (passId == this.stxvNsmEKIUmTeXOGqRtYAGDAiFv)
				{
					return true;
				}
			}
			else if ((long)startIndex >= this.OHBbQyACipDiCqJpeqNZIExXySDA)
			{
				if (this.stxvNsmEKIUmTeXOGqRtYAGDAiFv == 0U)
				{
					return false;
				}
				if (this.stxvNsmEKIUmTeXOGqRtYAGDAiFv - 1U == passId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x000BD630 File Offset: 0x000BB830
		public void CopyFrom(NativeRingBuffer other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.bNvVsHFioErMByZsarmsYkrJbJBJA != other.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				throw new Exception("Buffer does not have the same capacity. Cannot copy.");
			}
			this.OHBbQyACipDiCqJpeqNZIExXySDA = other.OHBbQyACipDiCqJpeqNZIExXySDA;
			this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY = other.RQJtuvfSyvnEsiFMFYwSrAbAyRfY;
			this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA = other.DdkCZNaiIHtZGayVnwlgHUhxJAPTA;
			this.jWzzeVqroYxJexrXXbdbmqvPFuVb = other.jWzzeVqroYxJexrXXbdbmqvPFuVb;
			this.stxvNsmEKIUmTeXOGqRtYAGDAiFv = other.stxvNsmEKIUmTeXOGqRtYAGDAiFv;
			this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.CopyFrom(other.pxuWnwxXhpOdhREDcWDRYZLPmxDG);
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x00034B71 File Offset: 0x00032D71
		public void Reset()
		{
			this.OHBbQyACipDiCqJpeqNZIExXySDA = 0L;
			this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY = 0L;
			this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA = 0;
			this.jWzzeVqroYxJexrXXbdbmqvPFuVb = false;
			this.stxvNsmEKIUmTeXOGqRtYAGDAiFv = 0U;
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x000BD6B4 File Offset: 0x000BB8B4
		private void fJlqgYJvMaDyelSZLRpMHLdcOAOJ(int A_1)
		{
			if (A_1 <= 0)
			{
				return;
			}
			int num = (int)this.OHBbQyACipDiCqJpeqNZIExXySDA;
			this.OHBbQyACipDiCqJpeqNZIExXySDA += (long)A_1;
			bool flag = false;
			if ((long)num < this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY)
			{
				if (this.OHBbQyACipDiCqJpeqNZIExXySDA > this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY)
				{
					flag = true;
				}
			}
			else if ((long)num > this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY)
			{
				if (this.OHBbQyACipDiCqJpeqNZIExXySDA - (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA > this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY)
				{
					flag = true;
				}
			}
			else if (this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA > 0)
			{
				flag = true;
			}
			if (flag)
			{
				this.jWzzeVqroYxJexrXXbdbmqvPFuVb = true;
				this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY = this.OHBbQyACipDiCqJpeqNZIExXySDA;
				if (this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY >= (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA)
				{
					this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY -= (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA;
				}
			}
			if (this.OHBbQyACipDiCqJpeqNZIExXySDA >= (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				this.OHBbQyACipDiCqJpeqNZIExXySDA -= (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA;
				this.XAvdxnwMJLjUrikIuvhWhtcdcWcb();
			}
			this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA = (int)MathTools.Clamp((long)this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA + (long)A_1, 0L, (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA);
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x000BD7AC File Offset: 0x000BB9AC
		private void LwhelpufbCNDEkwsFOowGsWnaKJu(int A_1)
		{
			if (A_1 <= 0)
			{
				return;
			}
			if (this.jWzzeVqroYxJexrXXbdbmqvPFuVb)
			{
				this.jWzzeVqroYxJexrXXbdbmqvPFuVb = false;
			}
			this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY += (long)A_1;
			if (this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY >= (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA)
			{
				this.RQJtuvfSyvnEsiFMFYwSrAbAyRfY -= (long)this.bNvVsHFioErMByZsarmsYkrJbJBJA;
			}
			long num = (long)this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA - (long)A_1;
			this.DdkCZNaiIHtZGayVnwlgHUhxJAPTA = ((num < 0L) ? 0 : ((int)num));
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x00034B98 File Offset: 0x00032D98
		private void XAvdxnwMJLjUrikIuvhWhtcdcWcb()
		{
			if (this.stxvNsmEKIUmTeXOGqRtYAGDAiFv == 4294967295U)
			{
				this.stxvNsmEKIUmTeXOGqRtYAGDAiFv = 0U;
				return;
			}
			this.stxvNsmEKIUmTeXOGqRtYAGDAiFv += 1U;
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x00034BB9 File Offset: 0x00032DB9
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000BD81C File Offset: 0x000BBA1C
		~NativeRingBuffer()
		{
			this.Dispose(false);
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x00034BC8 File Offset: 0x00032DC8
		protected void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing && this.pxuWnwxXhpOdhREDcWDRYZLPmxDG != null)
			{
				this.pxuWnwxXhpOdhREDcWDRYZLPmxDG.Dispose();
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x04001CB4 RID: 7348
		private readonly NativeBuffer pxuWnwxXhpOdhREDcWDRYZLPmxDG;

		// Token: 0x04001CB5 RID: 7349
		private readonly int bNvVsHFioErMByZsarmsYkrJbJBJA;

		// Token: 0x04001CB6 RID: 7350
		private long OHBbQyACipDiCqJpeqNZIExXySDA;

		// Token: 0x04001CB7 RID: 7351
		private long RQJtuvfSyvnEsiFMFYwSrAbAyRfY;

		// Token: 0x04001CB8 RID: 7352
		private int DdkCZNaiIHtZGayVnwlgHUhxJAPTA;

		// Token: 0x04001CB9 RID: 7353
		private bool jWzzeVqroYxJexrXXbdbmqvPFuVb;

		// Token: 0x04001CBA RID: 7354
		private uint stxvNsmEKIUmTeXOGqRtYAGDAiFv;

		// Token: 0x04001CBB RID: 7355
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
