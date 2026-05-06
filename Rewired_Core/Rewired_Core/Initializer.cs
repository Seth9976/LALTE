using System;
using System.ComponentModel;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000D6 RID: 214
	[Browsable(false)]
	[EditorBrowsable(1)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
	public sealed class Initializer : MonoBehaviour
	{
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00016EBC File Offset: 0x000150BC
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x00016EC4 File Offset: 0x000150C4
		public GameObject inputManagerPrefab
		{
			get
			{
				return this._inputManagerPrefab;
			}
			set
			{
				this._inputManagerPrefab = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00016ECD File Offset: 0x000150CD
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00016ED5 File Offset: 0x000150D5
		public bool destroySelf
		{
			get
			{
				return this._destroySelf;
			}
			set
			{
				this._destroySelf = value;
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00016EDE File Offset: 0x000150DE
		private void Awake()
		{
			this.Initialize();
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0004700C File Offset: 0x0004520C
		public bool Initialize()
		{
			bool flag;
			try
			{
				if (ReInput.isReady)
				{
					flag = false;
				}
				else if (this._inputManagerPrefab == null)
				{
					Logger.LogError("Rewired Input Manager prefab has not been set in the inspector. Cannot initialize Rewired.");
					flag = false;
				}
				else if (UnityTools.GetComponentInSelfOrChildren<InputManager_Base>(this._inputManagerPrefab) == null)
				{
					Logger.LogError("Rewired Input Manager component is missing on the prefab.");
					flag = false;
				}
				else
				{
					GameObject gameObject = UnityTools.Instantiate<GameObject>(this._inputManagerPrefab, base.transform.parent, false);
					if (gameObject == null)
					{
						Logger.LogError("Error instantiating prefab.");
						flag = false;
					}
					else
					{
						string name = gameObject.name;
						if (name.EndsWith("(clone)", 5))
						{
							gameObject.name = name.Substring(0, name.Length - 7);
						}
						InputManager_Base componentInSelfOrChildren = UnityTools.GetComponentInSelfOrChildren<InputManager_Base>(gameObject);
						if (componentInSelfOrChildren != null)
						{
							componentInSelfOrChildren.DontDestroyOnLoad();
						}
						flag = true;
					}
				}
			}
			catch
			{
				flag = false;
			}
			finally
			{
				if (this.destroySelf)
				{
					Object.Destroy(base.gameObject);
				}
			}
			return flag;
		}

		// Token: 0x040005AB RID: 1451
		[SerializeField]
		private GameObject _inputManagerPrefab;

		// Token: 0x040005AC RID: 1452
		[SerializeField]
		private bool _destroySelf = true;
	}
}
