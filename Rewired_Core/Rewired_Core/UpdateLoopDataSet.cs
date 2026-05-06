using System;
using System.Collections.Generic;
using Rewired.Config;
using Rewired.Utils;

namespace Rewired
{
	// Token: 0x02000032 RID: 50
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal class UpdateLoopDataSet<T> where T : class
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000127DC File Offset: 0x000109DC
		public T Current
		{
			get
			{
				return this.sCVnDsMOlnSnfAHzGiCFrtHNmNRR.kFaJtewDLCJYYRDHDjcLhlJMMduLA;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000127E9 File Offset: 0x000109E9
		public int Count
		{
			get
			{
				return this.EazITJXTQYtFqLQmlTHFsnkbNlsl;
			}
		}

		// Token: 0x17000077 RID: 119
		public T this[int index]
		{
			get
			{
				if (index < 0 || index >= this.EazITJXTQYtFqLQmlTHFsnkbNlsl)
				{
					throw new IndexOutOfRangeException();
				}
				return this.SWpKhPyOJAQFCSpBqpicxdJecbYn[index].kFaJtewDLCJYYRDHDjcLhlJMMduLA;
			}
			set
			{
				if (index < 0 || index >= this.EazITJXTQYtFqLQmlTHFsnkbNlsl)
				{
					throw new IndexOutOfRangeException();
				}
				this.SWpKhPyOJAQFCSpBqpicxdJecbYn[index].kFaJtewDLCJYYRDHDjcLhlJMMduLA = value;
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00012836 File Offset: 0x00010A36
		public UpdateLoopDataSet(UpdateLoopSetting A_1)
			: this(A_1, null)
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0003A1AC File Offset: 0x000383AC
		public UpdateLoopDataSet(UpdateLoopSetting A_1, Func<T> A_2)
		{
			this.FZKnBbwaSDIYVsOuHhSDcCXZFJIu = new int[3];
			ArrayTools.Fill<int>(this.FZKnBbwaSDIYVsOuHhSDcCXZFJIu, -1);
			List<UpdateLoopDataSet<T>.eEwtkhMJmbCWMlnWzGTQcfMpMQXh> list = new List<UpdateLoopDataSet<T>.eEwtkhMJmbCWMlnWzGTQcfMpMQXh>();
			int num = 0;
			using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
			{
				List<UpdateLoopType> list2 = tlist.list;
				EnumConverter.ToUpdateLoopTypes(A_1, list2);
				for (int i = 0; i < list2.Count; i++)
				{
					UpdateLoopDataSet<T>.eEwtkhMJmbCWMlnWzGTQcfMpMQXh eEwtkhMJmbCWMlnWzGTQcfMpMQXh = new UpdateLoopDataSet<T>.eEwtkhMJmbCWMlnWzGTQcfMpMQXh(list2[i]);
					if (A_2 != null)
					{
						T t = A_2.Invoke();
						eEwtkhMJmbCWMlnWzGTQcfMpMQXh.kFaJtewDLCJYYRDHDjcLhlJMMduLA = t;
					}
					list.Add(eEwtkhMJmbCWMlnWzGTQcfMpMQXh);
					this.FZKnBbwaSDIYVsOuHhSDcCXZFJIu[(int)list2[i]] = num;
					if (list2[i] == UpdateLoopType.FixedUpdate)
					{
						this.fixedUpdateSetIndex = num;
					}
					num++;
				}
			}
			this.SWpKhPyOJAQFCSpBqpicxdJecbYn = list.ToArray();
			this.EazITJXTQYtFqLQmlTHFsnkbNlsl = this.SWpKhPyOJAQFCSpBqpicxdJecbYn.Length;
			this.SetUpdateLoop(this.SWpKhPyOJAQFCSpBqpicxdJecbYn[0].KxicVKTPQnFXDetMJfdEBYeaywGdc);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00012840 File Offset: 0x00010A40
		public void SetUpdateLoop(UpdateLoopType updateLoop)
		{
			if (this.QeyXjENEGTMcCbGYAQLMtQcfkmSI == updateLoop)
			{
				return;
			}
			this.QeyXjENEGTMcCbGYAQLMtQcfkmSI = updateLoop;
			this.sCVnDsMOlnSnfAHzGiCFrtHNmNRR = this.SWpKhPyOJAQFCSpBqpicxdJecbYn[this.FZKnBbwaSDIYVsOuHhSDcCXZFJIu[(int)updateLoop]];
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000127F1 File Offset: 0x000109F1
		public T Get(int index)
		{
			if (index < 0 || index >= this.EazITJXTQYtFqLQmlTHFsnkbNlsl)
			{
				throw new IndexOutOfRangeException();
			}
			return this.SWpKhPyOJAQFCSpBqpicxdJecbYn[index].kFaJtewDLCJYYRDHDjcLhlJMMduLA;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00012868 File Offset: 0x00010A68
		public T Get(UpdateLoopType updateLoop)
		{
			return this.SWpKhPyOJAQFCSpBqpicxdJecbYn[this.FZKnBbwaSDIYVsOuHhSDcCXZFJIu[(int)updateLoop]].kFaJtewDLCJYYRDHDjcLhlJMMduLA;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00012813 File Offset: 0x00010A13
		public void Set(int index, T item)
		{
			if (index < 0 || index >= this.EazITJXTQYtFqLQmlTHFsnkbNlsl)
			{
				throw new IndexOutOfRangeException();
			}
			this.SWpKhPyOJAQFCSpBqpicxdJecbYn[index].kFaJtewDLCJYYRDHDjcLhlJMMduLA = item;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0001287E File Offset: 0x00010A7E
		public UpdateLoopType GetUpdateLoopType(int index)
		{
			if (index < 0 || index >= this.EazITJXTQYtFqLQmlTHFsnkbNlsl)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.SWpKhPyOJAQFCSpBqpicxdJecbYn[index].KxicVKTPQnFXDetMJfdEBYeaywGdc;
		}

		// Token: 0x040000D9 RID: 217
		private const int yBCKyHgLHeeMznjXFfjnztaGwXhC = 0;

		// Token: 0x040000DA RID: 218
		private UpdateLoopDataSet<T>.eEwtkhMJmbCWMlnWzGTQcfMpMQXh sCVnDsMOlnSnfAHzGiCFrtHNmNRR;

		// Token: 0x040000DB RID: 219
		private int EazITJXTQYtFqLQmlTHFsnkbNlsl;

		// Token: 0x040000DC RID: 220
		public readonly int fixedUpdateSetIndex = -1;

		// Token: 0x040000DD RID: 221
		private readonly int[] FZKnBbwaSDIYVsOuHhSDcCXZFJIu;

		// Token: 0x040000DE RID: 222
		private readonly UpdateLoopDataSet<T>.eEwtkhMJmbCWMlnWzGTQcfMpMQXh[] SWpKhPyOJAQFCSpBqpicxdJecbYn;

		// Token: 0x040000DF RID: 223
		private UpdateLoopType QeyXjENEGTMcCbGYAQLMtQcfkmSI = (UpdateLoopType)(-1);

		// Token: 0x02000033 RID: 51
		private class eEwtkhMJmbCWMlnWzGTQcfMpMQXh
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x000128A5 File Offset: 0x00010AA5
			public eEwtkhMJmbCWMlnWzGTQcfMpMQXh(UpdateLoopType A_1)
			{
				this.KxicVKTPQnFXDetMJfdEBYeaywGdc = A_1;
			}

			// Token: 0x040000E0 RID: 224
			public readonly UpdateLoopType KxicVKTPQnFXDetMJfdEBYeaywGdc;

			// Token: 0x040000E1 RID: 225
			public \u0001 kFaJtewDLCJYYRDHDjcLhlJMMduLA;
		}
	}
}
