using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class ParameterOverride<T> : ParameterOverride
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00009A14 File Offset: 0x00007C14
		public ParameterOverride()
			: this(default(T), false)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00009A31 File Offset: 0x00007C31
		public ParameterOverride(T value)
			: this(value, false)
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00009A3B File Offset: 0x00007C3B
		public ParameterOverride(T value, bool overrideState)
		{
			this.value = value;
			this.overrideState = overrideState;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00009A51 File Offset: 0x00007C51
		internal override void Interp(ParameterOverride from, ParameterOverride to, float t)
		{
			this.Interp(from.GetValue<T>(), to.GetValue<T>(), t);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00009A66 File Offset: 0x00007C66
		public virtual void Interp(T from, T to, float t)
		{
			this.value = ((t > 0f) ? to : from);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00009A7A File Offset: 0x00007C7A
		public void Override(T x)
		{
			this.overrideState = true;
			this.value = x;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00009A8A File Offset: 0x00007C8A
		internal override void SetValue(ParameterOverride parameter)
		{
			this.value = parameter.GetValue<T>();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00009A98 File Offset: 0x00007C98
		public override int GetHash()
		{
			return (17 * 23 + this.overrideState.GetHashCode()) * 23 + this.value.GetHashCode();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00009AC0 File Offset: 0x00007CC0
		public static implicit operator T(ParameterOverride<T> prop)
		{
			return prop.value;
		}

		// Token: 0x04000115 RID: 277
		public T value;
	}
}
