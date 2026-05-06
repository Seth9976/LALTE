using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004C8 RID: 1224
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class NativeBuffer : IDisposable
	{
		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000347D2 File Offset: 0x000329D2
		public IntPtr Pointer
		{
			get
			{
				return this.CVhfDcNwfRAgtXieaFVTDxzVCgQU;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060031F5 RID: 12789 RVA: 0x000347DA File Offset: 0x000329DA
		public int Length
		{
			get
			{
				return this.kZMNkHDlQygJLbiXwrARkwSCSQwQ;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		public byte this[int index]
		{
			get
			{
				if (index < 0 || index >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
				{
					throw new IndexOutOfRangeException();
				}
				return Marshal.ReadByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, index);
			}
			set
			{
				if (index < 0 || index >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
				{
					throw new IndexOutOfRangeException();
				}
				Marshal.WriteByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, index, value);
			}
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x00034825 File Offset: 0x00032A25
		public NativeBuffer(int A_1)
		{
			this.Resize(A_1, false);
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x000BC83C File Offset: 0x000BAA3C
		public IntPtr GetPointer(int offset = 0)
		{
			if (this.CVhfDcNwfRAgtXieaFVTDxzVCgQU == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			if (offset == 0)
			{
				return this.CVhfDcNwfRAgtXieaFVTDxzVCgQU;
			}
			if (offset < 0 || offset >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			return NativeTools.OffsetIntPtr(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, offset);
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x000BC890 File Offset: 0x000BAA90
		public string DumpToHexString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.kZMNkHDlQygJLbiXwrARkwSCSQwQ; i++)
			{
				stringBuilder.Append(this.ReadByte(i).ToString("x2"));
				stringBuilder.Append(" ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x000BC8E4 File Offset: 0x000BAAE4
		public bool ReadBit(int byteIndex, byte bit)
		{
			if (1 + byteIndex > this.Length || byteIndex < 0)
			{
				throw new ArgumentOutOfRangeException("byteIndex");
			}
			if (bit >= 8)
			{
				throw new ArgumentOutOfRangeException("bit");
			}
			return ((int)Marshal.ReadByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, byteIndex) & (1 << (int)bit)) != 0;
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x00034836 File Offset: 0x00032A36
		public byte ReadByte(int startIndex)
		{
			if (1 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return Marshal.ReadByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x0003485E File Offset: 0x00032A5E
		public short ReadShort(int startIndex)
		{
			if (2 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return Marshal.ReadInt16(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00034886 File Offset: 0x00032A86
		public ushort ReadUShort(int startIndex)
		{
			if (2 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return (ushort)Marshal.ReadInt16(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x000348AF File Offset: 0x00032AAF
		public int ReadInt(int startIndex)
		{
			if (4 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return Marshal.ReadInt32(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000348AF File Offset: 0x00032AAF
		public uint ReadUInt(int startIndex)
		{
			if (4 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return (uint)Marshal.ReadInt32(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000348D7 File Offset: 0x00032AD7
		public long ReadLong(int startIndex)
		{
			if (8 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return Marshal.ReadInt64(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000348D7 File Offset: 0x00032AD7
		public ulong ReadULong(int startIndex)
		{
			if (8 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return (ulong)Marshal.ReadInt64(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex);
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000348FF File Offset: 0x00032AFF
		public float ReadFloat(int startIndex)
		{
			if (4 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return new XgJzKnOlumeWLmnAuBreoQTAqnER(Marshal.ReadInt32(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex)).pXQKmCrGltfPCKKtMpLLFtkibZDkc;
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x00034931 File Offset: 0x00032B31
		public double ReadDouble(int startIndex)
		{
			if (8 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return new USnxfxVlJSaTxVgsLFvuGPvaTCwI(Marshal.ReadInt64(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex)).gknhhrQvHOCeFmTypOiBvllheQqEA;
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x000BC930 File Offset: 0x000BAB30
		public void Read(byte[] buffer, int numBytesToRead, int readStartIndex = 0, int writeStartIndex = 0)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("bytes");
			}
			int num = buffer.Length;
			if (num <= 0)
			{
				throw new ArgumentOutOfRangeException("bytes.Length must be > 0.");
			}
			if (numBytesToRead <= 0)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead must be > 0");
			}
			if (numBytesToRead > num)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead must be <= bufferLength.");
			}
			if (numBytesToRead > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead must be <= Length.");
			}
			if (writeStartIndex >= num)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be < bufferLength.");
			}
			if (writeStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
			}
			if (readStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be < Length.");
			}
			if (readStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
			}
			if (writeStartIndex + numBytesToRead > num)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex + numBytesToRead must be < bufferLength.");
			}
			if (numBytesToRead + readStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead + readStartIndex must be < Length.");
			}
			NativeTools.CopyMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, buffer, readStartIndex, writeStartIndex, numBytesToRead, true);
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x000BCA10 File Offset: 0x000BAC10
		public void Read(IntPtr buffer, int bufferLength, int numBytesToRead, int readStartIndex = 0, int writeStartIndex = 0)
		{
			if (buffer == IntPtr.Zero)
			{
				throw new ArgumentNullException("bytes");
			}
			if (bufferLength <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferLength must be > 0.");
			}
			if (numBytesToRead <= 0)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead must be > 0");
			}
			if (numBytesToRead > bufferLength)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead must be <= bufferLength.");
			}
			if (numBytesToRead > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead must be <= Length.");
			}
			if (writeStartIndex >= bufferLength)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be < bufferLength.");
			}
			if (writeStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
			}
			if (readStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be < Length.");
			}
			if (readStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
			}
			if (writeStartIndex + numBytesToRead > bufferLength)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex + numBytesToRead must be < bufferLength.");
			}
			if (numBytesToRead + readStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToRead + readStartIndex must be < Length.");
			}
			NativeTools.CopyMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, buffer, readStartIndex, writeStartIndex, numBytesToRead, true);
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000BCAF8 File Offset: 0x000BACF8
		public int TryReadBytes(byte[] buffer, int numBytesToRead, int readStartIndex = 0, int writeStartIndex = 0)
		{
			if (buffer == null || numBytesToRead <= 0)
			{
				return 0;
			}
			int num = buffer.Length;
			if (num == 0)
			{
				return 0;
			}
			if (readStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				return 0;
			}
			if (writeStartIndex >= num)
			{
				return 0;
			}
			if (readStartIndex < 0)
			{
				readStartIndex = 0;
			}
			if (writeStartIndex < 0)
			{
				writeStartIndex = 0;
			}
			if (readStartIndex + numBytesToRead > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				numBytesToRead = this.kZMNkHDlQygJLbiXwrARkwSCSQwQ - readStartIndex;
			}
			if (writeStartIndex + numBytesToRead > num)
			{
				numBytesToRead = num - writeStartIndex;
			}
			if (numBytesToRead == 0)
			{
				return 0;
			}
			if (!NativeTools.CopyMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, buffer, readStartIndex, writeStartIndex, numBytesToRead, false))
			{
				return 0;
			}
			return numBytesToRead;
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x000BCB78 File Offset: 0x000BAD78
		public int TryReadBytes(IntPtr buffer, int bufferLength, int numBytesToRead, int readStartIndex = 0, int writeStartIndex = 0)
		{
			if (buffer == IntPtr.Zero || numBytesToRead <= 0)
			{
				return 0;
			}
			if (readStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				return 0;
			}
			if (writeStartIndex >= bufferLength)
			{
				return 0;
			}
			if (readStartIndex < 0)
			{
				readStartIndex = 0;
			}
			if (writeStartIndex < 0)
			{
				writeStartIndex = 0;
			}
			if (readStartIndex + numBytesToRead > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				numBytesToRead = this.kZMNkHDlQygJLbiXwrARkwSCSQwQ - readStartIndex;
			}
			if (writeStartIndex + numBytesToRead > bufferLength)
			{
				numBytesToRead = bufferLength - writeStartIndex;
			}
			if (!NativeTools.CopyMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, buffer, readStartIndex, writeStartIndex, numBytesToRead, false))
			{
				return 0;
			}
			return numBytesToRead;
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x000BCBF8 File Offset: 0x000BADF8
		public void WriteBit(int byteIndex, byte bit, bool value)
		{
			if (1 + byteIndex > this.Length || byteIndex < 0)
			{
				throw new ArgumentOutOfRangeException("byteIndex");
			}
			if (bit >= 8)
			{
				throw new ArgumentOutOfRangeException("bit");
			}
			if (value)
			{
				Marshal.WriteByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, byteIndex, Marshal.ReadByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, byteIndex) | (byte)(1 << (int)bit));
				return;
			}
			Marshal.WriteByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, byteIndex, Marshal.ReadByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, byteIndex) & (byte)(~(byte)(1 << (int)bit)));
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x00034963 File Offset: 0x00032B63
		public void Write(byte @byte, int startIndex)
		{
			if (1 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteByte(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, @byte);
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x0003498C File Offset: 0x00032B8C
		public void Write(short bytes, int startIndex)
		{
			if (2 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt16(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, bytes);
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x000349B5 File Offset: 0x00032BB5
		public void Write(ushort bytes, int startIndex)
		{
			if (2 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt16(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, (short)bytes);
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x000349DF File Offset: 0x00032BDF
		public void Write(int bytes, int startIndex)
		{
			if (4 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt32(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, bytes);
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x000349DF File Offset: 0x00032BDF
		public void Write(uint bytes, int startIndex)
		{
			if (4 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt32(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, (int)bytes);
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x00034A08 File Offset: 0x00032C08
		public void Write(long bytes, int startIndex)
		{
			if (8 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt64(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, bytes);
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x00034A08 File Offset: 0x00032C08
		public void Write(ulong bytes, int startIndex)
		{
			if (8 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt64(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, (long)bytes);
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x00034A31 File Offset: 0x00032C31
		public void Write(float bytes, int startIndex)
		{
			if (4 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt32(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, new XgJzKnOlumeWLmnAuBreoQTAqnER(bytes).kWBBvspTkqNWHItPuqXqdilfVjYE);
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x00034A64 File Offset: 0x00032C64
		public void Write(double bytes, int startIndex)
		{
			if (8 + startIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			Marshal.WriteInt64(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, startIndex, new USnxfxVlJSaTxVgsLFvuGPvaTCwI(bytes).UzEgDKBLjRnLVplzudfCChJKWovrB);
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x000BCC78 File Offset: 0x000BAE78
		public void Write(byte[] bytes, int numBytesToWrite, int writeStartIndex = 0, int readStartIndex = 0)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			int num = bytes.Length;
			if (num <= 0)
			{
				throw new ArgumentOutOfRangeException("bytes.Length must be > 0.");
			}
			if (numBytesToWrite <= 0)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite must be > 0");
			}
			if (numBytesToWrite > num)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite must be <= bufferLength.");
			}
			if (numBytesToWrite > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite must be <= Length.");
			}
			if (readStartIndex >= num)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be < bufferLength.");
			}
			if (readStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
			}
			if (writeStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be < Length.");
			}
			if (writeStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
			}
			if (readStartIndex + numBytesToWrite > num)
			{
				throw new ArgumentOutOfRangeException("readStartIndex + numBytesToWrite must be < bufferLength.");
			}
			if (numBytesToWrite + writeStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite + writeStartIndex must be < Length.");
			}
			NativeTools.CopyMemory(bytes, this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, readStartIndex, writeStartIndex, numBytesToWrite, true);
		}

		// Token: 0x06003214 RID: 12820 RVA: 0x000BCD58 File Offset: 0x000BAF58
		public void Write(IntPtr bytes, int bufferLength, int numBytesToWrite, int writeStartIndex = 0, int readStartIndex = 0)
		{
			if (bytes == IntPtr.Zero)
			{
				throw new ArgumentNullException("bytes");
			}
			if (bufferLength <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferLength must be > 0.");
			}
			if (numBytesToWrite <= 0)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite must be > 0");
			}
			if (numBytesToWrite > bufferLength)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite must be <= bufferLength.");
			}
			if (numBytesToWrite > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite must be <= Length.");
			}
			if (readStartIndex >= bufferLength)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be < bufferLength.");
			}
			if (readStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
			}
			if (writeStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be < Length.");
			}
			if (writeStartIndex < 0)
			{
				throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
			}
			if (readStartIndex + numBytesToWrite > bufferLength)
			{
				throw new ArgumentOutOfRangeException("readStartIndex + numBytesToWrite must be < bufferLength.");
			}
			if (numBytesToWrite + writeStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				throw new ArgumentOutOfRangeException("numBytesToWrite + writeStartIndex must be < Length.");
			}
			NativeTools.CopyMemory(bytes, this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, readStartIndex, writeStartIndex, numBytesToWrite, true);
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x000BCE40 File Offset: 0x000BB040
		public int TryWriteBytes(byte[] bytes, int numBytesToWrite, int writeStartIndex = 0, int readStartIndex = 0)
		{
			if (bytes == null)
			{
				return 0;
			}
			int num = bytes.Length;
			if (num == 0 || numBytesToWrite <= 0 || readStartIndex >= num || writeStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				return 0;
			}
			if (readStartIndex < 0)
			{
				readStartIndex = 0;
			}
			if (writeStartIndex < 0)
			{
				writeStartIndex = 0;
			}
			if (readStartIndex + numBytesToWrite > num)
			{
				numBytesToWrite = num - readStartIndex;
			}
			if (numBytesToWrite + writeStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				numBytesToWrite = this.kZMNkHDlQygJLbiXwrARkwSCSQwQ - writeStartIndex;
			}
			if (!NativeTools.CopyMemory(bytes, this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, readStartIndex, writeStartIndex, numBytesToWrite, false))
			{
				return 0;
			}
			return numBytesToWrite;
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x000BCEB4 File Offset: 0x000BB0B4
		public int TryWriteBytes(IntPtr bytes, int bufferLength, int numBytesToWrite, int writeStartIndex = 0, int readStartIndex = 0)
		{
			if (bytes == IntPtr.Zero || bufferLength <= 0 || numBytesToWrite <= 0 || readStartIndex >= bufferLength || writeStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				return 0;
			}
			if (readStartIndex < 0)
			{
				readStartIndex = 0;
			}
			if (writeStartIndex < 0)
			{
				writeStartIndex = 0;
			}
			if (readStartIndex + numBytesToWrite > bufferLength)
			{
				numBytesToWrite = bufferLength - readStartIndex;
			}
			if (numBytesToWrite + writeStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				numBytesToWrite = this.kZMNkHDlQygJLbiXwrARkwSCSQwQ - writeStartIndex;
			}
			if (!NativeTools.CopyMemory(bytes, this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, readStartIndex, writeStartIndex, numBytesToWrite, false))
			{
				return 0;
			}
			return numBytesToWrite;
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x000BCF34 File Offset: 0x000BB134
		public int TryFill(byte value, int numBytesToWrite, int writeStartIndex = 0)
		{
			if (numBytesToWrite <= 0 || writeStartIndex >= this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				return 0;
			}
			if (writeStartIndex < 0)
			{
				writeStartIndex = 0;
			}
			if (numBytesToWrite + writeStartIndex > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
			{
				numBytesToWrite = this.kZMNkHDlQygJLbiXwrARkwSCSQwQ - writeStartIndex;
			}
			if (!NativeTools.FillMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, writeStartIndex, numBytesToWrite, value, false))
			{
				return 0;
			}
			return numBytesToWrite;
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x000BCF80 File Offset: 0x000BB180
		public bool Resize(int size, bool preserveData)
		{
			if (size < 0)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			if (this.kZMNkHDlQygJLbiXwrARkwSCSQwQ == size)
			{
				return true;
			}
			if (size == 0)
			{
				this.Release();
				return true;
			}
			IntPtr intPtr;
			if (preserveData)
			{
				try
				{
					intPtr = Marshal.AllocHGlobal(size);
					if (intPtr == IntPtr.Zero)
					{
						return false;
					}
				}
				catch
				{
					return false;
				}
				int num = MathTools.Min(size, this.kZMNkHDlQygJLbiXwrARkwSCSQwQ);
				if (!NativeTools.CopyMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, intPtr, 0, 0, num, false))
				{
					Marshal.FreeHGlobal(intPtr);
					return false;
				}
				if (size > this.kZMNkHDlQygJLbiXwrARkwSCSQwQ)
				{
					NativeTools.FillMemory(intPtr, this.kZMNkHDlQygJLbiXwrARkwSCSQwQ, size - this.kZMNkHDlQygJLbiXwrARkwSCSQwQ, 0, false);
				}
				this.Release();
			}
			else
			{
				this.Release();
				try
				{
					intPtr = Marshal.AllocHGlobal(size);
					if (intPtr == IntPtr.Zero)
					{
						return false;
					}
				}
				catch
				{
					return false;
				}
				NativeTools.ZeroFillMemory(intPtr, size);
			}
			this.CVhfDcNwfRAgtXieaFVTDxzVCgQU = intPtr;
			this.kZMNkHDlQygJLbiXwrARkwSCSQwQ = size;
			return true;
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x00034A97 File Offset: 0x00032C97
		public void Clear()
		{
			if (this.kZMNkHDlQygJLbiXwrARkwSCSQwQ == 0)
			{
				return;
			}
			NativeTools.ZeroFillMemory(this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, this.kZMNkHDlQygJLbiXwrARkwSCSQwQ);
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x00034AB3 File Offset: 0x00032CB3
		public void Release()
		{
			if (this.CVhfDcNwfRAgtXieaFVTDxzVCgQU != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.Pointer);
				this.CVhfDcNwfRAgtXieaFVTDxzVCgQU = IntPtr.Zero;
			}
			this.kZMNkHDlQygJLbiXwrARkwSCSQwQ = 0;
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x000BD084 File Offset: 0x000BB284
		public void CopyFrom(NativeBuffer other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			if (this.CVhfDcNwfRAgtXieaFVTDxzVCgQU == IntPtr.Zero)
			{
				return;
			}
			if (other.Pointer == IntPtr.Zero)
			{
				return;
			}
			int num = MathTools.Min(this.kZMNkHDlQygJLbiXwrARkwSCSQwQ, other.kZMNkHDlQygJLbiXwrARkwSCSQwQ);
			NativeTools.CopyMemory(other.CVhfDcNwfRAgtXieaFVTDxzVCgQU, this.CVhfDcNwfRAgtXieaFVTDxzVCgQU, 0, 0, num, true);
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000BD0F0 File Offset: 0x000BB2F0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Length = ",
				this.kZMNkHDlQygJLbiXwrARkwSCSQwQ.ToString(),
				"\nPointer = ",
				this.CVhfDcNwfRAgtXieaFVTDxzVCgQU.ToString(),
				"\n"
			});
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x00034AE4 File Offset: 0x00032CE4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x000BD13C File Offset: 0x000BB33C
		~NativeBuffer()
		{
			this.Dispose(false);
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x00034AF3 File Offset: 0x00032CF3
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			this.Release();
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x00034B0D File Offset: 0x00032D0D
		public static implicit operator IntPtr(NativeBuffer buffer)
		{
			if (buffer == null)
			{
				return IntPtr.Zero;
			}
			return buffer.CVhfDcNwfRAgtXieaFVTDxzVCgQU;
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000BD16C File Offset: 0x000BB36C
		public static bool Copy(NativeBuffer source, NativeBuffer destination)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (source.kZMNkHDlQygJLbiXwrARkwSCSQwQ == 0)
			{
				destination.Release();
				return true;
			}
			return destination.Resize(source.kZMNkHDlQygJLbiXwrARkwSCSQwQ, false) && NativeTools.CopyMemory(source.CVhfDcNwfRAgtXieaFVTDxzVCgQU, destination.CVhfDcNwfRAgtXieaFVTDxzVCgQU, 0, 0, source.kZMNkHDlQygJLbiXwrARkwSCSQwQ, false);
		}

		// Token: 0x04001CB1 RID: 7345
		private IntPtr CVhfDcNwfRAgtXieaFVTDxzVCgQU;

		// Token: 0x04001CB2 RID: 7346
		private int kZMNkHDlQygJLbiXwrARkwSCSQwQ;

		// Token: 0x04001CB3 RID: 7347
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
