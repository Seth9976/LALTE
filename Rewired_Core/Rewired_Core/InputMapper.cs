using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000138 RID: 312
	public sealed class InputMapper
	{
		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0001B2EA File Offset: 0x000194EA
		public static InputMapper Default
		{
			get
			{
				InputMapper inputMapper;
				if ((inputMapper = InputMapper.bxXLThzbZBAnPCgExWePhtmYhFuf) == null)
				{
					inputMapper = (InputMapper.bxXLThzbZBAnPCgExWePhtmYhFuf = new InputMapper(true));
				}
				return inputMapper;
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0001B301 File Offset: 0x00019501
		private static int QplBjIjGxGSgFWDQemPaQhvOhwOmA()
		{
			int qbNAeQRKyATDhRZgVonKyMQPfStL = InputMapper.QbNAeQRKyATDhRZgVonKyMQPfStL;
			if (InputMapper.QbNAeQRKyATDhRZgVonKyMQPfStL == 2147483647)
			{
				InputMapper.QbNAeQRKyATDhRZgVonKyMQPfStL = 0;
				return qbNAeQRKyATDhRZgVonKyMQPfStL;
			}
			InputMapper.QbNAeQRKyATDhRZgVonKyMQPfStL++;
			return qbNAeQRKyATDhRZgVonKyMQPfStL;
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x0005C134 File Offset: 0x0005A334
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x0001B327 File Offset: 0x00019527
		public InputMapper.Options options
		{
			get
			{
				InputMapper.Options options;
				if ((options = this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA) == null)
				{
					if (!this.nnOMNtSzswEQLeaFpazlgNAdzhkZ)
					{
						return this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA = InputMapper.Default.options.Clone();
					}
					options = (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA = new InputMapper.Options());
				}
				return options;
			}
			set
			{
				this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0001B330 File Offset: 0x00019530
		public InputMapper.Context mappingContext
		{
			get
			{
				return this.dZaDPCnUCoRembtYDBMrfnRUPxwJ.tYqrFxaKzPEUDcKGgtvkFuHaLsKYA;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0001B33D File Offset: 0x0001953D
		public InputMapper.Status status
		{
			get
			{
				return this.dZaDPCnUCoRembtYDBMrfnRUPxwJ.zJACJKHSFjLDDBbSVddcgXtYPFml;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0001B34A File Offset: 0x0001954A
		public float timeRemaining
		{
			get
			{
				return this.dZaDPCnUCoRembtYDBMrfnRUPxwJ.mqmCVViyAkFvURwmQXnKPwNwYvmt;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x0001B357 File Offset: 0x00019557
		internal int NHvzsbMPCSvpkuzvqSnibRBvdYiN
		{
			get
			{
				return this.lwrGIYJAKUWIrjLwslDMHYEFpPeRA;
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000D37 RID: 3383 RVA: 0x0005C17C File Offset: 0x0005A37C
		// (remove) Token: 0x06000D38 RID: 3384 RVA: 0x0005C1B4 File Offset: 0x0005A3B4
		public event Action<InputMapper.InputMappedEventData> InputMappedEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.InputMapped;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.InputMappedEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.InputMapped;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.InputMappedEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000D39 RID: 3385 RVA: 0x0005C1EC File Offset: 0x0005A3EC
		// (remove) Token: 0x06000D3A RID: 3386 RVA: 0x0005C224 File Offset: 0x0005A424
		public event Action<InputMapper.ErrorEventData> ErrorEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Error;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.ErrorEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Error;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.ErrorEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000D3B RID: 3387 RVA: 0x0005C25C File Offset: 0x0005A45C
		// (remove) Token: 0x06000D3C RID: 3388 RVA: 0x0005C294 File Offset: 0x0005A494
		public event Action<InputMapper.CanceledEventData> CanceledEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Canceled;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.CanceledEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Canceled;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.CanceledEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000D3D RID: 3389 RVA: 0x0005C2CC File Offset: 0x0005A4CC
		// (remove) Token: 0x06000D3E RID: 3390 RVA: 0x0005C304 File Offset: 0x0005A504
		public event Action<InputMapper.TimedOutEventData> TimedOutEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.TimedOut;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.TimedOutEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.TimedOut;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.TimedOutEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000D3F RID: 3391 RVA: 0x0005C33C File Offset: 0x0005A53C
		// (remove) Token: 0x06000D40 RID: 3392 RVA: 0x0005C374 File Offset: 0x0005A574
		public event Action<InputMapper.StartedEventData> StartedEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Started;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.StartedEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Started;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.StartedEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000D41 RID: 3393 RVA: 0x0005C3AC File Offset: 0x0005A5AC
		// (remove) Token: 0x06000D42 RID: 3394 RVA: 0x0005C3E4 File Offset: 0x0005A5E4
		public event Action<InputMapper.StoppedEventData> StoppedEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Stopped;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.StoppedEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Stopped;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.StoppedEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000D43 RID: 3395 RVA: 0x0005C41C File Offset: 0x0005A61C
		// (remove) Token: 0x06000D44 RID: 3396 RVA: 0x0005C454 File Offset: 0x0005A654
		public event Action<InputMapper.ConflictFoundEventData> ConflictFoundEvent
		{
			add
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.ConflictsFound;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.ConflictFoundEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] + value;
			}
			remove
			{
				if (value == null)
				{
					return;
				}
				InputMapper.mEcgbfxHkchmXudIIQijgrGFRse mEcgbfxHkchmXudIIQijgrGFRse = InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.ConflictsFound;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] = (SafeAction<InputMapper.ConflictFoundEventData>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[mEcgbfxHkchmXudIIQijgrGFRse] - value;
			}
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0001B35F File Offset: 0x0001955F
		public InputMapper()
			: this(false)
		{
			this.lwrGIYJAKUWIrjLwslDMHYEFpPeRA = InputMapper.QplBjIjGxGSgFWDQemPaQhvOhwOmA();
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0005C48C File Offset: 0x0005A68C
		private InputMapper(bool A_1)
		{
			Dictionary<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate> dictionary = new Dictionary<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate>();
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.InputMapped, new SafeAction<InputMapper.InputMappedEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.KnPoWwIvrtuWHWVbUvONOHUFbLJV)));
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Error, new SafeAction<InputMapper.ErrorEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.tuywOnelizjfdqjGZYnhayXumEMh)));
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Canceled, new SafeAction<InputMapper.CanceledEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.RAUSAFRkSVOfshMAidOJcWCnaYsIA)));
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.TimedOut, new SafeAction<InputMapper.TimedOutEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.SIHTEssZOaZmpjKgkDFgbDQIZHYI)));
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Started, new SafeAction<InputMapper.StartedEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.NAuSCWFjIlDmiocKNrqsozfPDUdd)));
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Stopped, new SafeAction<InputMapper.StoppedEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.AULQItbnAZDhOLXrTBLicjoiGdYxA)));
			dictionary.Add(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.ConflictsFound, new SafeAction<InputMapper.ConflictFoundEventData>(new Action<Exception>(InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA.<>9.XQYIawyDShsggsYQLngVbHxULRfG)));
			this.VcYeUAtJfvrFFFVTVCIToqKpLRle = dictionary;
			base..ctor();
			this.nnOMNtSzswEQLeaFpazlgNAdzhkZ = A_1;
			if (this.nnOMNtSzswEQLeaFpazlgNAdzhkZ)
			{
				this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA = new InputMapper.Options();
			}
			this.dZaDPCnUCoRembtYDBMrfnRUPxwJ = new InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC(this, this.VcYeUAtJfvrFFFVTVCIToqKpLRle);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0005C604 File Offset: 0x0005A804
		public void RemoveEventListeners(object listenerOrParent)
		{
			if (listenerOrParent == null)
			{
				return;
			}
			foreach (KeyValuePair<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate> keyValuePair in this.VcYeUAtJfvrFFFVTVCIToqKpLRle)
			{
				keyValuePair.Value.RemoveDelegateOrAllDelegatesFromAnObject(listenerOrParent);
			}
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0005C664 File Offset: 0x0005A864
		public void RemoveAllEventListeners()
		{
			foreach (KeyValuePair<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate> keyValuePair in this.VcYeUAtJfvrFFFVTVCIToqKpLRle)
			{
				keyValuePair.Value.Clear();
			}
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0001B373 File Offset: 0x00019573
		internal void HrYsepvOFJcoCKnoyMozCpamfBWF(object A_1)
		{
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal void xIvCLIBDezqtzUhnTWVzOulkNpXIb()
		{
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0001B377 File Offset: 0x00019577
		public bool Start(InputMapper.Context mappingContext)
		{
			return this.bqgTaFXWfrcSGYSyKAPGsWhkLTeS(mappingContext, (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA != null) ? this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA : InputMapper.Default.options);
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0001B39A File Offset: 0x0001959A
		public void Stop()
		{
			this.dZaDPCnUCoRembtYDBMrfnRUPxwJ.rqWFObpfQlrPXwcDBwMMERLVnmQD("User canceled.");
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0001B3AC File Offset: 0x000195AC
		public void Clear()
		{
			this.Stop();
			this.RemoveAllEventListeners();
			this.xIvCLIBDezqtzUhnTWVzOulkNpXIb();
			this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA = null;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0005C6BC File Offset: 0x0005A8BC
		private bool bqgTaFXWfrcSGYSyKAPGsWhkLTeS(InputMapper.Context A_1, InputMapper.Options A_2)
		{
			if (!ReInput.isReady)
			{
				return false;
			}
			if (A_1 == null)
			{
				Logger.LogError("The Context cannot be null.");
				return false;
			}
			if (A_1.controllerMap == null)
			{
				Logger.LogError("The Controller Map cannot be null.");
				return false;
			}
			if (A_1.actionElementMapToReplace != null && !A_1.controllerMap.ContainsElementMap(A_1.actionElementMapToReplace))
			{
				Logger.LogError("The Action Element Map must belong to the same Controller Map you are passing in.");
				return false;
			}
			bool flag;
			try
			{
				this.dZaDPCnUCoRembtYDBMrfnRUPxwJ.bqgTaFXWfrcSGYSyKAPGsWhkLTeS(A_1, A_2);
				flag = true;
			}
			catch
			{
				this.dZaDPCnUCoRembtYDBMrfnRUPxwJ.rqWFObpfQlrPXwcDBwMMERLVnmQD("Failed to start due to an exception.");
				flag = false;
			}
			return flag;
		}

		// Token: 0x0400085C RID: 2140
		private static InputMapper bxXLThzbZBAnPCgExWePhtmYhFuf;

		// Token: 0x0400085D RID: 2141
		private static int QbNAeQRKyATDhRZgVonKyMQPfStL;

		// Token: 0x0400085E RID: 2142
		private readonly int lwrGIYJAKUWIrjLwslDMHYEFpPeRA;

		// Token: 0x0400085F RID: 2143
		private readonly bool nnOMNtSzswEQLeaFpazlgNAdzhkZ;

		// Token: 0x04000860 RID: 2144
		private readonly InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC dZaDPCnUCoRembtYDBMrfnRUPxwJ;

		// Token: 0x04000861 RID: 2145
		private InputMapper.Options uDMUPgpjFQiqaNbeJAqSuIpehBCeA;

		// Token: 0x04000862 RID: 2146
		private readonly Dictionary<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate> VcYeUAtJfvrFFFVTVCIToqKpLRle;

		// Token: 0x02000139 RID: 313
		public class Context
		{
			// Token: 0x17000394 RID: 916
			// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0001B3C7 File Offset: 0x000195C7
			// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0001B3CF File Offset: 0x000195CF
			public int actionId
			{
				get
				{
					return this.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
				}
				set
				{
					if (this.KszEynymJDXMrjDRNZmjZNFbAdxCA())
					{
						return;
					}
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = value;
				}
			}

			// Token: 0x17000395 RID: 917
			// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0005C754 File Offset: 0x0005A954
			// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0005C784 File Offset: 0x0005A984
			public string actionName
			{
				get
				{
					InputAction action = ReInput.mapping.GetAction(this.WGaCwMFnzJIRwKFtVSKYoRxdFCic);
					if (action == null)
					{
						return string.Empty;
					}
					return action.name;
				}
				set
				{
					if (this.KszEynymJDXMrjDRNZmjZNFbAdxCA())
					{
						return;
					}
					InputAction action = ReInput.mapping.GetAction(value);
					if (action == null)
					{
						this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;
						Logger.LogError("The Action \"" + value + "\" is not a valid Action and cannot be used!");
						return;
					}
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = action.id;
				}
			}

			// Token: 0x17000396 RID: 918
			// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0001B3E1 File Offset: 0x000195E1
			// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0001B3E9 File Offset: 0x000195E9
			public ControllerMap controllerMap
			{
				get
				{
					return this.tFsoHCTfHePtKkQJgAyWMLArbiLv;
				}
				set
				{
					if (this.KszEynymJDXMrjDRNZmjZNFbAdxCA())
					{
						return;
					}
					this.tFsoHCTfHePtKkQJgAyWMLArbiLv = value;
				}
			}

			// Token: 0x17000397 RID: 919
			// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0001B3FB File Offset: 0x000195FB
			// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0001B403 File Offset: 0x00019603
			public ActionElementMap actionElementMapToReplace
			{
				get
				{
					return this.GSuRtQMikFPofFHNtxobHigblpeY;
				}
				set
				{
					if (this.KszEynymJDXMrjDRNZmjZNFbAdxCA())
					{
						return;
					}
					this.GSuRtQMikFPofFHNtxobHigblpeY = value;
				}
			}

			// Token: 0x17000398 RID: 920
			// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0001B415 File Offset: 0x00019615
			// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0001B41D File Offset: 0x0001961D
			public AxisRange actionRange
			{
				get
				{
					return this.mvJApcHpGkjvFsIfsPyuwesrKezg;
				}
				set
				{
					if (this.KszEynymJDXMrjDRNZmjZNFbAdxCA())
					{
						return;
					}
					this.mvJApcHpGkjvFsIfsPyuwesrKezg = value;
				}
			}

			// Token: 0x06000D59 RID: 3417 RVA: 0x0001B42F File Offset: 0x0001962F
			public Context()
			{
			}

			// Token: 0x06000D5A RID: 3418 RVA: 0x0001B445 File Offset: 0x00019645
			private Context(InputMapper.Context A_1)
				: this()
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				InputMapper.Context.Copy(A_1, this);
			}

			// Token: 0x06000D5B RID: 3419 RVA: 0x0001B462 File Offset: 0x00019662
			public InputMapper.Context Clone()
			{
				return new InputMapper.Context(this);
			}

			// Token: 0x06000D5C RID: 3420 RVA: 0x0001B46A File Offset: 0x0001966A
			internal void NsAGIqWfiPGAVaBlGAuwiFTkEnoAb()
			{
				this.QLsCYgBQOxMYVmJgjvacTXlBQQxOA = true;
			}

			// Token: 0x06000D5D RID: 3421 RVA: 0x0001B473 File Offset: 0x00019673
			private bool KszEynymJDXMrjDRNZmjZNFbAdxCA()
			{
				if (this.QLsCYgBQOxMYVmJgjvacTXlBQQxOA)
				{
					Logger.LogError("Context is read-only and cannot be modified after Input Mapper has been started.");
					return true;
				}
				return false;
			}

			// Token: 0x06000D5E RID: 3422 RVA: 0x0005C7D4 File Offset: 0x0005A9D4
			public static void Copy(InputMapper.Context source, InputMapper.Context destination)
			{
				if (source == null)
				{
					throw new ArgumentNullException("source");
				}
				if (destination == null)
				{
					throw new ArgumentNullException("destination");
				}
				destination.WGaCwMFnzJIRwKFtVSKYoRxdFCic = source.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
				destination.tFsoHCTfHePtKkQJgAyWMLArbiLv = source.tFsoHCTfHePtKkQJgAyWMLArbiLv;
				destination.GSuRtQMikFPofFHNtxobHigblpeY = source.GSuRtQMikFPofFHNtxobHigblpeY;
				destination.mvJApcHpGkjvFsIfsPyuwesrKezg = source.mvJApcHpGkjvFsIfsPyuwesrKezg;
			}

			// Token: 0x04000863 RID: 2147
			private int WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;

			// Token: 0x04000864 RID: 2148
			private ControllerMap tFsoHCTfHePtKkQJgAyWMLArbiLv;

			// Token: 0x04000865 RID: 2149
			private ActionElementMap GSuRtQMikFPofFHNtxobHigblpeY;

			// Token: 0x04000866 RID: 2150
			private AxisRange mvJApcHpGkjvFsIfsPyuwesrKezg = AxisRange.Positive;

			// Token: 0x04000867 RID: 2151
			private bool QLsCYgBQOxMYVmJgjvacTXlBQQxOA;
		}

		// Token: 0x0200013A RID: 314
		public enum ConflictResponse
		{
			// Token: 0x04000869 RID: 2153
			Cancel,
			// Token: 0x0400086A RID: 2154
			Replace,
			// Token: 0x0400086B RID: 2155
			Add,
			// Token: 0x0400086C RID: 2156
			Ignore,
			// Token: 0x0400086D RID: 2157
			Swap
		}

		// Token: 0x0200013B RID: 315
		public abstract class EventData
		{
			// Token: 0x06000D5F RID: 3423 RVA: 0x0001B48A File Offset: 0x0001968A
			internal EventData(InputMapper A_1)
			{
				this.inputMapper = A_1;
			}

			// Token: 0x0400086E RID: 2158
			public readonly InputMapper inputMapper;
		}

		// Token: 0x0200013C RID: 316
		public class InputMappedEventData : InputMapper.EventData
		{
			// Token: 0x06000D60 RID: 3424 RVA: 0x0001B499 File Offset: 0x00019699
			internal InputMappedEventData(InputMapper A_1, ActionElementMap A_2)
				: base(A_1)
			{
				this.actionElementMap = A_2;
			}

			// Token: 0x0400086F RID: 2159
			public readonly ActionElementMap actionElementMap;
		}

		// Token: 0x0200013D RID: 317
		public class CanceledEventData : InputMapper.EventData
		{
			// Token: 0x06000D61 RID: 3425 RVA: 0x0001B4A9 File Offset: 0x000196A9
			internal CanceledEventData(InputMapper A_1, string A_2)
				: base(A_1)
			{
				this.message = A_2;
			}

			// Token: 0x04000870 RID: 2160
			public readonly string message;
		}

		// Token: 0x0200013E RID: 318
		public class ErrorEventData : InputMapper.EventData
		{
			// Token: 0x06000D62 RID: 3426 RVA: 0x0001B4B9 File Offset: 0x000196B9
			internal ErrorEventData(InputMapper A_1, string A_2)
				: base(A_1)
			{
				this.message = A_2;
			}

			// Token: 0x04000871 RID: 2161
			public readonly string message;
		}

		// Token: 0x0200013F RID: 319
		public class TimedOutEventData : InputMapper.EventData
		{
			// Token: 0x06000D63 RID: 3427 RVA: 0x0001B4C9 File Offset: 0x000196C9
			internal TimedOutEventData(InputMapper A_1)
				: base(A_1)
			{
			}
		}

		// Token: 0x02000140 RID: 320
		public class StartedEventData : InputMapper.EventData
		{
			// Token: 0x06000D64 RID: 3428 RVA: 0x0001B4C9 File Offset: 0x000196C9
			internal StartedEventData(InputMapper A_1)
				: base(A_1)
			{
			}
		}

		// Token: 0x02000141 RID: 321
		public class StoppedEventData : InputMapper.EventData
		{
			// Token: 0x06000D65 RID: 3429 RVA: 0x0001B4C9 File Offset: 0x000196C9
			internal StoppedEventData(InputMapper A_1)
				: base(A_1)
			{
			}
		}

		// Token: 0x02000142 RID: 322
		public class ConflictFoundEventData : InputMapper.EventData
		{
			// Token: 0x06000D66 RID: 3430 RVA: 0x0001B4D2 File Offset: 0x000196D2
			public bool IsSwapAllowed(int maxInputFieldCount)
			{
				return this.ukfkLsLtLVchsyboODKrONbepgrG != null && this.ukfkLsLtLVchsyboODKrONbepgrG.Invoke(maxInputFieldCount);
			}

			// Token: 0x06000D67 RID: 3431 RVA: 0x0001B4EA File Offset: 0x000196EA
			internal ConflictFoundEventData(InputMapper A_1, Action<InputMapper.ConflictResponse> A_2, ElementAssignmentInfo A_3, IList<ElementAssignmentConflictInfo> A_4, bool A_5, Func<int, bool> A_6)
				: base(A_1)
			{
				this.responseCallback = A_2;
				this.assignment = A_3;
				this.conflicts = A_4;
				this.isProtected = A_5;
				this.ukfkLsLtLVchsyboODKrONbepgrG = A_6;
			}

			// Token: 0x04000872 RID: 2162
			public readonly Action<InputMapper.ConflictResponse> responseCallback;

			// Token: 0x04000873 RID: 2163
			public readonly ElementAssignmentInfo assignment;

			// Token: 0x04000874 RID: 2164
			public readonly IList<ElementAssignmentConflictInfo> conflicts;

			// Token: 0x04000875 RID: 2165
			public readonly bool isProtected;

			// Token: 0x04000876 RID: 2166
			private readonly Func<int, bool> ukfkLsLtLVchsyboODKrONbepgrG;
		}

		// Token: 0x02000143 RID: 323
		private enum mEcgbfxHkchmXudIIQijgrGFRse
		{
			// Token: 0x04000878 RID: 2168
			InputMapped,
			// Token: 0x04000879 RID: 2169
			Error,
			// Token: 0x0400087A RID: 2170
			Canceled,
			// Token: 0x0400087B RID: 2171
			TimedOut,
			// Token: 0x0400087C RID: 2172
			Started,
			// Token: 0x0400087D RID: 2173
			Stopped,
			// Token: 0x0400087E RID: 2174
			ConflictsFound
		}

		// Token: 0x02000144 RID: 324
		public enum Status
		{
			// Token: 0x04000880 RID: 2176
			Idle,
			// Token: 0x04000881 RID: 2177
			Listening,
			// Token: 0x04000882 RID: 2178
			AwaitingResponse
		}

		// Token: 0x02000145 RID: 325
		private class ZHUFxjrQQuIDvYbNLNgQEFGPzRVC
		{
			// Token: 0x17000399 RID: 921
			// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0001B519 File Offset: 0x00019719
			public InputMapper.Status zJACJKHSFjLDDBbSVddcgXtYPFml
			{
				get
				{
					return this.URGwZXThWrgRRdolzzumWBUvbzrp;
				}
			}

			// Token: 0x1700039A RID: 922
			// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0005C830 File Offset: 0x0005AA30
			public float mqmCVViyAkFvURwmQXnKPwNwYvmt
			{
				get
				{
					if (this.URGwZXThWrgRRdolzzumWBUvbzrp == InputMapper.Status.Idle)
					{
						return 0f;
					}
					if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.timeout <= 0f)
					{
						return 0f;
					}
					return (float)MathTools.Max(0.0, this.JiMrExIGxnbrZVLTvQiEcQNZdMIl + (double)this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.timeout - ReInput.unscaledTime);
				}
			}

			// Token: 0x1700039B RID: 923
			// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0001B521 File Offset: 0x00019721
			public InputMapper.Context tYqrFxaKzPEUDcKGgtvkFuHaLsKYA
			{
				get
				{
					if (this.URGwZXThWrgRRdolzzumWBUvbzrp == InputMapper.Status.Idle)
					{
						return null;
					}
					return this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.aglbkpQaxCndTAsHUmYKUKzXovEU;
				}
			}

			// Token: 0x1700039C RID: 924
			// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0001B538 File Offset: 0x00019738
			private bool oIeLJgfquzsoKKMZXhSMkXAMRztn
			{
				get
				{
					return !this.nAHhEsyknCfZJoXEdAKOeKnHrzEjA && this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.timeout > 0f;
				}
			}

			// Token: 0x06000D6C RID: 3436 RVA: 0x0005C88C File Offset: 0x0005AA8C
			public ZHUFxjrQQuIDvYbNLNgQEFGPzRVC(InputMapper A_1, Dictionary<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate> A_2)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("parent");
				}
				if (A_2 == null)
				{
					throw new ArgumentNullException("events");
				}
				this.nusfbvcihdtKbShXoKRaktyqVvjz = A_1;
				this.VcYeUAtJfvrFFFVTVCIToqKpLRle = A_2;
				this.mDXDqhePAJGzTIYxBhxUKrjetTkw();
			}

			// Token: 0x06000D6D RID: 3437 RVA: 0x0005C8FC File Offset: 0x0005AAFC
			protected override void vXMaErbskEnccyUWyRSfWJsZOxCB()
			{
				try
				{
					this.UBFXxAhurWCCswBYTkxIlncFPLwF();
				}
				finally
				{
					base.Finalize();
				}
			}

			// Token: 0x06000D6E RID: 3438 RVA: 0x0005C928 File Offset: 0x0005AB28
			public void bqgTaFXWfrcSGYSyKAPGsWhkLTeS(InputMapper.Context A_1, InputMapper.Options A_2)
			{
				if (this.URGwZXThWrgRRdolzzumWBUvbzrp != InputMapper.Status.Idle)
				{
					this.jNXvAuoaiRxokrxBgknQsOsdQpnd("User started a new listening session.");
				}
				if (A_1 == null)
				{
					throw new ArgumentNullException("context");
				}
				if (A_1.controllerMap == null)
				{
					throw new ArgumentNullException("controllerMap");
				}
				if (A_2 == null)
				{
					throw new ArgumentNullException("options");
				}
				A_1 = A_1.Clone();
				InputMapper.Options.Copy(A_2, this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA);
				Player player = ReInput.players.GetPlayer(A_1.controllerMap.playerId);
				if (ReInput.mapping.GetAction(A_1.actionId) == null)
				{
					this.fkpifHKJtjyugGqUYswtShkiGzjl("No Action found for actionId: " + A_1.actionId.ToString());
					return;
				}
				this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.ghcFXaeluEzFoqotslqiBdlfTausB(player, A_1);
				this.URGwZXThWrgRRdolzzumWBUvbzrp = InputMapper.Status.Listening;
				this.bbnJKqBKTuNWrrPaisXzvZMcvUnh();
				this.OrPeFjqMtaQqYqLVpBTKCJYeYAEoA();
				this.cLZONKbAhoScxHDGrHdfJyaYjchJ();
				this.zySyZwTFkYjhVWPVyfskGgMujwLdb();
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x0001B559 File Offset: 0x00019759
			public void rqWFObpfQlrPXwcDBwMMERLVnmQD(string A_1)
			{
				if (this.URGwZXThWrgRRdolzzumWBUvbzrp == InputMapper.Status.Idle)
				{
					return;
				}
				this.jNXvAuoaiRxokrxBgknQsOsdQpnd(A_1);
			}

			// Token: 0x06000D70 RID: 3440 RVA: 0x0005CA00 File Offset: 0x0005AC00
			private void mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType A_1)
			{
				if (A_1 != UpdateLoopType.Update)
				{
					return;
				}
				if (this.URGwZXThWrgRRdolzzumWBUvbzrp != InputMapper.Status.Listening)
				{
					return;
				}
				if (this.oIeLJgfquzsoKKMZXhSMkXAMRztn && this.mqmCVViyAkFvURwmQXnKPwNwYvmt <= 0f)
				{
					this.YfKMpCbhKHbtpTSEKyeCAZUvyIHE();
					return;
				}
				if (ReInput.controllers.GetController(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.qObjmOgjslXFJfPpZEpfkQcUwLBr, this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.yJhlSzuVJYAKzKMDoXBaxDUDNrJN) == null)
				{
					this.fkpifHKJtjyugGqUYswtShkiGzjl("Controller not found for type: " + this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.qObjmOgjslXFJfPpZEpfkQcUwLBr.ToString() + " id: " + this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.yJhlSzuVJYAKzKMDoXBaxDUDNrJN.ToString());
					return;
				}
				ElementAssignment elementAssignment;
				if (this.VortuTyzxyCyYxutXeYktPrrTYqG(out elementAssignment) == InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit)
				{
					return;
				}
				if (this.WGTAPEzDXxpAyfmKuzlsijkWqfZO(elementAssignment) == InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit)
				{
					return;
				}
				this.rZCJrcjVKUXijCsgkaBkUmdlOynh(elementAssignment);
			}

			// Token: 0x06000D71 RID: 3441 RVA: 0x0001B56B File Offset: 0x0001976B
			private void irFwmKIVXUfRRRAsCwUFZyTRxUci()
			{
				if (this.URGwZXThWrgRRdolzzumWBUvbzrp == InputMapper.Status.Idle)
				{
					return;
				}
				this.mDXDqhePAJGzTIYxBhxUKrjetTkw();
				this.UBFXxAhurWCCswBYTkxIlncFPLwF();
				this.ewAevjuEzgZRHgaHMvIhLuvUDLCw();
			}

			// Token: 0x06000D72 RID: 3442 RVA: 0x0005CAB8 File Offset: 0x0005ACB8
			private void mDXDqhePAJGzTIYxBhxUKrjetTkw()
			{
				this.URGwZXThWrgRRdolzzumWBUvbzrp = InputMapper.Status.Idle;
				this.JiMrExIGxnbrZVLTvQiEcQNZdMIl = 0.0;
				this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				this.lmjMVYlfIsPgapVLUAmqWGvAFjQU = default(ElementAssignment);
				this.nQuZgkkPNdmPinInuLKFsEJjDjsK = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.xVpkUctcuUVMlcFQQShSIgzIqTNn.None;
				this.nAHhEsyknCfZJoXEdAKOeKnHrzEjA = false;
				this.jThQZxkNYLMLzHwqOSfkUpgPaspz.Clear();
			}

			// Token: 0x06000D73 RID: 3443 RVA: 0x0005CB18 File Offset: 0x0005AD18
			private InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx VortuTyzxyCyYxutXeYktPrrTYqG(out ElementAssignment A_1)
			{
				IEnumerable<ControllerPollingInfo> enumerable;
				ModifierKeyFlags modifierKeyFlags;
				if (!this.NfdHMCydyjpMRVGumUVzUNdlryZL(out enumerable, out modifierKeyFlags))
				{
					A_1 = default(ElementAssignment);
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
				}
				ControllerPollingInfo controllerPollingInfo = default(ControllerPollingInfo);
				foreach (ControllerPollingInfo controllerPollingInfo2 in enumerable)
				{
					if (controllerPollingInfo2.success && !InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lkprmYhKjJBJhCHAaYGQXuLHXQlJ(controllerPollingInfo2, this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA))
					{
						controllerPollingInfo = controllerPollingInfo2;
						break;
					}
				}
				if (!controllerPollingInfo.success)
				{
					A_1 = default(ElementAssignment);
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
				}
				if (!InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.wcoeoWdytxiiobNZGzwMHxsMkKAtA(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, controllerPollingInfo, this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA))
				{
					A_1 = default(ElementAssignment);
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
				}
				A_1 = this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.veYypuyPQTiADqhYvtZkfvuTaNzf(controllerPollingInfo);
				A_1.modifierKeyFlags = modifierKeyFlags;
				return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Continue;
			}

			// Token: 0x06000D74 RID: 3444 RVA: 0x0005CBE0 File Offset: 0x0005ADE0
			private bool NfdHMCydyjpMRVGumUVzUNdlryZL(out IEnumerable<ControllerPollingInfo> A_1, out ModifierKeyFlags A_2)
			{
				A_2 = ModifierKeyFlags.None;
				ControllerType controllerType = this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.qObjmOgjslXFJfPpZEpfkQcUwLBr;
				int num = this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.yJhlSzuVJYAKzKMDoXBaxDUDNrJN;
				if (controllerType == ControllerType.Keyboard)
				{
					A_1 = this.MGipcTHWYKvbIoCZkcgNFBUTJPKA(out A_2);
					return true;
				}
				if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.allowAxes)
				{
					if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.allowButtons)
					{
						if (this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null)
						{
							A_1 = this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR.controllers.polling.PollControllerForAllElementsDown(controllerType, num);
						}
						else
						{
							A_1 = ReInput.controllers.polling.PollControllerForAllElementsDown(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.qObjmOgjslXFJfPpZEpfkQcUwLBr, this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.yJhlSzuVJYAKzKMDoXBaxDUDNrJN);
						}
					}
					else if (this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null)
					{
						A_1 = this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR.controllers.polling.PollControllerForAllAxes(controllerType, num);
					}
					else
					{
						A_1 = ReInput.controllers.polling.PollControllerForAllAxes(controllerType, num);
					}
				}
				else
				{
					if (!this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.allowButtons)
					{
						this.fkpifHKJtjyugGqUYswtShkiGzjl("You must enable listening for at least one element type.");
						A_1 = null;
						return false;
					}
					if (this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null)
					{
						A_1 = this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR.controllers.polling.PollControllerForAllButtonsDown(controllerType, num);
					}
					else
					{
						A_1 = ReInput.controllers.polling.PollControllerForAllButtonsDown(controllerType, num);
					}
				}
				return true;
			}

			// Token: 0x06000D75 RID: 3445 RVA: 0x0005CD34 File Offset: 0x0005AF34
			private IEnumerable<ControllerPollingInfo> MGipcTHWYKvbIoCZkcgNFBUTJPKA(out ModifierKeyFlags A_1)
			{
				A_1 = ModifierKeyFlags.None;
				this.MzycyhhoXwJsJIZnBXEkswCSTyUy.Clear();
				if (!this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.allowButtons)
				{
					return this.MzycyhhoXwJsJIZnBXEkswCSTyUy;
				}
				this.MzycyhhoXwJsJIZnBXEkswCSTyUy.Add(this.uEwAumDLmDvpUocBPTMCmisFavdp(this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA, out A_1));
				return this.MzycyhhoXwJsJIZnBXEkswCSTyUy;
			}

			// Token: 0x06000D76 RID: 3446 RVA: 0x0005CD84 File Offset: 0x0005AF84
			private ControllerPollingInfo uEwAumDLmDvpUocBPTMCmisFavdp(InputMapper.Options A_1, out ModifierKeyFlags A_2)
			{
				bool flag;
				string text;
				ControllerPollingInfo controllerPollingInfo = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.uEwAumDLmDvpUocBPTMCmisFavdp(A_1, out flag, out A_2, out text);
				if (flag)
				{
					this.bbnJKqBKTuNWrrPaisXzvZMcvUnh();
				}
				return controllerPollingInfo;
			}

			// Token: 0x06000D77 RID: 3447 RVA: 0x0005CDA8 File Offset: 0x0005AFA8
			private static ControllerPollingInfo uEwAumDLmDvpUocBPTMCmisFavdp(InputMapper.Options A_0, out bool A_1, out ModifierKeyFlags A_2, out string A_3)
			{
				A_3 = string.Empty;
				A_1 = false;
				A_2 = ModifierKeyFlags.None;
				int num = 0;
				ControllerPollingInfo controllerPollingInfo = default(ControllerPollingInfo);
				ControllerPollingInfo controllerPollingInfo2 = default(ControllerPollingInfo);
				ModifierKeyFlags modifierKeyFlags = ModifierKeyFlags.None;
				foreach (ControllerPollingInfo controllerPollingInfo3 in ReInput.controllers.Keyboard.PollForAllKeys())
				{
					KeyCode keyboardKey = controllerPollingInfo3.keyboardKey;
					if (keyboardKey != KeyCode.AltGr)
					{
						if (Keyboard.IsModifierKey(controllerPollingInfo3.keyboardKey))
						{
							if (num == 0)
							{
								controllerPollingInfo2 = controllerPollingInfo3;
							}
							modifierKeyFlags |= Keyboard.KeyCodeToModifierKeyFlags(keyboardKey);
							num++;
						}
						else if (controllerPollingInfo.keyboardKey == KeyCode.None)
						{
							controllerPollingInfo = controllerPollingInfo3;
						}
					}
				}
				if (controllerPollingInfo.keyboardKey == KeyCode.None)
				{
					if (num > 0)
					{
						A_1 = true;
						if (num == 1)
						{
							if (A_0.allowKeyboardModifierKeyAsPrimary)
							{
								if (!A_0.allowKeyboardKeysWithModifiers || A_0.holdDurationToMapKeyboardModifierKeyAsPrimary <= 0f)
								{
									if (!ReInput.controllers.Keyboard.GetKeyDown(controllerPollingInfo2.keyboardKey))
									{
										return default(ControllerPollingInfo);
									}
									return controllerPollingInfo2;
								}
								else if (ReInput.controllers.Keyboard.GetKeyTimePressed(controllerPollingInfo2.keyboardKey) >= (double)A_0.holdDurationToMapKeyboardModifierKeyAsPrimary)
								{
									return controllerPollingInfo2;
								}
							}
							A_3 = Keyboard.GetKeyName(controllerPollingInfo2.keyboardKey);
						}
						else
						{
							A_3 = Keyboard.ModifierKeyFlagsToString(modifierKeyFlags);
						}
					}
					return default(ControllerPollingInfo);
				}
				if (!ReInput.controllers.Keyboard.GetKeyDown(controllerPollingInfo.keyboardKey))
				{
					return default(ControllerPollingInfo);
				}
				if (num == 0 || !A_0.allowKeyboardKeysWithModifiers)
				{
					return controllerPollingInfo;
				}
				A_2 = modifierKeyFlags;
				return controllerPollingInfo;
			}

			// Token: 0x06000D78 RID: 3448 RVA: 0x0005CF34 File Offset: 0x0005B134
			private static bool lkprmYhKjJBJhCHAaYGQXuLHXQlJ(ControllerPollingInfo A_0, InputMapper.Options A_1)
			{
				if (!A_1.allowAxes && A_0.elementType == ControllerElementType.Axis)
				{
					return false;
				}
				if (!A_1.allowButtons && A_0.elementType == ControllerElementType.Button)
				{
					return false;
				}
				if (A_0.controllerType == ControllerType.Mouse && A_0.elementType == ControllerElementType.Axis)
				{
					int elementIndex = A_0.elementIndex;
					if (elementIndex != 0)
					{
						if (elementIndex == 1)
						{
							if (A_1.ignoreMouseYAxis)
							{
								return true;
							}
						}
					}
					else if (A_1.ignoreMouseXAxis)
					{
						return true;
					}
				}
				SafePredicate<ControllerPollingInfo> safePredicate = A_1.HajPKCpWjxRJpFpipfwvCSaWgnVH<SafePredicate<ControllerPollingInfo>>("isElementAllowed");
				return safePredicate != null && !safePredicate.Invoke(A_0);
			}

			// Token: 0x06000D79 RID: 3449 RVA: 0x0001B588 File Offset: 0x00019788
			private static bool wcoeoWdytxiiobNZGzwMHxsMkKAtA(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_0, ControllerPollingInfo A_1, InputMapper.Options A_2)
			{
				return A_0 != null && (A_2 == null || A_0.eVhNtEYQFGtygPGRofcNbZvCcFgH != AxisRange.Full || A_2.allowButtonsOnFullAxisAssignment || A_1.elementType != ControllerElementType.Button);
			}

			// Token: 0x06000D7A RID: 3450 RVA: 0x0005CFBC File Offset: 0x0005B1BC
			private void OrPeFjqMtaQqYqLVpBTKCJYeYAEoA()
			{
				if (!this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflicts)
				{
					return;
				}
				if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflictsWithSelf && this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null)
				{
					ListTools.AddIfUnique<Player>(this.jThQZxkNYLMLzHwqOSfkUpgPaspz, this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR);
				}
				if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflictsWithSystemPlayer)
				{
					ListTools.AddIfUnique<Player>(this.jThQZxkNYLMLzHwqOSfkUpgPaspz, ReInput.players.SystemPlayer);
				}
				if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflictsWithAllPlayers)
				{
					IList<Player> players = ReInput.players.Players;
					for (int i = 0; i < players.Count; i++)
					{
						ListTools.AddIfUnique<Player>(this.jThQZxkNYLMLzHwqOSfkUpgPaspz, players[i]);
					}
					return;
				}
				if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflictsWithPlayerIds != null)
				{
					IList<Player> allPlayers = ReInput.players.AllPlayers;
					int count = allPlayers.Count;
					for (int j = 0; j < count; j++)
					{
						if (ArrayTools.Contains<int>(this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflictsWithPlayerIds, allPlayers[j].id))
						{
							ListTools.AddIfUnique<Player>(this.jThQZxkNYLMLzHwqOSfkUpgPaspz, allPlayers[j]);
						}
					}
				}
			}

			// Token: 0x06000D7B RID: 3451 RVA: 0x0001B5B1 File Offset: 0x000197B1
			private InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx WGTAPEzDXxpAyfmKuzlsijkWqfZO(ElementAssignment A_1)
			{
				if (this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.checkForConflicts && this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null && InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.ucJoohxjVXDcsKRofzgCUiuttibr(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, A_1, this.jThQZxkNYLMLzHwqOSfkUpgPaspz))
				{
					return this.WJTNrIfWNzvUmWpeoOMaisPendrR(A_1);
				}
				return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Continue;
			}

			// Token: 0x06000D7C RID: 3452 RVA: 0x0005D0CC File Offset: 0x0005B2CC
			private static bool ucJoohxjVXDcsKRofzgCUiuttibr(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_0, ElementAssignment A_1, List<Player> A_2)
			{
				if (A_0 == null || A_0.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
				{
					return false;
				}
				if (A_2 == null || A_2.Count == 0)
				{
					return false;
				}
				ElementAssignmentConflictCheck elementAssignmentConflictCheck;
				if (!InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.WHYnqtofyIEyExxvnYtAsQktjJUAA(A_0, A_1, out elementAssignmentConflictCheck))
				{
					return false;
				}
				for (int i = 0; i < A_2.Count; i++)
				{
					if (A_2[i].controllers.conflictChecking.DoesElementAssignmentConflict(elementAssignmentConflictCheck))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06000D7D RID: 3453 RVA: 0x0005D130 File Offset: 0x0005B330
			private static bool WhHUEHJeokhVRORZKwhvypLPqnVP(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_0, ElementAssignment A_1, List<Player> A_2)
			{
				if (A_0 == null || A_0.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
				{
					return false;
				}
				if (A_2 == null || A_2.Count == 0)
				{
					return false;
				}
				ElementAssignmentConflictCheck elementAssignmentConflictCheck;
				if (!InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.WHYnqtofyIEyExxvnYtAsQktjJUAA(A_0, A_1, out elementAssignmentConflictCheck))
				{
					return false;
				}
				for (int i = 0; i < A_2.Count; i++)
				{
					foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in A_2[i].controllers.conflictChecking.ElementAssignmentConflicts(elementAssignmentConflictCheck))
					{
						if (!elementAssignmentConflictInfo.isUserAssignable)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06000D7E RID: 3454 RVA: 0x0005D1D4 File Offset: 0x0005B3D4
			private static IList<ElementAssignmentConflictInfo> fsFWzmvOlTrSkHbjLDpFFQbbhPjd(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_0, ElementAssignment A_1, List<Player> A_2)
			{
				if (A_0 == null || A_0.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
				{
					return null;
				}
				if (A_2 == null || A_2.Count == 0)
				{
					return null;
				}
				ElementAssignmentConflictCheck elementAssignmentConflictCheck;
				if (!InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.WHYnqtofyIEyExxvnYtAsQktjJUAA(A_0, A_1, out elementAssignmentConflictCheck))
				{
					return null;
				}
				List<ElementAssignmentConflictInfo> list = new List<ElementAssignmentConflictInfo>();
				for (int i = 0; i < A_2.Count; i++)
				{
					foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in A_2[i].controllers.conflictChecking.ElementAssignmentConflicts(elementAssignmentConflictCheck))
					{
						list.Add(elementAssignmentConflictInfo);
					}
				}
				return list;
			}

			// Token: 0x06000D7F RID: 3455 RVA: 0x0005D274 File Offset: 0x0005B474
			private static bool WHYnqtofyIEyExxvnYtAsQktjJUAA(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_0, ElementAssignment A_1, out ElementAssignmentConflictCheck A_2)
			{
				Player player;
				if (A_0 == null || (player = A_0.QoPzDigcAwRaeDvSAhRZwZAfJjYR) == null)
				{
					A_2 = default(ElementAssignmentConflictCheck);
					return false;
				}
				A_2 = A_1.ToElementAssignmentConflictCheck();
				A_2.playerId = player.id;
				A_2.controllerType = A_0.qObjmOgjslXFJfPpZEpfkQcUwLBr;
				A_2.controllerId = A_0.yJhlSzuVJYAKzKMDoXBaxDUDNrJN;
				A_2.controllerMapId = A_0.aglbkpQaxCndTAsHUmYKUKzXovEU.controllerMap.id;
				A_2.controllerMapCategoryId = A_0.aglbkpQaxCndTAsHUmYKUKzXovEU.controllerMap.categoryId;
				if (A_0.aglbkpQaxCndTAsHUmYKUKzXovEU.actionElementMapToReplace != null)
				{
					A_2.elementMapId = A_0.aglbkpQaxCndTAsHUmYKUKzXovEU.actionElementMapToReplace.id;
				}
				return true;
			}

			// Token: 0x06000D80 RID: 3456 RVA: 0x0005D318 File Offset: 0x0005B518
			private static void sMXxTYUgUyOQkcQbqabIIlpPYrelA(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_0, ElementAssignment A_1, List<Player> A_2)
			{
				if (A_0 == null || A_0.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
				{
					return;
				}
				ElementAssignmentConflictCheck elementAssignmentConflictCheck;
				if (!InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.WHYnqtofyIEyExxvnYtAsQktjJUAA(A_0, A_1, out elementAssignmentConflictCheck))
				{
					Logger.LogError("Error creating conflict check!");
					return;
				}
				for (int i = 0; i < A_2.Count; i++)
				{
					A_2[i].controllers.conflictChecking.RemoveElementAssignmentConflicts(elementAssignmentConflictCheck);
				}
			}

			// Token: 0x06000D81 RID: 3457 RVA: 0x0001B5EA File Offset: 0x000197EA
			private void cLZONKbAhoScxHDGrHdfJyaYjchJ()
			{
				ReInput.UpdateEndedEvent -= new Action<UpdateLoopType>(this.mCOoPmlqmXBcfzoXPbliQNisdEYfA);
				ReInput.UpdateEndedEvent += new Action<UpdateLoopType>(this.mCOoPmlqmXBcfzoXPbliQNisdEYfA);
			}

			// Token: 0x06000D82 RID: 3458 RVA: 0x0001B60E File Offset: 0x0001980E
			private void UBFXxAhurWCCswBYTkxIlncFPLwF()
			{
				ReInput.UpdateEndedEvent -= new Action<UpdateLoopType>(this.mCOoPmlqmXBcfzoXPbliQNisdEYfA);
			}

			// Token: 0x06000D83 RID: 3459 RVA: 0x0005D370 File Offset: 0x0005B570
			private bool zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse A_1)
			{
				SafeDelegate safeDelegate = this.VcYeUAtJfvrFFFVTVCIToqKpLRle[A_1];
				return safeDelegate != null && safeDelegate.Count > 0;
			}

			// Token: 0x06000D84 RID: 3460 RVA: 0x0005D398 File Offset: 0x0005B598
			private void IdBmyDdECKAgPwQeuYvztmOqpNgE<\u0001>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse A_1, \u0001 A_2)
			{
				SafeAction<\u0001> safeAction = (SafeAction<\u0001>)this.VcYeUAtJfvrFFFVTVCIToqKpLRle[A_1];
				if (safeAction.Count == 0)
				{
					return;
				}
				safeAction.Invoke(A_2);
			}

			// Token: 0x06000D85 RID: 3461 RVA: 0x0001B621 File Offset: 0x00019821
			private void bbnJKqBKTuNWrrPaisXzvZMcvUnh()
			{
				this.JiMrExIGxnbrZVLTvQiEcQNZdMIl = ReInput.unscaledTime;
			}

			// Token: 0x06000D86 RID: 3462 RVA: 0x0001B62E File Offset: 0x0001982E
			private void tTqktuPWETeovzQcSJUdofyeKOWN()
			{
				this.nAHhEsyknCfZJoXEdAKOeKnHrzEjA = true;
			}

			// Token: 0x06000D87 RID: 3463 RVA: 0x0005D3C8 File Offset: 0x0005B5C8
			private bool PopRdvsgoOlfRGGnxuxsARdJHwNP(ElementAssignmentInfo A_1, IList<ElementAssignmentConflictInfo> A_2, bool A_3, int A_4)
			{
				if (A_4 < 0)
				{
					A_4 = 0;
				}
				if (A_1 == null || A_2 == null)
				{
					return false;
				}
				if (A_3)
				{
					return false;
				}
				ActionElementMap elementMap = A_1.elementMap;
				if (elementMap == null)
				{
					return false;
				}
				List<ElementAssignmentConflictInfo> list = new List<ElementAssignmentConflictInfo>();
				for (int i = 0; i < A_2.Count; i++)
				{
					if (A_2[i].playerId == A_1.player.id)
					{
						list.Add(A_2[i]);
					}
				}
				if (list.Count > 1)
				{
					return false;
				}
				ElementAssignmentConflictInfo elementAssignmentConflictInfo = list[0];
				if (elementAssignmentConflictInfo.elementMap == null)
				{
					return false;
				}
				if (!elementAssignmentConflictInfo.isConflict)
				{
					return false;
				}
				if (elementAssignmentConflictInfo.playerId != A_1.player.id)
				{
					return false;
				}
				int actionId = elementAssignmentConflictInfo.elementMap.actionId;
				Pole axisContribution = elementAssignmentConflictInfo.elementMap.axisContribution;
				AxisRange axisRange = elementMap.axisRange;
				ControllerElementType elementType = elementMap.elementType;
				if (elementType == elementAssignmentConflictInfo.elementMap.elementType && elementType == ControllerElementType.Axis)
				{
					if (axisRange != elementAssignmentConflictInfo.elementMap.axisRange)
					{
						if (axisRange == AxisRange.Full)
						{
							axisRange = AxisRange.Positive;
						}
						else if (elementAssignmentConflictInfo.elementMap.axisRange == AxisRange.Full)
						{
						}
					}
				}
				else if (elementType == ControllerElementType.Axis && (elementAssignmentConflictInfo.elementMap.elementType == ControllerElementType.Button || (elementAssignmentConflictInfo.elementMap.elementType == ControllerElementType.Axis && elementAssignmentConflictInfo.elementMap.axisRange != AxisRange.Full)) && axisRange == AxisRange.Full)
				{
					axisRange = AxisRange.Positive;
				}
				int num = 0;
				if (A_1.action.id == elementAssignmentConflictInfo.actionId && A_1.controllerMap == elementAssignmentConflictInfo.controllerMap)
				{
					Controller controller = ReInput.controllers.GetController(A_1.controllerType, A_1.controllerId);
					if (InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.nvkcEzuJWYgISJnQeRtbRxdGvMnh(elementType, axisRange, axisContribution, controller.GetElementById(A_1.elementIdentifier.id).type, A_1.axisRange, A_1.axisContribution))
					{
						num++;
					}
				}
				using (IEnumerator<ActionElementMap> enumerator = elementAssignmentConflictInfo.controllerMap.ElementMapsWithAction(actionId).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.ImOPqXsbtrMnzfxoPvUEsxNYNIAy imOPqXsbtrMnzfxoPvUEsxNYNIAy = new InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.ImOPqXsbtrMnzfxoPvUEsxNYNIAy();
						imOPqXsbtrMnzfxoPvUEsxNYNIAy.rkJYGpUgsNaxBGYMNVAZYmvPVeDe = enumerator.Current;
						if (imOPqXsbtrMnzfxoPvUEsxNYNIAy.rkJYGpUgsNaxBGYMNVAZYmvPVeDe.id != elementMap.id && ListTools.FindIndex<ElementAssignmentConflictInfo>(list, new Predicate<ElementAssignmentConflictInfo>(imOPqXsbtrMnzfxoPvUEsxNYNIAy.ilrUIOScwSCFAFldjzXyvghhGBmt)) < 0 && InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.nvkcEzuJWYgISJnQeRtbRxdGvMnh(elementType, axisRange, axisContribution, imOPqXsbtrMnzfxoPvUEsxNYNIAy.rkJYGpUgsNaxBGYMNVAZYmvPVeDe.elementType, imOPqXsbtrMnzfxoPvUEsxNYNIAy.rkJYGpUgsNaxBGYMNVAZYmvPVeDe.axisRange, imOPqXsbtrMnzfxoPvUEsxNYNIAy.rkJYGpUgsNaxBGYMNVAZYmvPVeDe.axisContribution))
						{
							num++;
						}
					}
				}
				return num < A_4;
			}

			// Token: 0x06000D88 RID: 3464 RVA: 0x0005D648 File Offset: 0x0005B848
			private bool dDMoTyEhdORSIrxCUCYUWEMmRZeA(InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA A_1, ElementAssignment A_2, bool A_3, out string A_4)
			{
				if (A_1 == null)
				{
					A_4 = "Mapping is null reference.";
					return false;
				}
				List<Player> list = new List<Player>();
				list.Add(A_1.QoPzDigcAwRaeDvSAhRZwZAfJjYR);
				List<Player> list2 = list;
				IList<ElementAssignmentConflictInfo> list3 = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.fsFWzmvOlTrSkHbjLDpFFQbbhPjd(A_1, A_2, list2);
				int count = list3.Count;
				if (count == 0)
				{
					A_4 = "Swap was canceled because no conflicts were found.";
					return false;
				}
				if (count > 1)
				{
					A_4 = "Swap was canceled because more than one conflict was found.";
					return false;
				}
				if (A_3)
				{
					A_4 = "Swap was canceled due to a protected conflict that cannot be replaced.";
					return false;
				}
				if (A_1.aglbkpQaxCndTAsHUmYKUKzXovEU.actionElementMapToReplace == null)
				{
					A_4 = "Swap was canceled because this is not a replacement assignment.";
					return false;
				}
				ElementAssignmentConflictInfo elementAssignmentConflictInfo = list3[0];
				if (!elementAssignmentConflictInfo.isConflict)
				{
					A_4 = "Swap was canceled because conflict was invalid.";
					return false;
				}
				ActionElementMap actionElementMap = new ActionElementMap(elementAssignmentConflictInfo.elementMap);
				if (actionElementMap == null)
				{
					A_4 = "Swap was canceled because conflict ActionElementMap was null.";
					return false;
				}
				ActionElementMap actionElementMap2 = new ActionElementMap(A_1.aglbkpQaxCndTAsHUmYKUKzXovEU.actionElementMapToReplace);
				InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.sMXxTYUgUyOQkcQbqabIIlpPYrelA(A_1, A_2, list2);
				int actionId = actionElementMap.actionId;
				Pole axisContribution = actionElementMap.axisContribution;
				bool flag = actionElementMap.invert;
				AxisRange axisRange = actionElementMap2.axisRange;
				ControllerElementType elementType = actionElementMap2.elementType;
				int elementIdentifierId = actionElementMap2.elementIdentifierId;
				KeyCode keyCode = actionElementMap2.keyCode;
				ModifierKeyFlags modifierKeyFlags = actionElementMap2.modifierKeyFlags;
				if (elementType == actionElementMap.elementType && elementType == ControllerElementType.Axis)
				{
					if (axisRange != actionElementMap.axisRange)
					{
						if (axisRange == AxisRange.Full)
						{
							axisRange = AxisRange.Positive;
						}
						else if (actionElementMap.axisRange == AxisRange.Full)
						{
						}
					}
				}
				else if (elementType == ControllerElementType.Axis && (actionElementMap.elementType == ControllerElementType.Button || (actionElementMap.elementType == ControllerElementType.Axis && actionElementMap.axisRange != AxisRange.Full)) && axisRange == AxisRange.Full)
				{
					axisRange = AxisRange.Positive;
				}
				if (elementType != ControllerElementType.Axis || axisRange != AxisRange.Full)
				{
					flag = false;
				}
				elementAssignmentConflictInfo.controllerMap.ReplaceOrCreateElementMap(ElementAssignment.CompleteAssignment(A_1.qObjmOgjslXFJfPpZEpfkQcUwLBr, elementType, elementIdentifierId, axisRange, keyCode, modifierKeyFlags, actionId, axisContribution, flag));
				A_4 = null;
				return true;
			}

			// Token: 0x06000D89 RID: 3465 RVA: 0x0001B637 File Offset: 0x00019837
			private static bool nvkcEzuJWYgISJnQeRtbRxdGvMnh(ControllerElementType A_0, AxisRange A_1, Pole A_2, ControllerElementType A_3, AxisRange A_4, Pole A_5)
			{
				return ((A_0 == ControllerElementType.Button || (A_0 == ControllerElementType.Axis && A_1 != AxisRange.Full)) && (A_3 == ControllerElementType.Button || (A_3 == ControllerElementType.Axis && A_4 != AxisRange.Full)) && A_5 == A_2) || (A_0 == ControllerElementType.Axis && A_1 == AxisRange.Full && A_3 == ControllerElementType.Axis && A_4 == AxisRange.Full);
			}

			// Token: 0x06000D8A RID: 3466 RVA: 0x0001B665 File Offset: 0x00019865
			private void sTJZLQrsvInkOxjdagbRDDQyoXDm(ActionElementMap A_1)
			{
				this.EExgCKsOEFgUHJiYyrBHAzpRXxgh(A_1);
				this.irFwmKIVXUfRRRAsCwUFZyTRxUci();
			}

			// Token: 0x06000D8B RID: 3467 RVA: 0x0001B674 File Offset: 0x00019874
			private void jNXvAuoaiRxokrxBgknQsOsdQpnd(string A_1)
			{
				this.VZwyAeXGPSmLVwJQbIRHfcwFstTM(A_1);
				this.irFwmKIVXUfRRRAsCwUFZyTRxUci();
			}

			// Token: 0x06000D8C RID: 3468 RVA: 0x0005D7E4 File Offset: 0x0005B9E4
			private InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx WJTNrIfWNzvUmWpeoOMaisPendrR(ElementAssignment A_1)
			{
				if (this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.ConflictsFound))
				{
					bool flag = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.WhHUEHJeokhVRORZKwhvypLPqnVP(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, A_1, this.jThQZxkNYLMLzHwqOSfkUpgPaspz);
					this.lmjMVYlfIsPgapVLUAmqWGvAFjQU = A_1;
					IList<ElementAssignmentConflictInfo> list = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.fsFWzmvOlTrSkHbjLDpFFQbbhPjd(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, A_1, this.jThQZxkNYLMLzHwqOSfkUpgPaspz);
					this.nQuZgkkPNdmPinInuLKFsEJjDjsK = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.xVpkUctcuUVMlcFQQShSIgzIqTNn.ConflictChecking;
					this.gteOFrGooIGBXaJltzyXHsqAksrSA();
					this.VddqYMiaXxYmLmhdysktxrRAnNSt(new ElementAssignmentInfo(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.aglbkpQaxCndTAsHUmYKUKzXovEU.controllerMap, A_1), list, flag);
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
				}
				return this.uKVOTuaAEdhZnbCZKnDeyvZsxgSt(this.uDMUPgpjFQiqaNbeJAqSuIpehBCeA.defaultActionWhenConflictFound, A_1);
			}

			// Token: 0x06000D8D RID: 3469 RVA: 0x0001B683 File Offset: 0x00019883
			private InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx uKVOTuaAEdhZnbCZKnDeyvZsxgSt(InputMapper.ConflictResponse A_1, ElementAssignment A_2)
			{
				return this.uKVOTuaAEdhZnbCZKnDeyvZsxgSt(A_1, A_2, InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.WhHUEHJeokhVRORZKwhvypLPqnVP(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, A_2, this.jThQZxkNYLMLzHwqOSfkUpgPaspz));
			}

			// Token: 0x06000D8E RID: 3470 RVA: 0x0005D868 File Offset: 0x0005BA68
			private InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx uKVOTuaAEdhZnbCZKnDeyvZsxgSt(InputMapper.ConflictResponse A_1, ElementAssignment A_2, bool A_3)
			{
				switch (A_1)
				{
				case InputMapper.ConflictResponse.Cancel:
					this.jNXvAuoaiRxokrxBgknQsOsdQpnd("Mapping assignment was canceled due to a conflict.");
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
				case InputMapper.ConflictResponse.Replace:
					if (A_3)
					{
						this.jNXvAuoaiRxokrxBgknQsOsdQpnd("Mapping assignment was canceled due to a protected conflict that cannot be replaced.");
						return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
					}
					InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.sMXxTYUgUyOQkcQbqabIIlpPYrelA(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, A_2, this.jThQZxkNYLMLzHwqOSfkUpgPaspz);
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Continue;
				case InputMapper.ConflictResponse.Add:
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Continue;
				case InputMapper.ConflictResponse.Ignore:
					this.lCQgjbdPiKbvBbhBFpqnnHYevgHtD();
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
				case InputMapper.ConflictResponse.Swap:
				{
					string text;
					if (!this.dDMoTyEhdORSIrxCUCYUWEMmRZeA(this.MmXkHorLgFGfXoVbWvXdbhbvJpdD, A_2, A_3, out text))
					{
						this.jNXvAuoaiRxokrxBgknQsOsdQpnd(text);
						return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Quit;
					}
					return InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Continue;
				}
				default:
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000D8F RID: 3471 RVA: 0x0001B69F File Offset: 0x0001989F
			private void YfKMpCbhKHbtpTSEKyeCAZUvyIHE()
			{
				this.YEWmMxSpNgHVcWEUvIcVPuRYFEps();
				this.irFwmKIVXUfRRRAsCwUFZyTRxUci();
			}

			// Token: 0x06000D90 RID: 3472 RVA: 0x0001B6AD File Offset: 0x000198AD
			private void fkpifHKJtjyugGqUYswtShkiGzjl(string A_1)
			{
				this.dvCuexcnqgyAFoINiYrFvMILVKBq(A_1);
				this.irFwmKIVXUfRRRAsCwUFZyTRxUci();
			}

			// Token: 0x06000D91 RID: 3473 RVA: 0x0001B6BC File Offset: 0x000198BC
			private void gteOFrGooIGBXaJltzyXHsqAksrSA()
			{
				this.tTqktuPWETeovzQcSJUdofyeKOWN();
				this.UBFXxAhurWCCswBYTkxIlncFPLwF();
				this.URGwZXThWrgRRdolzzumWBUvbzrp = InputMapper.Status.AwaitingResponse;
			}

			// Token: 0x06000D92 RID: 3474 RVA: 0x0001B6D1 File Offset: 0x000198D1
			private void lCQgjbdPiKbvBbhBFpqnnHYevgHtD()
			{
				this.URGwZXThWrgRRdolzzumWBUvbzrp = InputMapper.Status.Listening;
				this.nQuZgkkPNdmPinInuLKFsEJjDjsK = InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.xVpkUctcuUVMlcFQQShSIgzIqTNn.None;
				this.bbnJKqBKTuNWrrPaisXzvZMcvUnh();
				this.cLZONKbAhoScxHDGrHdfJyaYjchJ();
			}

			// Token: 0x06000D93 RID: 3475 RVA: 0x0005D8F0 File Offset: 0x0005BAF0
			private void rZCJrcjVKUXijCsgkaBkUmdlOynh(ElementAssignment A_1)
			{
				ActionElementMap actionElementMap;
				if (this.MmXkHorLgFGfXoVbWvXdbhbvJpdD.aglbkpQaxCndTAsHUmYKUKzXovEU.controllerMap.ReplaceOrCreateElementMap(A_1, out actionElementMap))
				{
					this.sTJZLQrsvInkOxjdagbRDDQyoXDm(actionElementMap);
					return;
				}
				this.fkpifHKJtjyugGqUYswtShkiGzjl("Failed to create element assignment.");
			}

			// Token: 0x06000D94 RID: 3476 RVA: 0x0001B6ED File Offset: 0x000198ED
			private void EExgCKsOEFgUHJiYyrBHAzpRXxgh(ActionElementMap A_1)
			{
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.InputMapped))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.InputMappedEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.InputMapped, new InputMapper.InputMappedEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz, A_1));
			}

			// Token: 0x06000D95 RID: 3477 RVA: 0x0001B70C File Offset: 0x0001990C
			private void YEWmMxSpNgHVcWEUvIcVPuRYFEps()
			{
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.TimedOut))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.TimedOutEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.TimedOut, new InputMapper.TimedOutEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz));
			}

			// Token: 0x06000D96 RID: 3478 RVA: 0x0001B72A File Offset: 0x0001992A
			private void dvCuexcnqgyAFoINiYrFvMILVKBq(string A_1)
			{
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Error))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.ErrorEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Error, new InputMapper.ErrorEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz, A_1));
			}

			// Token: 0x06000D97 RID: 3479 RVA: 0x0001B749 File Offset: 0x00019949
			private void VZwyAeXGPSmLVwJQbIRHfcwFstTM(string A_1)
			{
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Canceled))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.CanceledEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Canceled, new InputMapper.CanceledEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz, A_1));
			}

			// Token: 0x06000D98 RID: 3480 RVA: 0x0005D92C File Offset: 0x0005BB2C
			private void VddqYMiaXxYmLmhdysktxrRAnNSt(ElementAssignmentInfo A_1, IList<ElementAssignmentConflictInfo> A_2, bool A_3)
			{
				InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.fEVWTukEtydGqjKUKcBBhGqgFfuNB fEVWTukEtydGqjKUKcBBhGqgFfuNB = new InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.fEVWTukEtydGqjKUKcBBhGqgFfuNB();
				fEVWTukEtydGqjKUKcBBhGqgFfuNB.KhMZpHawaJxOMLjAdrWEHIQwhsuu = this;
				fEVWTukEtydGqjKUKcBBhGqgFfuNB.xncnnWpSwFNdQZVRDpkBPpIHuUvX = A_1;
				fEVWTukEtydGqjKUKcBBhGqgFfuNB.FQIwLqxxTOQeBwqRlcUyaZwhCMnUA = A_2;
				fEVWTukEtydGqjKUKcBBhGqgFfuNB.qlpASwmiRgvQCuMksmEUzQbrraIR = A_3;
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.ConflictsFound))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.ConflictFoundEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.ConflictsFound, new InputMapper.ConflictFoundEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz, new Action<InputMapper.ConflictResponse>(this.FOwYNdopXxezegHppnJPECdZwkNIb), fEVWTukEtydGqjKUKcBBhGqgFfuNB.xncnnWpSwFNdQZVRDpkBPpIHuUvX, fEVWTukEtydGqjKUKcBBhGqgFfuNB.FQIwLqxxTOQeBwqRlcUyaZwhCMnUA, fEVWTukEtydGqjKUKcBBhGqgFfuNB.qlpASwmiRgvQCuMksmEUzQbrraIR, new Func<int, bool>(fEVWTukEtydGqjKUKcBBhGqgFfuNB.BXCjevCdbZTvMvPIrtdGXxpEuZLv)));
			}

			// Token: 0x06000D99 RID: 3481 RVA: 0x0001B768 File Offset: 0x00019968
			private void zySyZwTFkYjhVWPVyfskGgMujwLdb()
			{
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Started))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.StartedEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Started, new InputMapper.StartedEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz));
			}

			// Token: 0x06000D9A RID: 3482 RVA: 0x0001B786 File Offset: 0x00019986
			private void ewAevjuEzgZRHgaHMvIhLuvUDLCw()
			{
				if (!this.zZZbzBiIrUgXalNMybRNgcSiubbQ(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Stopped))
				{
					return;
				}
				this.IdBmyDdECKAgPwQeuYvztmOqpNgE<InputMapper.StoppedEventData>(InputMapper.mEcgbfxHkchmXudIIQijgrGFRse.Stopped, new InputMapper.StoppedEventData(this.nusfbvcihdtKbShXoKRaktyqVvjz));
			}

			// Token: 0x06000D9B RID: 3483 RVA: 0x0005D9A4 File Offset: 0x0005BBA4
			public void FOwYNdopXxezegHppnJPECdZwkNIb(InputMapper.ConflictResponse A_1)
			{
				if (this.URGwZXThWrgRRdolzzumWBUvbzrp != InputMapper.Status.AwaitingResponse || this.nQuZgkkPNdmPinInuLKFsEJjDjsK != InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.xVpkUctcuUVMlcFQQShSIgzIqTNn.ConflictChecking)
				{
					Logger.LogWarning("The Mapping Listener was not waiting for a conflict checking response. The response will be ignored.");
					return;
				}
				try
				{
					if (this.uKVOTuaAEdhZnbCZKnDeyvZsxgSt(A_1, this.lmjMVYlfIsPgapVLUAmqWGvAFjQU) == InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.KCmtINPfeYACtuzpouIozionXCNx.Continue)
					{
						this.rZCJrcjVKUXijCsgkaBkUmdlOynh(this.lmjMVYlfIsPgapVLUAmqWGvAFjQU);
					}
				}
				catch (Exception ex)
				{
					string text = "An exception occurred in the conflict check user response callback.\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				}
			}

			// Token: 0x04000883 RID: 2179
			private readonly InputMapper nusfbvcihdtKbShXoKRaktyqVvjz;

			// Token: 0x04000884 RID: 2180
			private readonly InputMapper.Options uDMUPgpjFQiqaNbeJAqSuIpehBCeA = new InputMapper.Options();

			// Token: 0x04000885 RID: 2181
			private readonly InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA MmXkHorLgFGfXoVbWvXdbhbvJpdD = new InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.lUlYPVuqZlDVMevjDVkdoNEwQSGfA();

			// Token: 0x04000886 RID: 2182
			private readonly Dictionary<InputMapper.mEcgbfxHkchmXudIIQijgrGFRse, SafeDelegate> VcYeUAtJfvrFFFVTVCIToqKpLRle;

			// Token: 0x04000887 RID: 2183
			private readonly Dictionary<string, SafeDelegate> PozAspffwJphENFByjnsgRARfRao;

			// Token: 0x04000888 RID: 2184
			private InputMapper.Status URGwZXThWrgRRdolzzumWBUvbzrp;

			// Token: 0x04000889 RID: 2185
			private InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC.xVpkUctcuUVMlcFQQShSIgzIqTNn nQuZgkkPNdmPinInuLKFsEJjDjsK;

			// Token: 0x0400088A RID: 2186
			private double JiMrExIGxnbrZVLTvQiEcQNZdMIl;

			// Token: 0x0400088B RID: 2187
			private bool nAHhEsyknCfZJoXEdAKOeKnHrzEjA;

			// Token: 0x0400088C RID: 2188
			private List<Player> jThQZxkNYLMLzHwqOSfkUpgPaspz = new List<Player>();

			// Token: 0x0400088D RID: 2189
			private readonly List<ControllerPollingInfo> MzycyhhoXwJsJIZnBXEkswCSTyUy = new List<ControllerPollingInfo>();

			// Token: 0x0400088E RID: 2190
			private ElementAssignment lmjMVYlfIsPgapVLUAmqWGvAFjQU;

			// Token: 0x02000146 RID: 326
			private enum KCmtINPfeYACtuzpouIozionXCNx
			{
				// Token: 0x04000890 RID: 2192
				Quit,
				// Token: 0x04000891 RID: 2193
				Continue
			}

			// Token: 0x02000147 RID: 327
			private enum xVpkUctcuUVMlcFQQShSIgzIqTNn
			{
				// Token: 0x04000893 RID: 2195
				None,
				// Token: 0x04000894 RID: 2196
				ConflictChecking
			}

			// Token: 0x02000148 RID: 328
			private class lUlYPVuqZlDVMevjDVkdoNEwQSGfA
			{
				// Token: 0x1700039D RID: 925
				// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0001B7A4 File Offset: 0x000199A4
				public Player QoPzDigcAwRaeDvSAhRZwZAfJjYR
				{
					get
					{
						return this.QaljervSvuxmICbEOiUSoQoSsfGA;
					}
				}

				// Token: 0x1700039E RID: 926
				// (get) Token: 0x06000D9D RID: 3485 RVA: 0x0001B7AC File Offset: 0x000199AC
				public int szhHqjawApbIhMzwTJMBMTZJnKSg
				{
					get
					{
						return this.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
					}
				}

				// Token: 0x1700039F RID: 927
				// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0001B7B4 File Offset: 0x000199B4
				public InputMapper.Context aglbkpQaxCndTAsHUmYKUKzXovEU
				{
					get
					{
						return this.PNhaZuCMGkDfNQzgMcVEfgydzREQb;
					}
				}

				// Token: 0x170003A0 RID: 928
				// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0001B7BC File Offset: 0x000199BC
				public ControllerType qObjmOgjslXFJfPpZEpfkQcUwLBr
				{
					get
					{
						return this.VvKMhqlCmZMKieqmrpvBkjjVjVkf;
					}
				}

				// Token: 0x170003A1 RID: 929
				// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0001B7C4 File Offset: 0x000199C4
				public int yJhlSzuVJYAKzKMDoXBaxDUDNrJN
				{
					get
					{
						return this.TQMZHbJPEadKvFZBcDGCIrIKhYzU;
					}
				}

				// Token: 0x170003A2 RID: 930
				// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0001B7CC File Offset: 0x000199CC
				public ControllerPollingInfo fFJtQPEmFbRYDbvIaxnpZiZmSDBK
				{
					get
					{
						return this.BbthDbBhdXoyfFVNujPOVbkeMXksA;
					}
				}

				// Token: 0x170003A3 RID: 931
				// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0001B7D4 File Offset: 0x000199D4
				public ModifierKeyFlags zHfWNxXRELkBGqIeUKNqeBgqqJul
				{
					get
					{
						return this.cXVVZpsycLBDcYvVIuMEUlxUFkep;
					}
				}

				// Token: 0x170003A4 RID: 932
				// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0005DA1C File Offset: 0x0005BC1C
				public AxisRange eVhNtEYQFGtygPGRofcNbZvCcFgH
				{
					get
					{
						AxisRange axisRange = AxisRange.Positive;
						if (this.fFJtQPEmFbRYDbvIaxnpZiZmSDBK.elementType == ControllerElementType.Axis)
						{
							if (this.PNhaZuCMGkDfNQzgMcVEfgydzREQb.actionRange == AxisRange.Full)
							{
								axisRange = AxisRange.Full;
							}
							else
							{
								axisRange = ((this.fFJtQPEmFbRYDbvIaxnpZiZmSDBK.axisPole == Pole.Positive) ? AxisRange.Positive : AxisRange.Negative);
							}
						}
						return axisRange;
					}
				}

				// Token: 0x170003A5 RID: 933
				// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0005DA64 File Offset: 0x0005BC64
				public string gsWRQOEyoNwBShlYZzAKdJEOaoggA
				{
					get
					{
						if (this.qObjmOgjslXFJfPpZEpfkQcUwLBr == ControllerType.Keyboard && this.zHfWNxXRELkBGqIeUKNqeBgqqJul != ModifierKeyFlags.None)
						{
							return string.Format("{0} + {1}", Keyboard.ModifierKeyFlagsToString(this.zHfWNxXRELkBGqIeUKNqeBgqqJul), this.fFJtQPEmFbRYDbvIaxnpZiZmSDBK.elementIdentifierName);
						}
						string text = this.fFJtQPEmFbRYDbvIaxnpZiZmSDBK.elementIdentifierName;
						if (this.fFJtQPEmFbRYDbvIaxnpZiZmSDBK.elementType == ControllerElementType.Axis)
						{
							if (this.eVhNtEYQFGtygPGRofcNbZvCcFgH == AxisRange.Positive)
							{
								text += " +";
							}
							else if (this.eVhNtEYQFGtygPGRofcNbZvCcFgH == AxisRange.Negative)
							{
								text += " -";
							}
						}
						return text;
					}
				}

				// Token: 0x06000DA6 RID: 3494 RVA: 0x0005DAF4 File Offset: 0x0005BCF4
				public void ghcFXaeluEzFoqotslqiBdlfTausB(Player A_1, InputMapper.Context A_2)
				{
					if (A_2.controllerMap == null)
					{
						throw new ArgumentNullException("controllerMap");
					}
					this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
					this.QaljervSvuxmICbEOiUSoQoSsfGA = A_1;
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = A_2.actionId;
					this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = A_2.controllerMap.controllerType;
					this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = A_2.controllerMap.controllerId;
					this.PNhaZuCMGkDfNQzgMcVEfgydzREQb = A_2;
					this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = A_2.controllerMap.controllerType;
					this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = A_2.controllerMap.controllerId;
					A_2.NsAGIqWfiPGAVaBlGAuwiFTkEnoAb();
				}

				// Token: 0x06000DA7 RID: 3495 RVA: 0x0001B7DC File Offset: 0x000199DC
				public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
				{
					this.QaljervSvuxmICbEOiUSoQoSsfGA = null;
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;
					this.PNhaZuCMGkDfNQzgMcVEfgydzREQb = null;
					this.VvKMhqlCmZMKieqmrpvBkjjVjVkf = ControllerType.Keyboard;
					this.TQMZHbJPEadKvFZBcDGCIrIKhYzU = -1;
					this.BbthDbBhdXoyfFVNujPOVbkeMXksA = default(ControllerPollingInfo);
					this.cXVVZpsycLBDcYvVIuMEUlxUFkep = ModifierKeyFlags.None;
				}

				// Token: 0x06000DA8 RID: 3496 RVA: 0x0001B814 File Offset: 0x00019A14
				public ElementAssignment veYypuyPQTiADqhYvtZkfvuTaNzf(ControllerPollingInfo A_1)
				{
					this.BbthDbBhdXoyfFVNujPOVbkeMXksA = A_1;
					return this.veYypuyPQTiADqhYvtZkfvuTaNzf();
				}

				// Token: 0x06000DA9 RID: 3497 RVA: 0x0001B823 File Offset: 0x00019A23
				public ElementAssignment veYypuyPQTiADqhYvtZkfvuTaNzf(ControllerPollingInfo A_1, ModifierKeyFlags A_2)
				{
					this.BbthDbBhdXoyfFVNujPOVbkeMXksA = A_1;
					this.cXVVZpsycLBDcYvVIuMEUlxUFkep = A_2;
					return this.veYypuyPQTiADqhYvtZkfvuTaNzf();
				}

				// Token: 0x06000DAA RID: 3498 RVA: 0x0005DB80 File Offset: 0x0005BD80
				public ElementAssignment veYypuyPQTiADqhYvtZkfvuTaNzf()
				{
					return new ElementAssignment(this.qObjmOgjslXFJfPpZEpfkQcUwLBr, this.BbthDbBhdXoyfFVNujPOVbkeMXksA.elementType, this.BbthDbBhdXoyfFVNujPOVbkeMXksA.elementIdentifierId, this.eVhNtEYQFGtygPGRofcNbZvCcFgH, this.BbthDbBhdXoyfFVNujPOVbkeMXksA.keyboardKey, this.cXVVZpsycLBDcYvVIuMEUlxUFkep, this.WGaCwMFnzJIRwKFtVSKYoRxdFCic, (this.PNhaZuCMGkDfNQzgMcVEfgydzREQb.actionRange == AxisRange.Negative) ? Pole.Negative : Pole.Positive, false, (this.PNhaZuCMGkDfNQzgMcVEfgydzREQb.actionElementMapToReplace != null) ? this.PNhaZuCMGkDfNQzgMcVEfgydzREQb.actionElementMapToReplace.id : (-1));
				}

				// Token: 0x04000895 RID: 2197
				private Player QaljervSvuxmICbEOiUSoQoSsfGA;

				// Token: 0x04000896 RID: 2198
				private int WGaCwMFnzJIRwKFtVSKYoRxdFCic;

				// Token: 0x04000897 RID: 2199
				private InputMapper.Context PNhaZuCMGkDfNQzgMcVEfgydzREQb;

				// Token: 0x04000898 RID: 2200
				private ControllerType VvKMhqlCmZMKieqmrpvBkjjVjVkf;

				// Token: 0x04000899 RID: 2201
				private int TQMZHbJPEadKvFZBcDGCIrIKhYzU;

				// Token: 0x0400089A RID: 2202
				private ControllerPollingInfo BbthDbBhdXoyfFVNujPOVbkeMXksA;

				// Token: 0x0400089B RID: 2203
				private ModifierKeyFlags cXVVZpsycLBDcYvVIuMEUlxUFkep;
			}

			// Token: 0x02000149 RID: 329
			[CompilerGenerated]
			private sealed class ImOPqXsbtrMnzfxoPvUEsxNYNIAy
			{
				// Token: 0x06000DAC RID: 3500 RVA: 0x0001B839 File Offset: 0x00019A39
				internal bool ilrUIOScwSCFAFldjzXyvghhGBmt(ElementAssignmentConflictInfo A_1)
				{
					return A_1.elementMapId == this.rkJYGpUgsNaxBGYMNVAZYmvPVeDe.id;
				}

				// Token: 0x0400089C RID: 2204
				public ActionElementMap rkJYGpUgsNaxBGYMNVAZYmvPVeDe;
			}

			// Token: 0x0200014A RID: 330
			[CompilerGenerated]
			private sealed class fEVWTukEtydGqjKUKcBBhGqgFfuNB
			{
				// Token: 0x06000DAE RID: 3502 RVA: 0x0001B84F File Offset: 0x00019A4F
				internal bool BXCjevCdbZTvMvPIrtdGXxpEuZLv(int A_1)
				{
					return this.KhMZpHawaJxOMLjAdrWEHIQwhsuu.PopRdvsgoOlfRGGnxuxsARdJHwNP(this.xncnnWpSwFNdQZVRDpkBPpIHuUvX, this.FQIwLqxxTOQeBwqRlcUyaZwhCMnUA, this.qlpASwmiRgvQCuMksmEUzQbrraIR, A_1);
				}

				// Token: 0x0400089D RID: 2205
				public InputMapper.ZHUFxjrQQuIDvYbNLNgQEFGPzRVC KhMZpHawaJxOMLjAdrWEHIQwhsuu;

				// Token: 0x0400089E RID: 2206
				public ElementAssignmentInfo xncnnWpSwFNdQZVRDpkBPpIHuUvX;

				// Token: 0x0400089F RID: 2207
				public IList<ElementAssignmentConflictInfo> FQIwLqxxTOQeBwqRlcUyaZwhCMnUA;

				// Token: 0x040008A0 RID: 2208
				public bool qlpASwmiRgvQCuMksmEUzQbrraIR;
			}
		}

		// Token: 0x0200014B RID: 331
		public class Options
		{
			// Token: 0x170003A6 RID: 934
			// (get) Token: 0x06000DAF RID: 3503 RVA: 0x0001B86F File Offset: 0x00019A6F
			// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x0001B877 File Offset: 0x00019A77
			public bool allowAxes
			{
				get
				{
					return this.XofXvuQomAFRMwcMECyZamjPdOee;
				}
				set
				{
					this.XofXvuQomAFRMwcMECyZamjPdOee = value;
				}
			}

			// Token: 0x170003A7 RID: 935
			// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0001B880 File Offset: 0x00019A80
			// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x0001B888 File Offset: 0x00019A88
			public bool allowButtons
			{
				get
				{
					return this.LLszObBNSQBXVePHooWGFGTAPUZKb;
				}
				set
				{
					this.LLszObBNSQBXVePHooWGFGTAPUZKb = value;
				}
			}

			// Token: 0x170003A8 RID: 936
			// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x0001B891 File Offset: 0x00019A91
			// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x0001B899 File Offset: 0x00019A99
			public bool allowButtonsOnFullAxisAssignment
			{
				get
				{
					return this.FRzUCSWiZJeJdbjMpafliGRWBgslA;
				}
				set
				{
					this.FRzUCSWiZJeJdbjMpafliGRWBgslA = value;
				}
			}

			// Token: 0x170003A9 RID: 937
			// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0001B8A2 File Offset: 0x00019AA2
			// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x0001B8AA File Offset: 0x00019AAA
			public float timeout
			{
				get
				{
					return this.ydhnGTqWPjxahiGahshKoYubEAry;
				}
				set
				{
					this.ydhnGTqWPjxahiGahshKoYubEAry = MathTools.Max(0f, value);
				}
			}

			// Token: 0x170003AA RID: 938
			// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0001B8BD File Offset: 0x00019ABD
			// (set) Token: 0x06000DB8 RID: 3512 RVA: 0x0001B8C5 File Offset: 0x00019AC5
			public bool checkForConflicts
			{
				get
				{
					return this.ZyIRcujOFhEwjLaYfkIrnWQnVluW;
				}
				set
				{
					this.ZyIRcujOFhEwjLaYfkIrnWQnVluW = value;
				}
			}

			// Token: 0x170003AB RID: 939
			// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0001B8CE File Offset: 0x00019ACE
			// (set) Token: 0x06000DBA RID: 3514 RVA: 0x0001B8D6 File Offset: 0x00019AD6
			public bool checkForConflictsWithAllPlayers
			{
				get
				{
					return this.rluEFlHVaevpDiMiSPzIAFSkZPJMb;
				}
				set
				{
					this.rluEFlHVaevpDiMiSPzIAFSkZPJMb = value;
				}
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0001B8DF File Offset: 0x00019ADF
			// (set) Token: 0x06000DBC RID: 3516 RVA: 0x0001B8E7 File Offset: 0x00019AE7
			public bool checkForConflictsWithSelf
			{
				get
				{
					return this.lWoLBKBnFxsEGfIBSNINSpqNSNAH;
				}
				set
				{
					this.lWoLBKBnFxsEGfIBSNINSpqNSNAH = value;
				}
			}

			// Token: 0x170003AD RID: 941
			// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0001B8F0 File Offset: 0x00019AF0
			// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0001B8F8 File Offset: 0x00019AF8
			public bool checkForConflictsWithSystemPlayer
			{
				get
				{
					return this.fEkivgXcfXBXfnWPPIHhFuklFBfQA;
				}
				set
				{
					this.fEkivgXcfXBXfnWPPIHhFuklFBfQA = value;
				}
			}

			// Token: 0x170003AE RID: 942
			// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0001B901 File Offset: 0x00019B01
			// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0001B909 File Offset: 0x00019B09
			public int[] checkForConflictsWithPlayerIds
			{
				get
				{
					return this.rYaXxaIvztEIWpmFkRjHmypsnAvm;
				}
				set
				{
					this.rYaXxaIvztEIWpmFkRjHmypsnAvm = value;
				}
			}

			// Token: 0x170003AF RID: 943
			// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0001B912 File Offset: 0x00019B12
			// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x0001B91A File Offset: 0x00019B1A
			public InputMapper.ConflictResponse defaultActionWhenConflictFound
			{
				get
				{
					return this.XKoaKiVZkTZRmyjIDCPhTRJjbDxO;
				}
				set
				{
					this.XKoaKiVZkTZRmyjIDCPhTRJjbDxO = value;
				}
			}

			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0001B923 File Offset: 0x00019B23
			// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x0001B92B File Offset: 0x00019B2B
			public bool ignoreMouseXAxis
			{
				get
				{
					return this.GpOCnlkwdhcxCbtfBTNfHRkMSTvpb;
				}
				set
				{
					this.GpOCnlkwdhcxCbtfBTNfHRkMSTvpb = value;
				}
			}

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0001B934 File Offset: 0x00019B34
			// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x0001B93C File Offset: 0x00019B3C
			public bool ignoreMouseYAxis
			{
				get
				{
					return this.evKgRJTUWkNnJmDlRTSpNoIdmmMO;
				}
				set
				{
					this.evKgRJTUWkNnJmDlRTSpNoIdmmMO = value;
				}
			}

			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0001B945 File Offset: 0x00019B45
			// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x0001B94D File Offset: 0x00019B4D
			public bool allowKeyboardKeysWithModifiers
			{
				get
				{
					return this.mBkYVimUbQWSRRUtNHGIjXfARKfx;
				}
				set
				{
					this.mBkYVimUbQWSRRUtNHGIjXfARKfx = value;
				}
			}

			// Token: 0x170003B3 RID: 947
			// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0001B956 File Offset: 0x00019B56
			// (set) Token: 0x06000DCA RID: 3530 RVA: 0x0001B95E File Offset: 0x00019B5E
			public bool allowKeyboardModifierKeyAsPrimary
			{
				get
				{
					return this.jWKlcfDwisbdMMsTspsbzWNBTPDq;
				}
				set
				{
					this.jWKlcfDwisbdMMsTspsbzWNBTPDq = value;
				}
			}

			// Token: 0x170003B4 RID: 948
			// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0001B967 File Offset: 0x00019B67
			// (set) Token: 0x06000DCC RID: 3532 RVA: 0x0001B96F File Offset: 0x00019B6F
			public float holdDurationToMapKeyboardModifierKeyAsPrimary
			{
				get
				{
					return this.UOzEFYasURhQSkTlVAEeAtWYRprXA;
				}
				set
				{
					this.UOzEFYasURhQSkTlVAEeAtWYRprXA = MathTools.Max(0f, value);
				}
			}

			// Token: 0x170003B5 RID: 949
			// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0001B982 File Offset: 0x00019B82
			// (set) Token: 0x06000DCE RID: 3534 RVA: 0x0005DC00 File Offset: 0x0005BE00
			public Predicate<ControllerPollingInfo> isElementAllowedCallback
			{
				get
				{
					return (SafePredicate<ControllerPollingInfo>)this.PozAspffwJphENFByjnsgRARfRao["isElementAllowed"];
				}
				set
				{
					SafePredicate<ControllerPollingInfo> safePredicate = value;
					if (safePredicate != null)
					{
						safePredicate.ExceptionHandler = new Action<Exception>(InputMapper.Options.NAGfQpiNTfLemsWIBvdqAVBPOpxwA.<>9.KSZkZkEayqyYnOxlCIsBmFyupOgA);
					}
					this.PozAspffwJphENFByjnsgRARfRao["isElementAllowed"] = safePredicate;
				}
			}

			// Token: 0x06000DCF RID: 3535 RVA: 0x0005DC50 File Offset: 0x0005BE50
			internal \u0001 HajPKCpWjxRJpFpipfwvCSaWgnVH<\u0001>(string A_1) where \u0001 : SafeDelegate
			{
				SafeDelegate safeDelegate;
				if (!this.PozAspffwJphENFByjnsgRARfRao.TryGetValue(A_1, ref safeDelegate))
				{
					return default(\u0001);
				}
				return safeDelegate as \u0001;
			}

			// Token: 0x06000DD0 RID: 3536 RVA: 0x0005DC84 File Offset: 0x0005BE84
			public Options()
			{
				Dictionary<string, SafeDelegate> dictionary = new Dictionary<string, SafeDelegate>();
				dictionary.Add("isElementAllowed", null);
				this.PozAspffwJphENFByjnsgRARfRao = dictionary;
				base..ctor();
				this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}

			// Token: 0x06000DD1 RID: 3537 RVA: 0x0005DD08 File Offset: 0x0005BF08
			private Options(InputMapper.Options A_1)
			{
				Dictionary<string, SafeDelegate> dictionary = new Dictionary<string, SafeDelegate>();
				dictionary.Add("isElementAllowed", null);
				this.PozAspffwJphENFByjnsgRARfRao = dictionary;
				base..ctor();
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				InputMapper.Options.Copy(A_1, this);
			}

			// Token: 0x06000DD2 RID: 3538 RVA: 0x0001B99E File Offset: 0x00019B9E
			public InputMapper.Options Clone()
			{
				return new InputMapper.Options(this);
			}

			// Token: 0x06000DD3 RID: 3539 RVA: 0x0005DD98 File Offset: 0x0005BF98
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Options:\n");
				stringBuilder.Append("allowAxes = " + this.XofXvuQomAFRMwcMECyZamjPdOee.ToString() + "\n");
				stringBuilder.Append("allowButtons = " + this.LLszObBNSQBXVePHooWGFGTAPUZKb.ToString() + "\n");
				stringBuilder.Append("allowButtonsOnFullAxisAssignment = " + this.FRzUCSWiZJeJdbjMpafliGRWBgslA.ToString() + "\n");
				stringBuilder.Append("timeout = " + this.ydhnGTqWPjxahiGahshKoYubEAry.ToString() + "\n");
				stringBuilder.Append("checkForConflicts = " + this.ZyIRcujOFhEwjLaYfkIrnWQnVluW.ToString() + "\n");
				stringBuilder.Append("checkForConflictsWithAllPlayers = " + this.rluEFlHVaevpDiMiSPzIAFSkZPJMb.ToString() + "\n");
				stringBuilder.Append("checkForConflictsWithSelf = " + this.lWoLBKBnFxsEGfIBSNINSpqNSNAH.ToString() + "\n");
				stringBuilder.Append("checkForConflictsWithSystemPlayer = " + this.fEkivgXcfXBXfnWPPIHhFuklFBfQA.ToString() + "\n");
				if (this.rYaXxaIvztEIWpmFkRjHmypsnAvm == null)
				{
					stringBuilder.Append("_checkForConflictsWithPlayerIds = null\n");
				}
				else
				{
					stringBuilder.Append("_checkForConflictsWithPlayerIds = " + StringTools.ToString(this.rYaXxaIvztEIWpmFkRjHmypsnAvm) + "\n");
				}
				stringBuilder.Append("defaultActionWhenConflictFound = " + this.XKoaKiVZkTZRmyjIDCPhTRJjbDxO.ToString() + "\n");
				stringBuilder.Append("ignoreMouseXAxis = " + this.GpOCnlkwdhcxCbtfBTNfHRkMSTvpb.ToString());
				stringBuilder.Append("ignoreMouseYAxis = " + this.evKgRJTUWkNnJmDlRTSpNoIdmmMO.ToString());
				stringBuilder.Append("allowKeyboardKeysWithModifiers = " + this.mBkYVimUbQWSRRUtNHGIjXfARKfx.ToString() + "\n");
				stringBuilder.Append("allowKeyboardModifierAsPrimary = " + this.jWKlcfDwisbdMMsTspsbzWNBTPDq.ToString() + "\n");
				stringBuilder.Append("holdDurationToMapKeyboardModifierKeyAsPrimary = " + this.UOzEFYasURhQSkTlVAEeAtWYRprXA.ToString() + "\n");
				return stringBuilder.ToString();
			}

			// Token: 0x06000DD4 RID: 3540 RVA: 0x0005DFC0 File Offset: 0x0005C1C0
			internal void XAirnyQMgVEOfKycQSuOAyFtPbzG()
			{
				this.XofXvuQomAFRMwcMECyZamjPdOee = true;
				this.LLszObBNSQBXVePHooWGFGTAPUZKb = true;
				this.FRzUCSWiZJeJdbjMpafliGRWBgslA = true;
				this.ydhnGTqWPjxahiGahshKoYubEAry = 0f;
				this.ZyIRcujOFhEwjLaYfkIrnWQnVluW = true;
				this.rluEFlHVaevpDiMiSPzIAFSkZPJMb = true;
				this.lWoLBKBnFxsEGfIBSNINSpqNSNAH = true;
				this.fEkivgXcfXBXfnWPPIHhFuklFBfQA = true;
				this.rYaXxaIvztEIWpmFkRjHmypsnAvm = null;
				this.XKoaKiVZkTZRmyjIDCPhTRJjbDxO = InputMapper.ConflictResponse.Replace;
				this.GpOCnlkwdhcxCbtfBTNfHRkMSTvpb = false;
				this.evKgRJTUWkNnJmDlRTSpNoIdmmMO = false;
				this.mBkYVimUbQWSRRUtNHGIjXfARKfx = true;
				this.jWKlcfDwisbdMMsTspsbzWNBTPDq = true;
				this.UOzEFYasURhQSkTlVAEeAtWYRprXA = 1f;
				foreach (string text in new List<string>(this.PozAspffwJphENFByjnsgRARfRao.Keys))
				{
					this.PozAspffwJphENFByjnsgRARfRao[text] = null;
				}
			}

			// Token: 0x06000DD5 RID: 3541 RVA: 0x0005E094 File Offset: 0x0005C294
			public static void Copy(InputMapper.Options source, InputMapper.Options destination)
			{
				if (source == null)
				{
					throw new ArgumentNullException("source");
				}
				if (destination == null)
				{
					throw new ArgumentNullException("destination");
				}
				destination.XofXvuQomAFRMwcMECyZamjPdOee = source.XofXvuQomAFRMwcMECyZamjPdOee;
				destination.LLszObBNSQBXVePHooWGFGTAPUZKb = source.LLszObBNSQBXVePHooWGFGTAPUZKb;
				destination.FRzUCSWiZJeJdbjMpafliGRWBgslA = source.FRzUCSWiZJeJdbjMpafliGRWBgslA;
				destination.ydhnGTqWPjxahiGahshKoYubEAry = source.ydhnGTqWPjxahiGahshKoYubEAry;
				destination.ZyIRcujOFhEwjLaYfkIrnWQnVluW = source.ZyIRcujOFhEwjLaYfkIrnWQnVluW;
				destination.rluEFlHVaevpDiMiSPzIAFSkZPJMb = source.rluEFlHVaevpDiMiSPzIAFSkZPJMb;
				destination.lWoLBKBnFxsEGfIBSNINSpqNSNAH = source.lWoLBKBnFxsEGfIBSNINSpqNSNAH;
				destination.fEkivgXcfXBXfnWPPIHhFuklFBfQA = source.fEkivgXcfXBXfnWPPIHhFuklFBfQA;
				destination.rYaXxaIvztEIWpmFkRjHmypsnAvm = ArrayTools.ShallowCopy<int>(source.rYaXxaIvztEIWpmFkRjHmypsnAvm);
				destination.XKoaKiVZkTZRmyjIDCPhTRJjbDxO = source.XKoaKiVZkTZRmyjIDCPhTRJjbDxO;
				destination.GpOCnlkwdhcxCbtfBTNfHRkMSTvpb = source.GpOCnlkwdhcxCbtfBTNfHRkMSTvpb;
				destination.evKgRJTUWkNnJmDlRTSpNoIdmmMO = source.evKgRJTUWkNnJmDlRTSpNoIdmmMO;
				destination.mBkYVimUbQWSRRUtNHGIjXfARKfx = source.mBkYVimUbQWSRRUtNHGIjXfARKfx;
				destination.jWKlcfDwisbdMMsTspsbzWNBTPDq = source.jWKlcfDwisbdMMsTspsbzWNBTPDq;
				destination.UOzEFYasURhQSkTlVAEeAtWYRprXA = source.UOzEFYasURhQSkTlVAEeAtWYRprXA;
				foreach (KeyValuePair<string, SafeDelegate> keyValuePair in source.PozAspffwJphENFByjnsgRARfRao)
				{
					destination.PozAspffwJphENFByjnsgRARfRao[keyValuePair.Key] = MiscTools.Clone<SafeDelegate>(keyValuePair.Value);
				}
			}

			// Token: 0x040008A1 RID: 2209
			private bool XofXvuQomAFRMwcMECyZamjPdOee = true;

			// Token: 0x040008A2 RID: 2210
			private bool LLszObBNSQBXVePHooWGFGTAPUZKb = true;

			// Token: 0x040008A3 RID: 2211
			private bool FRzUCSWiZJeJdbjMpafliGRWBgslA = true;

			// Token: 0x040008A4 RID: 2212
			private float ydhnGTqWPjxahiGahshKoYubEAry;

			// Token: 0x040008A5 RID: 2213
			private bool ZyIRcujOFhEwjLaYfkIrnWQnVluW = true;

			// Token: 0x040008A6 RID: 2214
			private bool rluEFlHVaevpDiMiSPzIAFSkZPJMb = true;

			// Token: 0x040008A7 RID: 2215
			private bool lWoLBKBnFxsEGfIBSNINSpqNSNAH = true;

			// Token: 0x040008A8 RID: 2216
			private bool fEkivgXcfXBXfnWPPIHhFuklFBfQA = true;

			// Token: 0x040008A9 RID: 2217
			private int[] rYaXxaIvztEIWpmFkRjHmypsnAvm;

			// Token: 0x040008AA RID: 2218
			private InputMapper.ConflictResponse XKoaKiVZkTZRmyjIDCPhTRJjbDxO = InputMapper.ConflictResponse.Replace;

			// Token: 0x040008AB RID: 2219
			private bool GpOCnlkwdhcxCbtfBTNfHRkMSTvpb;

			// Token: 0x040008AC RID: 2220
			private bool evKgRJTUWkNnJmDlRTSpNoIdmmMO;

			// Token: 0x040008AD RID: 2221
			private bool mBkYVimUbQWSRRUtNHGIjXfARKfx = true;

			// Token: 0x040008AE RID: 2222
			private bool jWKlcfDwisbdMMsTspsbzWNBTPDq = true;

			// Token: 0x040008AF RID: 2223
			private float UOzEFYasURhQSkTlVAEeAtWYRprXA = 1f;

			// Token: 0x040008B0 RID: 2224
			internal const string ejsDbOaXYCxVythtNDFWZhRRZIQKA = "isElementAllowed";

			// Token: 0x040008B1 RID: 2225
			private readonly Dictionary<string, SafeDelegate> PozAspffwJphENFByjnsgRARfRao;

			// Token: 0x0200014C RID: 332
			[CompilerGenerated]
			[Serializable]
			private sealed class NAGfQpiNTfLemsWIBvdqAVBPOpxwA
			{
				// Token: 0x06000DD8 RID: 3544 RVA: 0x0001B9B2 File Offset: 0x00019BB2
				internal void KSZkZkEayqyYnOxlCIsBmFyupOgA(Exception A_1)
				{
					ReInput.HandleCallbackException("InputMapper.Options.isElementAllowedCallback", A_1);
				}

				// Token: 0x040008B2 RID: 2226
				public static readonly InputMapper.Options.NAGfQpiNTfLemsWIBvdqAVBPOpxwA <>9 = new InputMapper.Options.NAGfQpiNTfLemsWIBvdqAVBPOpxwA();

				// Token: 0x040008B3 RID: 2227
				public static Action<Exception> <>9__64_0;
			}
		}

		// Token: 0x0200014D RID: 333
		[CompilerGenerated]
		[Serializable]
		private sealed class VFaabawwRFnJOpfJcDhLkkCRKtoBA
		{
			// Token: 0x06000DDB RID: 3547 RVA: 0x0001B9CB File Offset: 0x00019BCB
			internal void KnPoWwIvrtuWHWVbUvONOHUFbLJV(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.AssignedEvent", A_1);
			}

			// Token: 0x06000DDC RID: 3548 RVA: 0x0001B9D8 File Offset: 0x00019BD8
			internal void tuywOnelizjfdqjGZYnhayXumEMh(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.ErrorEvent", A_1);
			}

			// Token: 0x06000DDD RID: 3549 RVA: 0x0001B9E5 File Offset: 0x00019BE5
			internal void RAUSAFRkSVOfshMAidOJcWCnaYsIA(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.CanceledEvent", A_1);
			}

			// Token: 0x06000DDE RID: 3550 RVA: 0x0001B9F2 File Offset: 0x00019BF2
			internal void SIHTEssZOaZmpjKgkDFgbDQIZHYI(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.TimedOutEvent", A_1);
			}

			// Token: 0x06000DDF RID: 3551 RVA: 0x0001B9FF File Offset: 0x00019BFF
			internal void NAuSCWFjIlDmiocKNrqsozfPDUdd(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.StartedEvent", A_1);
			}

			// Token: 0x06000DE0 RID: 3552 RVA: 0x0001BA0C File Offset: 0x00019C0C
			internal void AULQItbnAZDhOLXrTBLicjoiGdYxA(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.StoppedEvent", A_1);
			}

			// Token: 0x06000DE1 RID: 3553 RVA: 0x0001BA19 File Offset: 0x00019C19
			internal void XQYIawyDShsggsYQLngVbHxULRfG(Exception A_1)
			{
				ReInput.HandleCallbackException("InputMapper.ConflictFoundEvent", A_1);
			}

			// Token: 0x040008B4 RID: 2228
			public static readonly InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA <>9 = new InputMapper.VFaabawwRFnJOpfJcDhLkkCRKtoBA();

			// Token: 0x040008B5 RID: 2229
			public static Action<Exception> <>9__54_0;

			// Token: 0x040008B6 RID: 2230
			public static Action<Exception> <>9__54_1;

			// Token: 0x040008B7 RID: 2231
			public static Action<Exception> <>9__54_2;

			// Token: 0x040008B8 RID: 2232
			public static Action<Exception> <>9__54_3;

			// Token: 0x040008B9 RID: 2233
			public static Action<Exception> <>9__54_4;

			// Token: 0x040008BA RID: 2234
			public static Action<Exception> <>9__54_5;

			// Token: 0x040008BB RID: 2235
			public static Action<Exception> <>9__54_6;
		}
	}
}
