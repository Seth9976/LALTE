using System;
using System.Collections.Generic;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x020004A4 RID: 1188
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal sealed class ValueWatcher<T> : ValueWatcher
	{
		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x00032D28 File Offset: 0x00030F28
		public override bool changed
		{
			get
			{
				return this.FnVbBTRpQESlPdwehmAlxdMjazAcA;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002FD3 RID: 12243 RVA: 0x00032D30 File Offset: 0x00030F30
		// (set) Token: 0x06002FD4 RID: 12244 RVA: 0x00032D38 File Offset: 0x00030F38
		public override bool autoTriggerEvent
		{
			get
			{
				return this.jikMKejMZzDHQlJtGXRlpoKjAGdU;
			}
			set
			{
				this.jikMKejMZzDHQlJtGXRlpoKjAGdU = value;
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06002FD5 RID: 12245 RVA: 0x00032D41 File Offset: 0x00030F41
		// (set) Token: 0x06002FD6 RID: 12246 RVA: 0x00032D49 File Offset: 0x00030F49
		public Func<T> getValueDelegate
		{
			get
			{
				return this.IFBEMYaRhIDIQQYVvFALRTkhqgcS;
			}
			set
			{
				this.IFBEMYaRhIDIQQYVvFALRTkhqgcS = value;
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002FD7 RID: 12247 RVA: 0x00032D52 File Offset: 0x00030F52
		public T value
		{
			get
			{
				return this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA;
			}
		}

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06002FD8 RID: 12248 RVA: 0x00032D5A File Offset: 0x00030F5A
		// (remove) Token: 0x06002FD9 RID: 12249 RVA: 0x00032D73 File Offset: 0x00030F73
		public event Action<T> ChangedEvent
		{
			add
			{
				this.OrxPpFimlJAebRezngDkMvPxaqzg = (Action<T>)Delegate.Combine(this.OrxPpFimlJAebRezngDkMvPxaqzg, value);
			}
			remove
			{
				this.OrxPpFimlJAebRezngDkMvPxaqzg = (Action<T>)Delegate.Remove(this.OrxPpFimlJAebRezngDkMvPxaqzg, value);
			}
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x00032D8C File Offset: 0x00030F8C
		public ValueWatcher(T A_1, bool A_2)
		{
			this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA = A_1;
			this.jikMKejMZzDHQlJtGXRlpoKjAGdU = A_2;
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x00032DA2 File Offset: 0x00030FA2
		public ValueWatcher(T A_1, Func<T> A_2, bool A_3)
			: this(A_1, A_3)
		{
			this.IFBEMYaRhIDIQQYVvFALRTkhqgcS = A_2;
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000B58E8 File Offset: 0x000B3AE8
		public override bool Update()
		{
			if (this.IFBEMYaRhIDIQQYVvFALRTkhqgcS == null)
			{
				return false;
			}
			bool flag;
			try
			{
				flag = this.Set(this.IFBEMYaRhIDIQQYVvFALRTkhqgcS.Invoke());
			}
			catch (Exception ex)
			{
				string text = "An exception was thrown by getValueDelegate.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x00032DB3 File Offset: 0x00030FB3
		public override bool Use()
		{
			if (!this.FnVbBTRpQESlPdwehmAlxdMjazAcA)
			{
				return false;
			}
			this.FnVbBTRpQESlPdwehmAlxdMjazAcA = false;
			return true;
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000B5948 File Offset: 0x000B3B48
		public override bool TriggerEvent()
		{
			if (!this.FnVbBTRpQESlPdwehmAlxdMjazAcA)
			{
				return false;
			}
			if (this.OrxPpFimlJAebRezngDkMvPxaqzg == null)
			{
				return true;
			}
			bool flag;
			try
			{
				this.Use();
				this.OrxPpFimlJAebRezngDkMvPxaqzg.Invoke(this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA);
				flag = true;
			}
			catch (Exception ex)
			{
				string text = "An exception was thrown by ValueChangedEvent handler.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x00032DC7 File Offset: 0x00030FC7
		public bool Set(T value)
		{
			if (ValueWatcher<T>.zEgjIJTHMkuxVUCyLPlzuFTfhCdC.Equals(this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA, value))
			{
				return false;
			}
			this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA = value;
			this.FnVbBTRpQESlPdwehmAlxdMjazAcA = true;
			if (this.jikMKejMZzDHQlJtGXRlpoKjAGdU)
			{
				this.TriggerEvent();
			}
			return true;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000B59B8 File Offset: 0x000B3BB8
		public override void AddEventListener(ValueWatcher.IMjJEctvEbDfgGEmKZMRTOHgIvZI eventType, Delegate listener)
		{
			if (eventType != ValueWatcher.IMjJEctvEbDfgGEmKZMRTOHgIvZI.ValueChanged)
			{
				throw new NotImplementedException();
			}
			if (!(listener is Action<T>))
			{
				throw new ArgumentException("listener must be of type Action<" + typeof(T).Name + ">");
			}
			this.ChangedEvent += (Action<T>)listener;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000B5A08 File Offset: 0x000B3C08
		public override void RemoveEventListener(ValueWatcher.IMjJEctvEbDfgGEmKZMRTOHgIvZI eventType, Delegate listener)
		{
			if (eventType != ValueWatcher.IMjJEctvEbDfgGEmKZMRTOHgIvZI.ValueChanged)
			{
				throw new NotImplementedException();
			}
			if (!(listener is Action<T>))
			{
				throw new ArgumentException("listener must be of type Action<" + typeof(T).Name + ">");
			}
			this.ChangedEvent -= (Action<T>)listener;
		}

		// Token: 0x04001C19 RID: 7193
		private static IEqualityComparer<T> zEgjIJTHMkuxVUCyLPlzuFTfhCdC = EqualityComparerNoAlloc<T>.Default;

		// Token: 0x04001C1A RID: 7194
		private bool FnVbBTRpQESlPdwehmAlxdMjazAcA;

		// Token: 0x04001C1B RID: 7195
		private T nXsMDDsANfEXZKDBxjHFKjvmTAlVA;

		// Token: 0x04001C1C RID: 7196
		private bool jikMKejMZzDHQlJtGXRlpoKjAGdU;

		// Token: 0x04001C1D RID: 7197
		private Func<T> IFBEMYaRhIDIQQYVvFALRTkhqgcS;

		// Token: 0x04001C1E RID: 7198
		private Action<T> OrxPpFimlJAebRezngDkMvPxaqzg;
	}
}
