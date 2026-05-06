using System;
using System.Collections.Generic;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000491 RID: 1169
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class ObjectInstanceTracker : IDisposable
	{
		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002F2F RID: 12079 RVA: 0x0003251A File Offset: 0x0003071A
		public static ObjectInstanceTracker Default
		{
			get
			{
				ObjectInstanceTracker objectInstanceTracker;
				if ((objectInstanceTracker = ObjectInstanceTracker.bxXLThzbZBAnPCgExWePhtmYhFuf) == null)
				{
					objectInstanceTracker = (ObjectInstanceTracker.bxXLThzbZBAnPCgExWePhtmYhFuf = new ObjectInstanceTracker());
				}
				return objectInstanceTracker;
			}
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x000B4B6C File Offset: 0x000B2D6C
		public uint Register(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.HeAkTMGjYgCnwQrrSHfBuMYBMocm++;
			uint num = this.fkrYNAYRBJdJQnqEIfmVbkvxcrhT;
			this.fkrYNAYRBJdJQnqEIfmVbkvxcrhT = num + 1U;
			uint num2 = num;
			this.dwxeRpbVhlnhntaziRLPwFYeqiYt.Add(num2, instance);
			return num2;
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x000B4BB8 File Offset: 0x000B2DB8
		public void Unregister(uint instanceId)
		{
			this.HeAkTMGjYgCnwQrrSHfBuMYBMocm--;
			if (this.HeAkTMGjYgCnwQrrSHfBuMYBMocm < 0)
			{
				this.HeAkTMGjYgCnwQrrSHfBuMYBMocm = 0;
			}
			object obj = this.yswjYuHRGyQUWUOcuoXNKxrfNedO;
			lock (obj)
			{
				this.dwxeRpbVhlnhntaziRLPwFYeqiYt.Remove(instanceId);
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x000B4C18 File Offset: 0x000B2E18
		public bool TryGetInstance<T>(uint instanceId, out T instance) where T : class
		{
			object obj = this.yswjYuHRGyQUWUOcuoXNKxrfNedO;
			bool flag;
			lock (obj)
			{
				object obj2;
				if (!this.dwxeRpbVhlnhntaziRLPwFYeqiYt.TryGetValue(instanceId, ref obj2))
				{
					instance = default(T);
					flag = false;
				}
				else if (obj2 is T)
				{
					instance = (T)((object)obj2);
					flag = true;
				}
				else
				{
					instance = default(T);
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x00032530 File Offset: 0x00030730
		public void Dispose()
		{
			this.tGqzjExzBSlccHBnMfWxhJMKNAxAA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x0003253F File Offset: 0x0003073F
		private void tGqzjExzBSlccHBnMfWxhJMKNAxAA(bool A_1)
		{
			if (this.WQTKvyNaDkBWubtlxmoWjdfEtEov)
			{
				return;
			}
			if (this == ObjectInstanceTracker.bxXLThzbZBAnPCgExWePhtmYhFuf)
			{
				ObjectInstanceTracker.bxXLThzbZBAnPCgExWePhtmYhFuf = null;
			}
			this.WQTKvyNaDkBWubtlxmoWjdfEtEov = true;
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x000B4C88 File Offset: 0x000B2E88
		~ObjectInstanceTracker()
		{
			this.tGqzjExzBSlccHBnMfWxhJMKNAxAA(false);
		}

		// Token: 0x04001BDA RID: 7130
		private static ObjectInstanceTracker bxXLThzbZBAnPCgExWePhtmYhFuf;

		// Token: 0x04001BDB RID: 7131
		private readonly Dictionary<uint, object> dwxeRpbVhlnhntaziRLPwFYeqiYt = new Dictionary<uint, object>();

		// Token: 0x04001BDC RID: 7132
		private readonly object yswjYuHRGyQUWUOcuoXNKxrfNedO = new object();

		// Token: 0x04001BDD RID: 7133
		private uint fkrYNAYRBJdJQnqEIfmVbkvxcrhT;

		// Token: 0x04001BDE RID: 7134
		private int HeAkTMGjYgCnwQrrSHfBuMYBMocm;

		// Token: 0x04001BDF RID: 7135
		private bool WQTKvyNaDkBWubtlxmoWjdfEtEov;

		// Token: 0x02000492 RID: 1170
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		public class Wrapper<T> : IDisposable where T : class
		{
			// Token: 0x06002F37 RID: 12087 RVA: 0x0003257F File Offset: 0x0003077F
			public Wrapper(T A_1)
				: this(A_1, ObjectInstanceTracker.Default)
			{
			}

			// Token: 0x06002F38 RID: 12088 RVA: 0x000B4CB8 File Offset: 0x000B2EB8
			public Wrapper(T A_1, ObjectInstanceTracker A_2)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("instance");
				}
				if (A_2 == null)
				{
					throw new ArgumentNullException("tracker");
				}
				this.instance = A_1;
				this.cbKkZKXSLojWSCpsRTvFwHGVWNlp = A_2;
				this.instanceId = A_2.Register(A_1);
			}

			// Token: 0x06002F39 RID: 12089 RVA: 0x0003258D File Offset: 0x0003078D
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x06002F3A RID: 12090 RVA: 0x000B4D0C File Offset: 0x000B2F0C
			~Wrapper()
			{
				this.Dispose(false);
			}

			// Token: 0x06002F3B RID: 12091 RVA: 0x0003259C File Offset: 0x0003079C
			protected virtual void Dispose(bool disposing)
			{
				if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
				{
					return;
				}
				if (this.cbKkZKXSLojWSCpsRTvFwHGVWNlp != null)
				{
					this.cbKkZKXSLojWSCpsRTvFwHGVWNlp.Unregister(this.instanceId);
				}
				this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
			}

			// Token: 0x04001BE0 RID: 7136
			public readonly T instance;

			// Token: 0x04001BE1 RID: 7137
			public readonly uint instanceId;

			// Token: 0x04001BE2 RID: 7138
			private readonly ObjectInstanceTracker cbKkZKXSLojWSCpsRTvFwHGVWNlp;

			// Token: 0x04001BE3 RID: 7139
			private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
		}
	}
}
