using System;
using System.ComponentModel;

namespace Rewired.Utils.Classes
{
	// Token: 0x02000484 RID: 1156
	[Browsable(false)]
	[EditorBrowsable(1)]
	public abstract class CodeHelper
	{
		// Token: 0x06002EAC RID: 11948 RVA: 0x00031CE3 File Offset: 0x0002FEE3
		[Browsable(false)]
		[EditorBrowsable(1)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000315E7 File Offset: 0x0002F7E7
		[Browsable(false)]
		[EditorBrowsable(1)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x00031CEC File Offset: 0x0002FEEC
		[EditorBrowsable(1)]
		[Browsable(false)]
		public override string ToString()
		{
			return base.ToString();
		}
	}
}
