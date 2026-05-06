using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Rewired.Utils
{
	// Token: 0x02000477 RID: 1143
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class EnumValueHelper<TEnum>
	{
		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002E76 RID: 11894 RVA: 0x00031AE0 File Offset: 0x0002FCE0
		public static EnumValueHelper<TEnum> Default
		{
			get
			{
				EnumValueHelper<TEnum> enumValueHelper;
				if ((enumValueHelper = EnumValueHelper<TEnum>.bxXLThzbZBAnPCgExWePhtmYhFuf) == null)
				{
					enumValueHelper = (EnumValueHelper<TEnum>.bxXLThzbZBAnPCgExWePhtmYhFuf = new EnumValueHelper<TEnum>());
				}
				return enumValueHelper;
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x00031AF6 File Offset: 0x0002FCF6
		public IList<TEnum> values
		{
			get
			{
				return this.oDIdgpsHfKAXcIJOlalMAnvYUHVlA;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x00031AFE File Offset: 0x0002FCFE
		public IList<string> names
		{
			get
			{
				if (this.ebjkINKzDdCPeoInnirINBTggCkN == null)
				{
					this.eDagqYTsRvGJQfcBYOwvrwldKrBi = Enum.GetNames(typeof(TEnum));
					this.ebjkINKzDdCPeoInnirINBTggCkN = new ReadOnlyCollection<string>(this.eDagqYTsRvGJQfcBYOwvrwldKrBi);
				}
				return this.ebjkINKzDdCPeoInnirINBTggCkN;
			}
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x000B2080 File Offset: 0x000B0280
		public EnumValueHelper()
		{
			if (!EnumTools.IsEnum(typeof(TEnum)))
			{
				throw new ArgumentException("TEnum must be an enum type.");
			}
			this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA = (TEnum[])Enum.GetValues(typeof(TEnum));
			this.oDIdgpsHfKAXcIJOlalMAnvYUHVlA = new ReadOnlyCollection<TEnum>(this.WPbQLgVnTZAoicpxHVoxMhyYhOHUA);
		}

		// Token: 0x04001B6A RID: 7018
		private static EnumValueHelper<TEnum> bxXLThzbZBAnPCgExWePhtmYhFuf;

		// Token: 0x04001B6B RID: 7019
		private TEnum[] WPbQLgVnTZAoicpxHVoxMhyYhOHUA;

		// Token: 0x04001B6C RID: 7020
		private ReadOnlyCollection<TEnum> oDIdgpsHfKAXcIJOlalMAnvYUHVlA;

		// Token: 0x04001B6D RID: 7021
		private string[] eDagqYTsRvGJQfcBYOwvrwldKrBi;

		// Token: 0x04001B6E RID: 7022
		private ReadOnlyCollection<string> ebjkINKzDdCPeoInnirINBTggCkN;
	}
}
