using System;
using Rewired.Utils.Classes.Data;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x020004A1 RID: 1185
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class EnumNameValueCache<TEnum> where TEnum : struct, IFormattable, IComparable
	{
		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x00032C5F File Offset: 0x00030E5F
		public static EnumNameValueCache<TEnum> Default
		{
			get
			{
				EnumNameValueCache<TEnum> enumNameValueCache;
				if ((enumNameValueCache = EnumNameValueCache<TEnum>.WRVwzruuKquSXkilBYWhYYBeMdvv) == null)
				{
					enumNameValueCache = (EnumNameValueCache<TEnum>.WRVwzruuKquSXkilBYWhYYBeMdvv = new EnumNameValueCache<TEnum>());
				}
				return enumNameValueCache;
			}
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x00032C75 File Offset: 0x00030E75
		public static void Free()
		{
			EnumNameValueCache<TEnum>.WRVwzruuKquSXkilBYWhYYBeMdvv = null;
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x00032C7D File Offset: 0x00030E7D
		public int Count
		{
			get
			{
				return this.pbVABimeyPfeNYMEkmROqskXcHUW.Length;
			}
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x000B57DC File Offset: 0x000B39DC
		private EnumNameValueCache()
		{
			Type typeFromHandle = typeof(TEnum);
			if (!EnumTools.IsEnum(typeFromHandle))
			{
				throw new Exception("enumType is not an enum type.");
			}
			Type underlyingEnumType = ReflectionTools.GetUnderlyingEnumType(typeFromHandle);
			this.ZWabJysKKVnCPokxQjsQgbYXhDgs = Enum.GetNames(typeFromHandle);
			TEnum[] array = (TEnum[])Enum.GetValues(typeFromHandle);
			this.ySqgvpqGISLIszbmPLdKuGJWbZqj = new ADictionary<string, TEnum>();
			this.pbVABimeyPfeNYMEkmROqskXcHUW = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				this.pbVABimeyPfeNYMEkmROqskXcHUW[i] = MiscTools.ToLongUnchecked(Convert.ChangeType(array[i], underlyingEnumType));
				this.ySqgvpqGISLIszbmPLdKuGJWbZqj.Add(this.ZWabJysKKVnCPokxQjsQgbYXhDgs[i], array[i]);
			}
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x00032C87 File Offset: 0x00030E87
		public TEnum GetValue(string name)
		{
			return this.ySqgvpqGISLIszbmPLdKuGJWbZqj[name];
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x00032C95 File Offset: 0x00030E95
		public bool TryGetValue(string name, out TEnum value)
		{
			return this.ySqgvpqGISLIszbmPLdKuGJWbZqj.TryGetValue(name, out value);
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000B588C File Offset: 0x000B3A8C
		public string GetName(long value)
		{
			int num = this.IndexOf(value);
			if (num < 0)
			{
				throw new Exception("The value does not exist in the enum.");
			}
			return this.ZWabJysKKVnCPokxQjsQgbYXhDgs[num];
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000B58B8 File Offset: 0x000B3AB8
		public bool TryGetName(long value, out string name)
		{
			int num = this.IndexOf(value);
			if (num < 0)
			{
				name = string.Empty;
				return false;
			}
			name = this.ZWabJysKKVnCPokxQjsQgbYXhDgs[num];
			return true;
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x00032CA4 File Offset: 0x00030EA4
		public TEnum GetValueAt(int index)
		{
			if (index >= this.pbVABimeyPfeNYMEkmROqskXcHUW.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.ySqgvpqGISLIszbmPLdKuGJWbZqj[this.ZWabJysKKVnCPokxQjsQgbYXhDgs[index]];
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00032CCF File Offset: 0x00030ECF
		public string GetNameAt(int index)
		{
			if (index >= this.pbVABimeyPfeNYMEkmROqskXcHUW.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.ZWabJysKKVnCPokxQjsQgbYXhDgs[index];
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x00032CEF File Offset: 0x00030EEF
		public int IndexOf(string name)
		{
			return Array.IndexOf<string>(this.ZWabJysKKVnCPokxQjsQgbYXhDgs, name);
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x00032CFD File Offset: 0x00030EFD
		public int IndexOf(long value)
		{
			return Array.IndexOf<long>(this.pbVABimeyPfeNYMEkmROqskXcHUW, value);
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x00032D0B File Offset: 0x00030F0B
		public bool Contains(string name)
		{
			return this.ySqgvpqGISLIszbmPLdKuGJWbZqj.ContainsKey(name);
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x00032D19 File Offset: 0x00030F19
		public bool Contains(long value)
		{
			return this.IndexOf(value) >= 0;
		}

		// Token: 0x04001C13 RID: 7187
		private static EnumNameValueCache<TEnum> WRVwzruuKquSXkilBYWhYYBeMdvv;

		// Token: 0x04001C14 RID: 7188
		private readonly ADictionary<string, TEnum> ySqgvpqGISLIszbmPLdKuGJWbZqj;

		// Token: 0x04001C15 RID: 7189
		private readonly string[] ZWabJysKKVnCPokxQjsQgbYXhDgs;

		// Token: 0x04001C16 RID: 7190
		private readonly long[] pbVABimeyPfeNYMEkmROqskXcHUW;
	}
}
