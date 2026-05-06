using System;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004B5 RID: 1205
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class ExpandableArray_DataContainer<T> where T : class, ExpandableArray_DataContainer<T>.hndpJSWuaNqqZJFxIPCaRplWdAiEA, new()
	{
		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x00033CB5 File Offset: 0x00031EB5
		public int Count
		{
			get
			{
				return this.SSfPCsJHuklbiBQygeXjlEVTqZH;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x00033CB5 File Offset: 0x00031EB5
		public int Length
		{
			get
			{
				return this.SSfPCsJHuklbiBQygeXjlEVTqZH;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x00033CBD File Offset: 0x00031EBD
		public int MaxLength
		{
			get
			{
				return this.OOrWoeDEepKAZwgKMjUBciatGktn;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x00033CC5 File Offset: 0x00031EC5
		public int FreeSpace
		{
			get
			{
				return this.OOrWoeDEepKAZwgKMjUBciatGktn - this.SSfPCsJHuklbiBQygeXjlEVTqZH;
			}
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x000B84FC File Offset: 0x000B66FC
		public ExpandableArray_DataContainer(int A_1, bool A_2 = true, int A_3 = 0)
		{
			this.injector = new T();
			this.BzeankOCgnDrqjmGiuWjFZneQUaH = new T[A_1];
			this.SSfPCsJHuklbiBQygeXjlEVTqZH = 0;
			this.OOrWoeDEepKAZwgKMjUBciatGktn = A_1;
			this.bsVkrekALEEbrQHwyNaDEQenFpmFA = A_2;
			this.OgJKWUSRTEoFRZojGAZsgMagNLVxA = A_3;
			for (int i = 0; i < this.OOrWoeDEepKAZwgKMjUBciatGktn; i++)
			{
				this.BzeankOCgnDrqjmGiuWjFZneQUaH[i] = new T();
			}
		}

		// Token: 0x17000AC2 RID: 2754
		public T this[int index]
		{
			get
			{
				if (index >= this.SSfPCsJHuklbiBQygeXjlEVTqZH)
				{
					throw new IndexOutOfRangeException();
				}
				return this.BzeankOCgnDrqjmGiuWjFZneQUaH[index];
			}
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x00033CF1 File Offset: 0x00031EF1
		public int Inject()
		{
			int num = this.AddData(this.injector);
			if (this.bsVkrekALEEbrQHwyNaDEQenFpmFA)
			{
				this.injector.Clear();
			}
			return num;
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x00033D17 File Offset: 0x00031F17
		public int InjectIfUnique()
		{
			int num = this.AddIfUnique(this.injector);
			if (this.bsVkrekALEEbrQHwyNaDEQenFpmFA)
			{
				this.injector.Clear();
			}
			return num;
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000B8564 File Offset: 0x000B6764
		public int AddData(T item)
		{
			if (this.SSfPCsJHuklbiBQygeXjlEVTqZH >= this.OOrWoeDEepKAZwgKMjUBciatGktn)
			{
				if (this.OgJKWUSRTEoFRZojGAZsgMagNLVxA <= 0)
				{
					return -1;
				}
				this.yChVzfuFKDtQmqVFtgBjiSCbNhYt();
			}
			int ssfPCsJHuklbiBQygeXjlEVTqZH = this.SSfPCsJHuklbiBQygeXjlEVTqZH;
			this.BzeankOCgnDrqjmGiuWjFZneQUaH[ssfPCsJHuklbiBQygeXjlEVTqZH].Set(item);
			this.SSfPCsJHuklbiBQygeXjlEVTqZH = ssfPCsJHuklbiBQygeXjlEVTqZH + 1;
			return ssfPCsJHuklbiBQygeXjlEVTqZH;
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x000B85BC File Offset: 0x000B67BC
		public int AddIfUnique(T item)
		{
			int num = this.IndexOfData(item);
			if (num >= 0)
			{
				return num;
			}
			return this.AddData(item);
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x000B85E0 File Offset: 0x000B67E0
		public bool ContainsData(T item)
		{
			for (int i = 0; i < this.SSfPCsJHuklbiBQygeXjlEVTqZH; i++)
			{
				if (this.BzeankOCgnDrqjmGiuWjFZneQUaH[i].Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x000B861C File Offset: 0x000B681C
		public int IndexOfData(T item)
		{
			for (int i = 0; i < this.SSfPCsJHuklbiBQygeXjlEVTqZH; i++)
			{
				if (this.BzeankOCgnDrqjmGiuWjFZneQUaH[i].Equals(item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x000B8658 File Offset: 0x000B6858
		public void Clear()
		{
			if (this.bsVkrekALEEbrQHwyNaDEQenFpmFA)
			{
				this.injector.Clear();
				for (int i = 0; i < this.SSfPCsJHuklbiBQygeXjlEVTqZH; i++)
				{
					this.BzeankOCgnDrqjmGiuWjFZneQUaH[i].Clear();
				}
			}
			this.SSfPCsJHuklbiBQygeXjlEVTqZH = 0;
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x000B86AC File Offset: 0x000B68AC
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.SSfPCsJHuklbiBQygeXjlEVTqZH)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index == this.SSfPCsJHuklbiBQygeXjlEVTqZH - 1)
			{
				this.RemoveLast();
				return;
			}
			if (this.bsVkrekALEEbrQHwyNaDEQenFpmFA)
			{
				this.BzeankOCgnDrqjmGiuWjFZneQUaH[index].Clear();
			}
			for (int i = index; i < this.SSfPCsJHuklbiBQygeXjlEVTqZH - 1; i++)
			{
				this.BzeankOCgnDrqjmGiuWjFZneQUaH[i].Set(this.BzeankOCgnDrqjmGiuWjFZneQUaH[i + 1]);
			}
			if (this.bsVkrekALEEbrQHwyNaDEQenFpmFA)
			{
				this.BzeankOCgnDrqjmGiuWjFZneQUaH[this.SSfPCsJHuklbiBQygeXjlEVTqZH - 1].Clear();
			}
			this.SSfPCsJHuklbiBQygeXjlEVTqZH--;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x00033D3D File Offset: 0x00031F3D
		public void RemoveLast()
		{
			if (this.SSfPCsJHuklbiBQygeXjlEVTqZH == 0)
			{
				return;
			}
			if (this.bsVkrekALEEbrQHwyNaDEQenFpmFA)
			{
				this.BzeankOCgnDrqjmGiuWjFZneQUaH[this.SSfPCsJHuklbiBQygeXjlEVTqZH - 1].Clear();
			}
			this.SSfPCsJHuklbiBQygeXjlEVTqZH--;
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000B876C File Offset: 0x000B696C
		public void Resize(int size)
		{
			if (size <= 0)
			{
				throw new Exception("Size must be greater than 0.");
			}
			if (size == this.OOrWoeDEepKAZwgKMjUBciatGktn)
			{
				return;
			}
			T[] array = new T[size];
			int num = Math.Min(size, this.OOrWoeDEepKAZwgKMjUBciatGktn);
			for (int i = 0; i < num; i++)
			{
				array[i] = this.BzeankOCgnDrqjmGiuWjFZneQUaH[i];
			}
			if (size > this.OOrWoeDEepKAZwgKMjUBciatGktn)
			{
				for (int j = num; j < size; j++)
				{
					array[j] = new T();
				}
			}
			else if (this.SSfPCsJHuklbiBQygeXjlEVTqZH > size)
			{
				this.SSfPCsJHuklbiBQygeXjlEVTqZH = size;
			}
			this.OOrWoeDEepKAZwgKMjUBciatGktn = size;
			this.BzeankOCgnDrqjmGiuWjFZneQUaH = array;
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x000B8808 File Offset: 0x000B6A08
		public void SortAscending()
		{
			if (this.SSfPCsJHuklbiBQygeXjlEVTqZH == 0)
			{
				return;
			}
			for (int i = 0; i < this.SSfPCsJHuklbiBQygeXjlEVTqZH - 1; i++)
			{
				for (int j = i + 1; j < this.SSfPCsJHuklbiBQygeXjlEVTqZH; j++)
				{
					if (this.BzeankOCgnDrqjmGiuWjFZneQUaH[j].CompareTo(this.BzeankOCgnDrqjmGiuWjFZneQUaH[i]) < 0)
					{
						T t = this.BzeankOCgnDrqjmGiuWjFZneQUaH[i];
						this.BzeankOCgnDrqjmGiuWjFZneQUaH[i] = this.BzeankOCgnDrqjmGiuWjFZneQUaH[j];
						this.BzeankOCgnDrqjmGiuWjFZneQUaH[j] = t;
					}
				}
			}
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x000B889C File Offset: 0x000B6A9C
		public void SortDescending()
		{
			if (this.SSfPCsJHuklbiBQygeXjlEVTqZH == 0)
			{
				return;
			}
			for (int i = 0; i < this.SSfPCsJHuklbiBQygeXjlEVTqZH - 1; i++)
			{
				for (int j = i + 1; j < this.SSfPCsJHuklbiBQygeXjlEVTqZH; j++)
				{
					if (this.BzeankOCgnDrqjmGiuWjFZneQUaH[j].CompareTo(this.BzeankOCgnDrqjmGiuWjFZneQUaH[i]) > 0)
					{
						T t = this.BzeankOCgnDrqjmGiuWjFZneQUaH[i];
						this.BzeankOCgnDrqjmGiuWjFZneQUaH[i] = this.BzeankOCgnDrqjmGiuWjFZneQUaH[j];
						this.BzeankOCgnDrqjmGiuWjFZneQUaH[j] = t;
					}
				}
			}
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x00033D7B File Offset: 0x00031F7B
		private void yChVzfuFKDtQmqVFtgBjiSCbNhYt()
		{
			this.wBwwVEOmZDhaPhJpUFqCziPOlLdy++;
			this.Resize(this.OOrWoeDEepKAZwgKMjUBciatGktn + this.wBwwVEOmZDhaPhJpUFqCziPOlLdy * this.OgJKWUSRTEoFRZojGAZsgMagNLVxA);
		}

		// Token: 0x04001C6C RID: 7276
		public readonly T injector;

		// Token: 0x04001C6D RID: 7277
		private T[] BzeankOCgnDrqjmGiuWjFZneQUaH;

		// Token: 0x04001C6E RID: 7278
		private int SSfPCsJHuklbiBQygeXjlEVTqZH;

		// Token: 0x04001C6F RID: 7279
		private int OOrWoeDEepKAZwgKMjUBciatGktn;

		// Token: 0x04001C70 RID: 7280
		private int OgJKWUSRTEoFRZojGAZsgMagNLVxA;

		// Token: 0x04001C71 RID: 7281
		private int wBwwVEOmZDhaPhJpUFqCziPOlLdy;

		// Token: 0x04001C72 RID: 7282
		private bool bsVkrekALEEbrQHwyNaDEQenFpmFA;

		// Token: 0x020004B6 RID: 1206
		public interface hndpJSWuaNqqZJFxIPCaRplWdAiEA : IComparable<\u0001>
		{
			// Token: 0x06003117 RID: 12567
			void Set(\u0001);

			// Token: 0x06003118 RID: 12568
			bool Equals(\u0001);

			// Token: 0x06003119 RID: 12569
			void Clear();
		}
	}
}
