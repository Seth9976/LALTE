using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024D RID: 589
	internal static class RuntimeEventDispatcher
	{
		// Token: 0x060011E8 RID: 4584 RVA: 0x0004688C File Offset: 0x00044A8C
		public static EventDispatcher Create()
		{
			List<IEventDispatchingStrategy> list = new List<IEventDispatchingStrategy>();
			list.Add(new PointerCaptureDispatchingStrategy());
			list.Add(new MouseCaptureDispatchingStrategy());
			list.Add(new KeyboardEventDispatchingStrategy());
			list.Add(new PointerEventDispatchingStrategy());
			list.Add(new MouseEventDispatchingStrategy());
			list.Add(new NavigationEventDispatchingStrategy());
			list.Add(new DefaultDispatchingStrategy());
			return EventDispatcher.CreateForRuntime(list);
		}
	}
}
