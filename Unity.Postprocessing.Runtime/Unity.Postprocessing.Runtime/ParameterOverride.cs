using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000041 RID: 65
	public abstract class ParameterOverride
	{
		// Token: 0x060000BF RID: 191
		internal abstract void Interp(ParameterOverride from, ParameterOverride to, float t);

		// Token: 0x060000C0 RID: 192
		public abstract int GetHash();

		// Token: 0x060000C1 RID: 193 RVA: 0x000099FB File Offset: 0x00007BFB
		public T GetValue<T>()
		{
			return ((ParameterOverride<T>)this).value;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00009A08 File Offset: 0x00007C08
		protected internal virtual void OnEnable()
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00009A0A File Offset: 0x00007C0A
		protected internal virtual void OnDisable()
		{
		}

		// Token: 0x060000C4 RID: 196
		internal abstract void SetValue(ParameterOverride parameter);

		// Token: 0x04000114 RID: 276
		public bool overrideState;
	}
}
