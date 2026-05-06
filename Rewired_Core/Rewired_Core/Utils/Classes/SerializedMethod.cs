using System;
using System.Collections.Generic;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired.Utils.Classes
{
	// Token: 0x02000485 RID: 1157
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public abstract class SerializedMethod : ScriptableObject
	{
		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002EB0 RID: 11952
		internal abstract TypeWrapper.DataType ResultType { get; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x00031CF4 File Offset: 0x0002FEF4
		internal int DataCount
		{
			get
			{
				if (this._data == null)
				{
					return 0;
				}
				return this._data.Count;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x00031D0B File Offset: 0x0002FF0B
		internal TypeWrapper Result
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x00031D13 File Offset: 0x0002FF13
		internal bool ResultIsValid
		{
			get
			{
				return this._resultIsValid;
			}
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x00031D1B File Offset: 0x0002FF1B
		internal TypeWrapper GetData(int index)
		{
			if (index < 0 || index >= this.DataCount)
			{
				throw new IndexOutOfRangeException();
			}
			return this._data[index];
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x00031D3C File Offset: 0x0002FF3C
		internal void AddData(byte item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x00031D5D File Offset: 0x0002FF5D
		internal void AddData(sbyte item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x00031D7E File Offset: 0x0002FF7E
		internal void AddData(char item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x00031D9F File Offset: 0x0002FF9F
		internal void AddData(int item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x00031DC0 File Offset: 0x0002FFC0
		internal void AddData(uint item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x00031DE1 File Offset: 0x0002FFE1
		internal void AddData(long item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x00031E02 File Offset: 0x00030002
		internal void AddData(ulong item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x00031E23 File Offset: 0x00030023
		internal void AddData(float item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x00031E44 File Offset: 0x00030044
		internal void AddData(double item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x00031E65 File Offset: 0x00030065
		internal void AddData(bool item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x00031E86 File Offset: 0x00030086
		internal void AddData(string item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x00031EA7 File Offset: 0x000300A7
		internal void AddData(object item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(new TypeWrapper(item));
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x00031EC8 File Offset: 0x000300C8
		internal void AddData(TypeWrapper item)
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				this.vmxIoEVHvJuSqCNLMvbDkUvwMLeW();
			}
			this._data.Add(item);
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x00031EE4 File Offset: 0x000300E4
		internal void ClearData()
		{
			if (!this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA)
			{
				return;
			}
			this._data.Clear();
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x00031EFA File Offset: 0x000300FA
		internal void ClearResult()
		{
			this._resultIsValid = false;
			this._result.Clear();
		}

		// Token: 0x06002EC4 RID: 11972
		internal abstract bool Process();

		// Token: 0x06002EC5 RID: 11973 RVA: 0x00031F0E File Offset: 0x0003010E
		private void vmxIoEVHvJuSqCNLMvbDkUvwMLeW()
		{
			this._data = new List<TypeWrapper>(3);
			this.aRLxNGfCahGeuYGUNjIwRCRbAYFDA = true;
		}

		// Token: 0x04001B97 RID: 7063
		private const int DKBAmaKoMDDcSsuaATDodbEGfSPBA = 3;

		// Token: 0x04001B98 RID: 7064
		[NonSerialized]
		private bool aRLxNGfCahGeuYGUNjIwRCRbAYFDA;

		// Token: 0x04001B99 RID: 7065
		[NonSerialized]
		internal List<TypeWrapper> _data;

		// Token: 0x04001B9A RID: 7066
		[NonSerialized]
		internal TypeWrapper _result;

		// Token: 0x04001B9B RID: 7067
		[NonSerialized]
		internal bool _resultIsValid;
	}
}
