using System;

namespace Rewired.Utils.Libraries.TinyJson
{
	// Token: 0x0200047D RID: 1149
	public static class JsonTools
	{
		// Token: 0x06002E96 RID: 11926 RVA: 0x000B29FC File Offset: 0x000B0BFC
		public static T Clone<T>(T obj) where T : class
		{
			if (obj == null)
			{
				return default(T);
			}
			return JsonParser.FromJson<T>(JsonWriter.ToJson(obj));
		}
	}
}
