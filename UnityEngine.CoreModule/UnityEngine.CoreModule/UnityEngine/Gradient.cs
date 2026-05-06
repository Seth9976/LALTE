using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001C3 RID: 451
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Export/Math/Gradient.bindings.h")]
	[StructLayout(0)]
	public class Gradient : IEquatable<Gradient>
	{
		// Token: 0x060013BC RID: 5052
		[FreeFunction(Name = "Gradient_Bindings::Init", IsThreadSafe = true)]
		[MethodImpl(4096)]
		private static extern IntPtr Init();

		// Token: 0x060013BD RID: 5053
		[FreeFunction(Name = "Gradient_Bindings::Cleanup", IsThreadSafe = true, HasExplicitThis = true)]
		[MethodImpl(4096)]
		private extern void Cleanup();

		// Token: 0x060013BE RID: 5054
		[FreeFunction("Gradient_Bindings::Internal_Equals", IsThreadSafe = true, HasExplicitThis = true)]
		[MethodImpl(4096)]
		private extern bool Internal_Equals(IntPtr other);

		// Token: 0x060013BF RID: 5055 RVA: 0x0001C6F7 File Offset: 0x0001A8F7
		[RequiredByNativeCode]
		public Gradient()
		{
			this.m_Ptr = Gradient.Init();
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0001C70C File Offset: 0x0001A90C
		~Gradient()
		{
			this.Cleanup();
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0001C73C File Offset: 0x0001A93C
		[FreeFunction(Name = "Gradient_Bindings::Evaluate", IsThreadSafe = true, HasExplicitThis = true)]
		public Color Evaluate(float time)
		{
			Color color;
			this.Evaluate_Injected(time, out color);
			return color;
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060013C2 RID: 5058
		// (set) Token: 0x060013C3 RID: 5059
		public extern GradientColorKey[] colorKeys
		{
			[FreeFunction("Gradient_Bindings::GetColorKeys", IsThreadSafe = true, HasExplicitThis = true)]
			[MethodImpl(4096)]
			get;
			[FreeFunction("Gradient_Bindings::SetColorKeys", IsThreadSafe = true, HasExplicitThis = true)]
			[MethodImpl(4096)]
			[param: Unmarshalled]
			set;
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060013C4 RID: 5060
		// (set) Token: 0x060013C5 RID: 5061
		public extern GradientAlphaKey[] alphaKeys
		{
			[FreeFunction("Gradient_Bindings::GetAlphaKeys", IsThreadSafe = true, HasExplicitThis = true)]
			[MethodImpl(4096)]
			get;
			[FreeFunction("Gradient_Bindings::SetAlphaKeys", IsThreadSafe = true, HasExplicitThis = true)]
			[MethodImpl(4096)]
			[param: Unmarshalled]
			set;
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060013C6 RID: 5062
		// (set) Token: 0x060013C7 RID: 5063
		[NativeProperty(IsThreadSafe = true)]
		public extern GradientMode mode
		{
			[MethodImpl(4096)]
			get;
			[MethodImpl(4096)]
			set;
		}

		// Token: 0x060013C8 RID: 5064
		[FreeFunction(Name = "Gradient_Bindings::SetKeys", IsThreadSafe = true, HasExplicitThis = true)]
		[MethodImpl(4096)]
		public extern void SetKeys([Unmarshalled] GradientColorKey[] colorKeys, [Unmarshalled] GradientAlphaKey[] alphaKeys);

		// Token: 0x060013C9 RID: 5065 RVA: 0x0001C754 File Offset: 0x0001A954
		public override bool Equals(object o)
		{
			bool flag = o == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this == o;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = o.GetType() != base.GetType();
					flag2 = !flag4 && this.Equals((Gradient)o);
				}
			}
			return flag2;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0001C7A8 File Offset: 0x0001A9A8
		public bool Equals(Gradient other)
		{
			bool flag = other == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this == other;
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = this.m_Ptr.Equals(other.m_Ptr);
					flag2 = flag4 || this.Internal_Equals(other.m_Ptr);
				}
			}
			return flag2;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0001C800 File Offset: 0x0001AA00
		public override int GetHashCode()
		{
			return this.m_Ptr.GetHashCode();
		}

		// Token: 0x060013CC RID: 5068
		[MethodImpl(4096)]
		private extern void Evaluate_Injected(float time, out Color ret);

		// Token: 0x0400074B RID: 1867
		internal IntPtr m_Ptr;
	}
}
