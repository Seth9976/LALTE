using System;
using System.Runtime.InteropServices;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004CA RID: 1226
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class NativeMemoryBlock : IDisposable
	{
		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x00034BF0 File Offset: 0x00032DF0
		public uint size
		{
			get
			{
				return this.fBgHZJbiSnKCyccJSrSCUztOKvfh;
			}
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x000BD84C File Offset: 0x000BBA4C
		public NativeMemoryBlock(uint A_1)
		{
			if (A_1 == 0U)
			{
				throw new Exception("size must be > 0!");
			}
			this.fBgHZJbiSnKCyccJSrSCUztOKvfh = A_1;
			this.pwjMAQUmfCaZklnLyTRvAOMtujCH = 0;
			try
			{
				this.GvBZrJXoZaUPVnAhoItSGyPrGKML = Marshal.AllocHGlobal((int)A_1);
				if (this.GvBZrJXoZaUPVnAhoItSGyPrGKML == IntPtr.Zero)
				{
					throw new Exception("Could not allocate native memory.");
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x000BD8BC File Offset: 0x000BBABC
		public IntPtr Allocate(uint bytes, IntPtr ptrToData)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return IntPtr.Zero;
			}
			if (bytes == 0U)
			{
				return IntPtr.Zero;
			}
			if (bytes > this.fBgHZJbiSnKCyccJSrSCUztOKvfh)
			{
				return IntPtr.Zero;
			}
			if ((long)this.pwjMAQUmfCaZklnLyTRvAOMtujCH + (long)((ulong)bytes) >= (long)((ulong)this.fBgHZJbiSnKCyccJSrSCUztOKvfh))
			{
				this.pwjMAQUmfCaZklnLyTRvAOMtujCH = 0;
			}
			IntPtr intPtr;
			intPtr..ctor(this.GvBZrJXoZaUPVnAhoItSGyPrGKML.ToInt64() + (long)this.pwjMAQUmfCaZklnLyTRvAOMtujCH);
			if (ptrToData != IntPtr.Zero)
			{
				NativeTools.CopyMemory(ptrToData, intPtr, 0, 0, (int)bytes, true);
			}
			this.pwjMAQUmfCaZklnLyTRvAOMtujCH += (int)bytes;
			return intPtr;
		}

		// Token: 0x0600323F RID: 12863 RVA: 0x00034BF8 File Offset: 0x00032DF8
		public IntPtr Allocate(uint bytes)
		{
			return this.Allocate(bytes, IntPtr.Zero);
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x00034C06 File Offset: 0x00032E06
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000BD94C File Offset: 0x000BBB4C
		~NativeMemoryBlock()
		{
			this.Dispose(false);
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x00034C15 File Offset: 0x00032E15
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
			if (this.GvBZrJXoZaUPVnAhoItSGyPrGKML != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.GvBZrJXoZaUPVnAhoItSGyPrGKML);
				this.GvBZrJXoZaUPVnAhoItSGyPrGKML = IntPtr.Zero;
			}
		}

		// Token: 0x04001CBC RID: 7356
		private int pwjMAQUmfCaZklnLyTRvAOMtujCH;

		// Token: 0x04001CBD RID: 7357
		private uint fBgHZJbiSnKCyccJSrSCUztOKvfh;

		// Token: 0x04001CBE RID: 7358
		private IntPtr GvBZrJXoZaUPVnAhoItSGyPrGKML;

		// Token: 0x04001CBF RID: 7359
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}
