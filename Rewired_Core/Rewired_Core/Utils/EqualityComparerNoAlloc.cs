using System;
using System.Collections;
using System.Collections.Generic;

namespace Rewired.Utils
{
	// Token: 0x02000469 RID: 1129
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal static class EqualityComparerNoAlloc<T>
	{
		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002E32 RID: 11826 RVA: 0x000B1DFC File Offset: 0x000AFFFC
		public static IEqualityComparer<T> Default
		{
			get
			{
				Type typeFromHandle = typeof(T);
				if (typeFromHandle == typeof(int))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.vBDOTqgmDbOFaHvuetMKZIfUCajc.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(long))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(uint))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.KYzMNrDvUWBuuRBILyVufheUYNXq.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(ulong))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.xCfViOpNGNQfsFcJYstuDnzGyisH.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(float))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.qSNkpcLmIZnoXQnHGdHjnIyEQluM.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(double))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(byte))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.xMZoYFzSCpojImtpDiDaqVZWcvtX.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(sbyte))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(bool))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				if (typeFromHandle == typeof(IntPtr))
				{
					return (IEqualityComparer<T>)EqualityComparerNoAlloc<T>.BmpdzOuvhcznUbdiSLMoOpGYeLzz.yuhWdZJBSrvuNmXQgVGqqxKkNvSo;
				}
				return EqualityComparer<T>.Default;
			}
		}

		// Token: 0x0200046A RID: 1130
		private class vBDOTqgmDbOFaHvuetMKZIfUCajc : IEqualityComparer, IEqualityComparer<int>
		{
			// Token: 0x17000A1B RID: 2587
			// (get) Token: 0x06002E33 RID: 11827 RVA: 0x00031660 File Offset: 0x0002F860
			public static EqualityComparerNoAlloc<\u0001>.vBDOTqgmDbOFaHvuetMKZIfUCajc yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.vBDOTqgmDbOFaHvuetMKZIfUCajc vBDOTqgmDbOFaHvuetMKZIfUCajc;
					if ((vBDOTqgmDbOFaHvuetMKZIfUCajc = EqualityComparerNoAlloc<\u0001>.vBDOTqgmDbOFaHvuetMKZIfUCajc.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						vBDOTqgmDbOFaHvuetMKZIfUCajc = (EqualityComparerNoAlloc<\u0001>.vBDOTqgmDbOFaHvuetMKZIfUCajc.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.vBDOTqgmDbOFaHvuetMKZIfUCajc());
					}
					return vBDOTqgmDbOFaHvuetMKZIfUCajc;
				}
			}

			// Token: 0x06002E34 RID: 11828 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(int x, int y)
			{
				return x == y;
			}

			// Token: 0x06002E35 RID: 11829 RVA: 0x0003167C File Offset: 0x0002F87C
			public int GetHashCode(int obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E36 RID: 11830 RVA: 0x00031685 File Offset: 0x0002F885
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is int && y is int && this.Equals((int)x, (int)y);
			}

			// Token: 0x06002E37 RID: 11831 RVA: 0x000316B5 File Offset: 0x0002F8B5
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is int))
				{
					return 0;
				}
				return this.GetHashCode((int)obj);
			}

			// Token: 0x04001B5D RID: 7005
			private static EqualityComparerNoAlloc<\u0001>.vBDOTqgmDbOFaHvuetMKZIfUCajc pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x0200046B RID: 1131
		private class WXbCgFFvMlfTYxopMGbOgGzkqTSkA : IEqualityComparer, IEqualityComparer<ulong>
		{
			// Token: 0x17000A1C RID: 2588
			// (get) Token: 0x06002E39 RID: 11833 RVA: 0x000316D0 File Offset: 0x0002F8D0
			public static EqualityComparerNoAlloc<\u0001>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA wxbCgFFvMlfTYxopMGbOgGzkqTSkA;
					if ((wxbCgFFvMlfTYxopMGbOgGzkqTSkA = EqualityComparerNoAlloc<\u0001>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						wxbCgFFvMlfTYxopMGbOgGzkqTSkA = (EqualityComparerNoAlloc<\u0001>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA());
					}
					return wxbCgFFvMlfTYxopMGbOgGzkqTSkA;
				}
			}

			// Token: 0x06002E3A RID: 11834 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(ulong x, ulong y)
			{
				return x == y;
			}

			// Token: 0x06002E3B RID: 11835 RVA: 0x000316E6 File Offset: 0x0002F8E6
			public int GetHashCode(ulong obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E3C RID: 11836 RVA: 0x000316EF File Offset: 0x0002F8EF
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is ulong && y is ulong && this.Equals((ulong)x, (ulong)y);
			}

			// Token: 0x06002E3D RID: 11837 RVA: 0x0003171F File Offset: 0x0002F91F
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is ulong))
				{
					return 0;
				}
				return this.GetHashCode((ulong)obj);
			}

			// Token: 0x04001B5E RID: 7006
			private static EqualityComparerNoAlloc<\u0001>.WXbCgFFvMlfTYxopMGbOgGzkqTSkA pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x0200046C RID: 1132
		private class KYzMNrDvUWBuuRBILyVufheUYNXq : IEqualityComparer, IEqualityComparer<uint>
		{
			// Token: 0x17000A1D RID: 2589
			// (get) Token: 0x06002E3F RID: 11839 RVA: 0x0003173A File Offset: 0x0002F93A
			public static EqualityComparerNoAlloc<\u0001>.KYzMNrDvUWBuuRBILyVufheUYNXq yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.KYzMNrDvUWBuuRBILyVufheUYNXq kyzMNrDvUWBuuRBILyVufheUYNXq;
					if ((kyzMNrDvUWBuuRBILyVufheUYNXq = EqualityComparerNoAlloc<\u0001>.KYzMNrDvUWBuuRBILyVufheUYNXq.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						kyzMNrDvUWBuuRBILyVufheUYNXq = (EqualityComparerNoAlloc<\u0001>.KYzMNrDvUWBuuRBILyVufheUYNXq.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.KYzMNrDvUWBuuRBILyVufheUYNXq());
					}
					return kyzMNrDvUWBuuRBILyVufheUYNXq;
				}
			}

			// Token: 0x06002E40 RID: 11840 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(uint x, uint y)
			{
				return x == y;
			}

			// Token: 0x06002E41 RID: 11841 RVA: 0x00031750 File Offset: 0x0002F950
			public int GetHashCode(uint obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E42 RID: 11842 RVA: 0x00031759 File Offset: 0x0002F959
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is uint && y is uint && this.Equals((uint)x, (uint)y);
			}

			// Token: 0x06002E43 RID: 11843 RVA: 0x00031789 File Offset: 0x0002F989
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is uint))
				{
					return 0;
				}
				return this.GetHashCode((uint)obj);
			}

			// Token: 0x04001B5F RID: 7007
			private static EqualityComparerNoAlloc<\u0001>.KYzMNrDvUWBuuRBILyVufheUYNXq pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x0200046D RID: 1133
		private class xCfViOpNGNQfsFcJYstuDnzGyisH : IEqualityComparer, IEqualityComparer<ulong>
		{
			// Token: 0x17000A1E RID: 2590
			// (get) Token: 0x06002E45 RID: 11845 RVA: 0x000317A4 File Offset: 0x0002F9A4
			public static EqualityComparerNoAlloc<\u0001>.xCfViOpNGNQfsFcJYstuDnzGyisH yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.xCfViOpNGNQfsFcJYstuDnzGyisH xCfViOpNGNQfsFcJYstuDnzGyisH;
					if ((xCfViOpNGNQfsFcJYstuDnzGyisH = EqualityComparerNoAlloc<\u0001>.xCfViOpNGNQfsFcJYstuDnzGyisH.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						xCfViOpNGNQfsFcJYstuDnzGyisH = (EqualityComparerNoAlloc<\u0001>.xCfViOpNGNQfsFcJYstuDnzGyisH.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.xCfViOpNGNQfsFcJYstuDnzGyisH());
					}
					return xCfViOpNGNQfsFcJYstuDnzGyisH;
				}
			}

			// Token: 0x06002E46 RID: 11846 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(ulong x, ulong y)
			{
				return x == y;
			}

			// Token: 0x06002E47 RID: 11847 RVA: 0x000316E6 File Offset: 0x0002F8E6
			public int GetHashCode(ulong obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E48 RID: 11848 RVA: 0x000317BA File Offset: 0x0002F9BA
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is ulong && y is ulong && this.Equals((ulong)x, (ulong)y);
			}

			// Token: 0x06002E49 RID: 11849 RVA: 0x000317EA File Offset: 0x0002F9EA
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is ulong))
				{
					return 0;
				}
				return this.GetHashCode((ulong)obj);
			}

			// Token: 0x04001B60 RID: 7008
			private static EqualityComparerNoAlloc<\u0001>.xCfViOpNGNQfsFcJYstuDnzGyisH pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x0200046E RID: 1134
		private class qSNkpcLmIZnoXQnHGdHjnIyEQluM : IEqualityComparer, IEqualityComparer<float>
		{
			// Token: 0x17000A1F RID: 2591
			// (get) Token: 0x06002E4B RID: 11851 RVA: 0x00031805 File Offset: 0x0002FA05
			public static EqualityComparerNoAlloc<\u0001>.qSNkpcLmIZnoXQnHGdHjnIyEQluM yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.qSNkpcLmIZnoXQnHGdHjnIyEQluM qSNkpcLmIZnoXQnHGdHjnIyEQluM;
					if ((qSNkpcLmIZnoXQnHGdHjnIyEQluM = EqualityComparerNoAlloc<\u0001>.qSNkpcLmIZnoXQnHGdHjnIyEQluM.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						qSNkpcLmIZnoXQnHGdHjnIyEQluM = (EqualityComparerNoAlloc<\u0001>.qSNkpcLmIZnoXQnHGdHjnIyEQluM.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.qSNkpcLmIZnoXQnHGdHjnIyEQluM());
					}
					return qSNkpcLmIZnoXQnHGdHjnIyEQluM;
				}
			}

			// Token: 0x06002E4C RID: 11852 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(float x, float y)
			{
				return x == y;
			}

			// Token: 0x06002E4D RID: 11853 RVA: 0x0003181B File Offset: 0x0002FA1B
			public int GetHashCode(float obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E4E RID: 11854 RVA: 0x00031824 File Offset: 0x0002FA24
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is float && y is float && this.Equals((float)x, (float)y);
			}

			// Token: 0x06002E4F RID: 11855 RVA: 0x00031854 File Offset: 0x0002FA54
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is float))
				{
					return 0;
				}
				return this.GetHashCode((float)obj);
			}

			// Token: 0x04001B61 RID: 7009
			private static EqualityComparerNoAlloc<\u0001>.qSNkpcLmIZnoXQnHGdHjnIyEQluM pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x0200046F RID: 1135
		private class tmocgsdlPDMbEJTrrdbsMMgfoBsFA : IEqualityComparer, IEqualityComparer<double>
		{
			// Token: 0x17000A20 RID: 2592
			// (get) Token: 0x06002E51 RID: 11857 RVA: 0x0003186F File Offset: 0x0002FA6F
			public static EqualityComparerNoAlloc<\u0001>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA tmocgsdlPDMbEJTrrdbsMMgfoBsFA;
					if ((tmocgsdlPDMbEJTrrdbsMMgfoBsFA = EqualityComparerNoAlloc<\u0001>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						tmocgsdlPDMbEJTrrdbsMMgfoBsFA = (EqualityComparerNoAlloc<\u0001>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA());
					}
					return tmocgsdlPDMbEJTrrdbsMMgfoBsFA;
				}
			}

			// Token: 0x06002E52 RID: 11858 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(double x, double y)
			{
				return x == y;
			}

			// Token: 0x06002E53 RID: 11859 RVA: 0x00031885 File Offset: 0x0002FA85
			public int GetHashCode(double obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E54 RID: 11860 RVA: 0x0003188E File Offset: 0x0002FA8E
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is double && y is double && this.Equals((double)x, (double)y);
			}

			// Token: 0x06002E55 RID: 11861 RVA: 0x000318BE File Offset: 0x0002FABE
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is double))
				{
					return 0;
				}
				return this.GetHashCode((double)obj);
			}

			// Token: 0x04001B62 RID: 7010
			private static EqualityComparerNoAlloc<\u0001>.tmocgsdlPDMbEJTrrdbsMMgfoBsFA pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x02000470 RID: 1136
		private class xMZoYFzSCpojImtpDiDaqVZWcvtX : IEqualityComparer, IEqualityComparer<byte>
		{
			// Token: 0x17000A21 RID: 2593
			// (get) Token: 0x06002E57 RID: 11863 RVA: 0x000318D9 File Offset: 0x0002FAD9
			public static EqualityComparerNoAlloc<\u0001>.xMZoYFzSCpojImtpDiDaqVZWcvtX yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.xMZoYFzSCpojImtpDiDaqVZWcvtX xMZoYFzSCpojImtpDiDaqVZWcvtX;
					if ((xMZoYFzSCpojImtpDiDaqVZWcvtX = EqualityComparerNoAlloc<\u0001>.xMZoYFzSCpojImtpDiDaqVZWcvtX.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						xMZoYFzSCpojImtpDiDaqVZWcvtX = (EqualityComparerNoAlloc<\u0001>.xMZoYFzSCpojImtpDiDaqVZWcvtX.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.xMZoYFzSCpojImtpDiDaqVZWcvtX());
					}
					return xMZoYFzSCpojImtpDiDaqVZWcvtX;
				}
			}

			// Token: 0x06002E58 RID: 11864 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(byte x, byte y)
			{
				return x == y;
			}

			// Token: 0x06002E59 RID: 11865 RVA: 0x000318EF File Offset: 0x0002FAEF
			public int GetHashCode(byte obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E5A RID: 11866 RVA: 0x000318F8 File Offset: 0x0002FAF8
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is byte && y is byte && this.Equals((byte)x, (byte)y);
			}

			// Token: 0x06002E5B RID: 11867 RVA: 0x00031928 File Offset: 0x0002FB28
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is byte))
				{
					return 0;
				}
				return this.GetHashCode((byte)obj);
			}

			// Token: 0x04001B63 RID: 7011
			private static EqualityComparerNoAlloc<\u0001>.xMZoYFzSCpojImtpDiDaqVZWcvtX pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x02000471 RID: 1137
		private class ctdRhMvbRtCWSHNOMHPmxsXiWvxDA : IEqualityComparer, IEqualityComparer<sbyte>
		{
			// Token: 0x17000A22 RID: 2594
			// (get) Token: 0x06002E5D RID: 11869 RVA: 0x00031943 File Offset: 0x0002FB43
			public static EqualityComparerNoAlloc<\u0001>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA ctdRhMvbRtCWSHNOMHPmxsXiWvxDA;
					if ((ctdRhMvbRtCWSHNOMHPmxsXiWvxDA = EqualityComparerNoAlloc<\u0001>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						ctdRhMvbRtCWSHNOMHPmxsXiWvxDA = (EqualityComparerNoAlloc<\u0001>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA());
					}
					return ctdRhMvbRtCWSHNOMHPmxsXiWvxDA;
				}
			}

			// Token: 0x06002E5E RID: 11870 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(sbyte x, sbyte y)
			{
				return x == y;
			}

			// Token: 0x06002E5F RID: 11871 RVA: 0x00031959 File Offset: 0x0002FB59
			public int GetHashCode(sbyte obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E60 RID: 11872 RVA: 0x00031962 File Offset: 0x0002FB62
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is sbyte && y is sbyte && this.Equals((sbyte)x, (sbyte)y);
			}

			// Token: 0x06002E61 RID: 11873 RVA: 0x00031992 File Offset: 0x0002FB92
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is sbyte))
				{
					return 0;
				}
				return this.GetHashCode((sbyte)obj);
			}

			// Token: 0x04001B64 RID: 7012
			private static EqualityComparerNoAlloc<\u0001>.ctdRhMvbRtCWSHNOMHPmxsXiWvxDA pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x02000472 RID: 1138
		private class RoqRNnWdNaMxOLGXYpaeoDrjdsQS : IEqualityComparer, IEqualityComparer<bool>
		{
			// Token: 0x17000A23 RID: 2595
			// (get) Token: 0x06002E63 RID: 11875 RVA: 0x000319AD File Offset: 0x0002FBAD
			public static EqualityComparerNoAlloc<\u0001>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS roqRNnWdNaMxOLGXYpaeoDrjdsQS;
					if ((roqRNnWdNaMxOLGXYpaeoDrjdsQS = EqualityComparerNoAlloc<\u0001>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						roqRNnWdNaMxOLGXYpaeoDrjdsQS = (EqualityComparerNoAlloc<\u0001>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS());
					}
					return roqRNnWdNaMxOLGXYpaeoDrjdsQS;
				}
			}

			// Token: 0x06002E64 RID: 11876 RVA: 0x00031676 File Offset: 0x0002F876
			public bool Equals(bool x, bool y)
			{
				return x == y;
			}

			// Token: 0x06002E65 RID: 11877 RVA: 0x000319C3 File Offset: 0x0002FBC3
			public int GetHashCode(bool obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E66 RID: 11878 RVA: 0x000319CC File Offset: 0x0002FBCC
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is bool && y is bool && this.Equals((bool)x, (bool)y);
			}

			// Token: 0x06002E67 RID: 11879 RVA: 0x000319FC File Offset: 0x0002FBFC
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is bool))
				{
					return 0;
				}
				return this.GetHashCode((bool)obj);
			}

			// Token: 0x04001B65 RID: 7013
			private static EqualityComparerNoAlloc<\u0001>.RoqRNnWdNaMxOLGXYpaeoDrjdsQS pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}

		// Token: 0x02000473 RID: 1139
		private class BmpdzOuvhcznUbdiSLMoOpGYeLzz : IEqualityComparer, IEqualityComparer<IntPtr>
		{
			// Token: 0x17000A24 RID: 2596
			// (get) Token: 0x06002E69 RID: 11881 RVA: 0x00031A17 File Offset: 0x0002FC17
			public static EqualityComparerNoAlloc<\u0001>.BmpdzOuvhcznUbdiSLMoOpGYeLzz yuhWdZJBSrvuNmXQgVGqqxKkNvSo
			{
				get
				{
					EqualityComparerNoAlloc<\u0001>.BmpdzOuvhcznUbdiSLMoOpGYeLzz bmpdzOuvhcznUbdiSLMoOpGYeLzz;
					if ((bmpdzOuvhcznUbdiSLMoOpGYeLzz = EqualityComparerNoAlloc<\u0001>.BmpdzOuvhcznUbdiSLMoOpGYeLzz.pzIfoKKpPugDWNbDxTaJArJDMIlbb) == null)
					{
						bmpdzOuvhcznUbdiSLMoOpGYeLzz = (EqualityComparerNoAlloc<\u0001>.BmpdzOuvhcznUbdiSLMoOpGYeLzz.pzIfoKKpPugDWNbDxTaJArJDMIlbb = new EqualityComparerNoAlloc<\u0001>.BmpdzOuvhcznUbdiSLMoOpGYeLzz());
					}
					return bmpdzOuvhcznUbdiSLMoOpGYeLzz;
				}
			}

			// Token: 0x06002E6A RID: 11882 RVA: 0x00031A2D File Offset: 0x0002FC2D
			public bool Equals(IntPtr x, IntPtr y)
			{
				return x == y;
			}

			// Token: 0x06002E6B RID: 11883 RVA: 0x00031A36 File Offset: 0x0002FC36
			public int GetHashCode(IntPtr obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06002E6C RID: 11884 RVA: 0x00031A3F File Offset: 0x0002FC3F
			bool IEqualityComparer.Equals(object x, object y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x is IntPtr && y is IntPtr && this.Equals((IntPtr)x, (IntPtr)y);
			}

			// Token: 0x06002E6D RID: 11885 RVA: 0x00031A6F File Offset: 0x0002FC6F
			int IEqualityComparer.GetHashCode(object obj)
			{
				if (obj == null || !(obj is IntPtr))
				{
					return 0;
				}
				return this.GetHashCode((IntPtr)obj);
			}

			// Token: 0x04001B66 RID: 7014
			private static EqualityComparerNoAlloc<\u0001>.BmpdzOuvhcznUbdiSLMoOpGYeLzz pzIfoKKpPugDWNbDxTaJArJDMIlbb;
		}
	}
}
