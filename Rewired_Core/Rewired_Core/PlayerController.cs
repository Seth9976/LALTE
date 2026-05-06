using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000093 RID: 147
	public class PlayerController : IPlayerController
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x000454A8 File Offset: 0x000436A8
		internal PlayerController(PlayerController.Definition A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("definition");
			}
			if (A_1.elements == null)
			{
				throw new ArgumentNullException("definition.elements");
			}
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput._id;
			this.KQmbrMECOMiHTPKZaCzqyypWvGSMA = A_1.playerId;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = A_1.enabled;
			List<PlayerController.Element> list = new List<PlayerController.Element>();
			List<PlayerController.Element> list2 = new List<PlayerController.Element>();
			List<PlayerController.Button> list3 = new List<PlayerController.Button>();
			List<PlayerController.Axis> list4 = new List<PlayerController.Axis>();
			foreach (PlayerController.Element.Definition definition in A_1.elements)
			{
				this.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(definition.OfgDAziylQzWAmgEqmUxEOQQxpqf(this), list, list2, list3, list4);
			}
			list.AddRange(list2);
			this.acTYCHyynJioaZYURtFjlFvWaewDA = new AList<PlayerController.Element>(list);
			this.DjYEgoNYKVFcoboLKtuOGTsAeCRX = new AList<PlayerController.Button>(list3);
			this.fYDUBBFgLarFSKFpRbMRQqSmBLICA = new AList<PlayerController.Axis>(list4);
			this.ApUVMyRbJsWEuhCESfCibxUIZNdc = new ReadOnlyCollection<PlayerController.Element>(this.acTYCHyynJioaZYURtFjlFvWaewDA);
			this.eYSGyrFbYlbevaAiJYMDRKFjfJdDb = new ReadOnlyCollection<PlayerController.Button>(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX);
			this.rmqhsrVDIEQFFqeQIQyXHAPlWDRn = new ReadOnlyCollection<PlayerController.Axis>(this.fYDUBBFgLarFSKFpRbMRQqSmBLICA);
			this.YHImOoIKxHhDpvlhAiJwUnnCaGukA = new List<PlayerController.Element.myJOOEriOHBWuyRJEOmbMRJWfASD>();
			ReInput.UpdateEndedEvent += new Action<UpdateLoopType>(this.MNgFrCujKeCDBKGisUtItwvkrBAUA);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000455E4 File Offset: 0x000437E4
		~PlayerController()
		{
			ReInput.UpdateEndedEvent -= new Action<UpdateLoopType>(this.MNgFrCujKeCDBKGisUtItwvkrBAUA);
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00015F2A File Offset: 0x0001412A
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0004561C File Offset: 0x0004381C
		public bool enabled
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (this.rxtlvrHnUnMbylxERfREDYZtKkxg == value)
				{
					return;
				}
				if (!value)
				{
					this.ClearVars();
				}
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
				for (int i = 0; i < this.acTYCHyynJioaZYURtFjlFvWaewDA._count; i++)
				{
					this.acTYCHyynJioaZYURtFjlFvWaewDA[i].enabled = value;
				}
				if (this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv != null)
				{
					try
					{
						this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv.Invoke(value);
					}
					catch (Exception ex)
					{
						string text = "An exception occurred in a listener of EnabledStateChangedEvent. This means an exception was thrown by your code.\n";
						Exception ex2 = ex;
						Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00015F4D File Offset: 0x0001414D
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x00015F70 File Offset: 0x00014170
		public int playerId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.KQmbrMECOMiHTPKZaCzqyypWvGSMA;
			}
			set
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (this.KQmbrMECOMiHTPKZaCzqyypWvGSMA == value)
				{
					return;
				}
				this.KQmbrMECOMiHTPKZaCzqyypWvGSMA = value;
				this.ClearVars();
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00015FA3 File Offset: 0x000141A3
		public IList<PlayerController.Button> buttons
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.eYSGyrFbYlbevaAiJYMDRKFjfJdDb;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00015FC6 File Offset: 0x000141C6
		public IList<PlayerController.Axis> axes
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.rmqhsrVDIEQFFqeQIQyXHAPlWDRn;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00015FE9 File Offset: 0x000141E9
		public IList<PlayerController.Element> elements
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this.ApUVMyRbJsWEuhCESfCibxUIZNdc;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001600C File Offset: 0x0001420C
		public int buttonCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				if (this.DjYEgoNYKVFcoboLKtuOGTsAeCRX == null)
				{
					return 0;
				}
				return this.DjYEgoNYKVFcoboLKtuOGTsAeCRX._count;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001603E File Offset: 0x0001423E
		public int axisCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				if (this.fYDUBBFgLarFSKFpRbMRQqSmBLICA == null)
				{
					return 0;
				}
				return this.fYDUBBFgLarFSKFpRbMRQqSmBLICA._count;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00016070 File Offset: 0x00014270
		public int elementCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				if (this.acTYCHyynJioaZYURtFjlFvWaewDA == null)
				{
					return 0;
				}
				return this.acTYCHyynJioaZYURtFjlFvWaewDA._count;
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000620 RID: 1568 RVA: 0x000160A2 File Offset: 0x000142A2
		// (remove) Token: 0x06000621 RID: 1569 RVA: 0x000160D5 File Offset: 0x000142D5
		public event Action<int, bool> ButtonStateChangedEvent
		{
			add
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.eZYLLffiLWkqGtdYwxgzLbTSCkNDA = (Action<int, bool>)Delegate.Combine(this.eZYLLffiLWkqGtdYwxgzLbTSCkNDA, value);
			}
			remove
			{
				this.eZYLLffiLWkqGtdYwxgzLbTSCkNDA = (Action<int, bool>)Delegate.Remove(this.eZYLLffiLWkqGtdYwxgzLbTSCkNDA, value);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000622 RID: 1570 RVA: 0x000160EE File Offset: 0x000142EE
		// (remove) Token: 0x06000623 RID: 1571 RVA: 0x00016121 File Offset: 0x00014321
		public event Action<int, float> AxisValueChangedEvent
		{
			add
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.RXZJOYONoCaeNzwfnmXwbZNPafkj = (Action<int, float>)Delegate.Combine(this.RXZJOYONoCaeNzwfnmXwbZNPafkj, value);
			}
			remove
			{
				this.RXZJOYONoCaeNzwfnmXwbZNPafkj = (Action<int, float>)Delegate.Remove(this.RXZJOYONoCaeNzwfnmXwbZNPafkj, value);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000624 RID: 1572 RVA: 0x0001613A File Offset: 0x0001433A
		// (remove) Token: 0x06000625 RID: 1573 RVA: 0x0001616D File Offset: 0x0001436D
		public event Action<bool> EnabledStateChangedEvent
		{
			add
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv = (Action<bool>)Delegate.Combine(this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv, value);
			}
			remove
			{
				this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv = (Action<bool>)Delegate.Remove(this.bcKxKrBdqGiVjxdVHFzXtgGNjKUv, value);
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00016186 File Offset: 0x00014386
		public bool GetButton(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index < this.DjYEgoNYKVFcoboLKtuOGTsAeCRX._count && this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[index].value;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000161C4 File Offset: 0x000143C4
		public bool GetButtonDown(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index < this.DjYEgoNYKVFcoboLKtuOGTsAeCRX._count && this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[index].justPressed;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00016202 File Offset: 0x00014402
		public bool GetButtonUp(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return index < this.DjYEgoNYKVFcoboLKtuOGTsAeCRX._count && this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[index].justReleased;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000456CC File Offset: 0x000438CC
		public float GetAxis(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (index >= this.fYDUBBFgLarFSKFpRbMRQqSmBLICA._count)
			{
				return 0f;
			}
			return this.fYDUBBFgLarFSKFpRbMRQqSmBLICA[index].value;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00045720 File Offset: 0x00043920
		public float GetAxisRaw(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (index >= this.fYDUBBFgLarFSKFpRbMRQqSmBLICA._count)
			{
				return 0f;
			}
			return this.fYDUBBFgLarFSKFpRbMRQqSmBLICA[index].valueRaw;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00016240 File Offset: 0x00014440
		public PlayerController.Element GetElement(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (index >= this.acTYCHyynJioaZYURtFjlFvWaewDA._count)
			{
				return null;
			}
			return this.acTYCHyynJioaZYURtFjlFvWaewDA[index];
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00016279 File Offset: 0x00014479
		public T GetElement<T>(int index) where T : PlayerController.Element
		{
			return this.GetElement(index) as T;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001628C File Offset: 0x0001448C
		internal Player QoPzDigcAwRaeDvSAhRZwZAfJjYR
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				return ReInput.players.GetPlayer(this.playerId);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000162A7 File Offset: 0x000144A7
		private void MNgFrCujKeCDBKGisUtItwvkrBAUA(UpdateLoopType A_1)
		{
			this.Update(A_1);
			this.UpdateFinished();
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00045774 File Offset: 0x00043974
		protected virtual bool Update(UpdateLoopType updateLoop)
		{
			if (!this.rxtlvrHnUnMbylxERfREDYZtKkxg)
			{
				return false;
			}
			bool flag = this.RXZJOYONoCaeNzwfnmXwbZNPafkj != null;
			bool flag2 = this.eZYLLffiLWkqGtdYwxgzLbTSCkNDA != null;
			for (int i = 0; i < this.acTYCHyynJioaZYURtFjlFvWaewDA._count; i++)
			{
				float num = 0f;
				if (flag && this.acTYCHyynJioaZYURtFjlFvWaewDA[i] is PlayerController.Axis)
				{
					PlayerController.Axis axis = this.acTYCHyynJioaZYURtFjlFvWaewDA[i] as PlayerController.Axis;
					if (axis.coordinateMode == AxisCoordinateMode.Absolute)
					{
						num = axis.value;
					}
					else
					{
						num = 0f;
					}
				}
				this.acTYCHyynJioaZYURtFjlFvWaewDA[i].mCOoPmlqmXBcfzoXPbliQNisdEYfA();
				if (flag2 && this.acTYCHyynJioaZYURtFjlFvWaewDA[i] is PlayerController.Button)
				{
					PlayerController.Button button = this.acTYCHyynJioaZYURtFjlFvWaewDA[i] as PlayerController.Button;
					if (button.justPressed && button.value)
					{
						this.YHImOoIKxHhDpvlhAiJwUnnCaGukA.Add(new PlayerController.Element.myJOOEriOHBWuyRJEOmbMRJWfASD(ControllerElementType.Button, i, 1f));
					}
					else if (button.justReleased && !button.value)
					{
						this.YHImOoIKxHhDpvlhAiJwUnnCaGukA.Add(new PlayerController.Element.myJOOEriOHBWuyRJEOmbMRJWfASD(ControllerElementType.Button, i, 0f));
					}
				}
				else if (flag && this.acTYCHyynJioaZYURtFjlFvWaewDA[i] is PlayerController.Axis)
				{
					this.YHImOoIKxHhDpvlhAiJwUnnCaGukA.Add(new PlayerController.Element.myJOOEriOHBWuyRJEOmbMRJWfASD(ControllerElementType.Axis, i, (this.acTYCHyynJioaZYURtFjlFvWaewDA[i] as PlayerController.Axis).value - num));
				}
			}
			return true;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000458D4 File Offset: 0x00043AD4
		protected virtual void UpdateFinished()
		{
			int count = this.YHImOoIKxHhDpvlhAiJwUnnCaGukA.Count;
			if (count > 0)
			{
				int i = 0;
				while (i < count)
				{
					PlayerController.Element.myJOOEriOHBWuyRJEOmbMRJWfASD myJOOEriOHBWuyRJEOmbMRJWfASD = this.YHImOoIKxHhDpvlhAiJwUnnCaGukA[i];
					if (myJOOEriOHBWuyRJEOmbMRJWfASD.DPFNZeHgCAdhNLpdBOojEJNdIkGcA == ControllerElementType.Button)
					{
						try
						{
							this.eZYLLffiLWkqGtdYwxgzLbTSCkNDA.Invoke(myJOOEriOHBWuyRJEOmbMRJWfASD.CdxQOLislCVcByNXjErsCCmpCDOmA, myJOOEriOHBWuyRJEOmbMRJWfASD.tkanFLmeRPeexFzEtxjzudHDkIbNA > 0f);
							goto IL_00B5;
						}
						catch (Exception ex)
						{
							string text = "An exception occurred in a listener of ButtonStateChangedEvent. This means an exception was thrown by your code.\n";
							Exception ex2 = ex;
							Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
							goto IL_00B5;
						}
						goto IL_0073;
					}
					goto IL_0073;
					IL_00B5:
					i++;
					continue;
					IL_0073:
					if (myJOOEriOHBWuyRJEOmbMRJWfASD.DPFNZeHgCAdhNLpdBOojEJNdIkGcA == ControllerElementType.Axis)
					{
						try
						{
							this.RXZJOYONoCaeNzwfnmXwbZNPafkj.Invoke(myJOOEriOHBWuyRJEOmbMRJWfASD.CdxQOLislCVcByNXjErsCCmpCDOmA, myJOOEriOHBWuyRJEOmbMRJWfASD.tkanFLmeRPeexFzEtxjzudHDkIbNA);
						}
						catch (Exception ex3)
						{
							string text2 = "An exception occurred in a listener of AxisValueChangedEvent. This means an exception was thrown by your code.\n";
							Exception ex4 = ex3;
							Logger.LogError(text2 + ((ex4 != null) ? ex4.ToString() : null));
						}
						goto IL_00B5;
					}
					goto IL_00B5;
				}
				this.YHImOoIKxHhDpvlhAiJwUnnCaGukA.Clear();
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000162B7 File Offset: 0x000144B7
		protected virtual void ClearVars()
		{
			this.YHImOoIKxHhDpvlhAiJwUnnCaGukA.Clear();
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000459C8 File Offset: 0x00043BC8
		internal void ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(PlayerController.Element A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			if (A_1 is PlayerController.Axis)
			{
				this.fYDUBBFgLarFSKFpRbMRQqSmBLICA.Add(A_1 as PlayerController.Axis);
			}
			else if (A_1 is PlayerController.Button)
			{
				this.DjYEgoNYKVFcoboLKtuOGTsAeCRX.Add(A_1 as PlayerController.Button);
			}
			this.acTYCHyynJioaZYURtFjlFvWaewDA.Add(A_1);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00045A1C File Offset: 0x00043C1C
		private void ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(PlayerController.Element A_1, List<PlayerController.Element> A_2, List<PlayerController.Element> A_3, List<PlayerController.Button> A_4, List<PlayerController.Axis> A_5)
		{
			if (A_1 == null)
			{
				return;
			}
			A_1.GetType();
			if (A_1 is PlayerController.ElementWithSource)
			{
				if (A_1 is PlayerController.Button)
				{
					A_4.Add((PlayerController.Button)A_1);
				}
				else
				{
					if (!(A_1 is PlayerController.Axis))
					{
						string text = "Unknown Element type encountered: ";
						Type type = A_1.GetType();
						Logger.LogWarning(text + ((type != null) ? type.ToString() : null));
						return;
					}
					A_5.Add((PlayerController.Axis)A_1);
				}
				A_2.Add(A_1);
				return;
			}
			if (A_1 is PlayerController.CompoundElement)
			{
				using (TempListPool.TList<PlayerController.Element> tlist = TempListPool.GetTList<PlayerController.Element>())
				{
					List<PlayerController.Element> list = tlist.list;
					(A_1 as PlayerController.CompoundElement).rrVRvCifbMoUAXfIoUStUJCeLByX(list);
					for (int i = 0; i < list.Count; i++)
					{
						this.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(list[i], A_2, A_3, A_4, A_5);
					}
				}
				A_3.Add(A_1);
				return;
			}
			string text2 = "Unknown Element type encountered: ";
			Type type2 = A_1.GetType();
			Logger.LogWarning(text2 + ((type2 != null) ? type2.ToString() : null));
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00045B20 File Offset: 0x00043D20
		internal static int MBwjBdeDEqknWEQpDMoWdYsuIIuyA<\u0001>(IList<\u0001> A_0, Predicate<\u0001> A_1, int A_2) where \u0001 : PlayerController.Element
		{
			int num = 0;
			for (int i = 0; i < A_0.Count; i++)
			{
				if (A_1.Invoke(A_0[i]))
				{
					num++;
				}
				if (num == A_2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0400039B RID: 923
		internal readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x0400039C RID: 924
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x0400039D RID: 925
		private int KQmbrMECOMiHTPKZaCzqyypWvGSMA;

		// Token: 0x0400039E RID: 926
		private readonly AList<PlayerController.Element> acTYCHyynJioaZYURtFjlFvWaewDA;

		// Token: 0x0400039F RID: 927
		private readonly AList<PlayerController.Button> DjYEgoNYKVFcoboLKtuOGTsAeCRX;

		// Token: 0x040003A0 RID: 928
		private readonly AList<PlayerController.Axis> fYDUBBFgLarFSKFpRbMRQqSmBLICA;

		// Token: 0x040003A1 RID: 929
		private readonly ReadOnlyCollection<PlayerController.Element> ApUVMyRbJsWEuhCESfCibxUIZNdc;

		// Token: 0x040003A2 RID: 930
		private readonly ReadOnlyCollection<PlayerController.Button> eYSGyrFbYlbevaAiJYMDRKFjfJdDb;

		// Token: 0x040003A3 RID: 931
		private readonly ReadOnlyCollection<PlayerController.Axis> rmqhsrVDIEQFFqeQIQyXHAPlWDRn;

		// Token: 0x040003A4 RID: 932
		private readonly List<PlayerController.Element.myJOOEriOHBWuyRJEOmbMRJWfASD> YHImOoIKxHhDpvlhAiJwUnnCaGukA;

		// Token: 0x040003A5 RID: 933
		private Action<int, bool> eZYLLffiLWkqGtdYwxgzLbTSCkNDA;

		// Token: 0x040003A6 RID: 934
		private Action<int, float> RXZJOYONoCaeNzwfnmXwbZNPafkj;

		// Token: 0x040003A7 RID: 935
		private Action<bool> bcKxKrBdqGiVjxdVHFzXtgGNjKUv;

		// Token: 0x02000094 RID: 148
		public class Definition
		{
			// Token: 0x040003A8 RID: 936
			public bool enabled = true;

			// Token: 0x040003A9 RID: 937
			public int playerId = -1;

			// Token: 0x040003AA RID: 938
			public ICollection<PlayerController.Element.Definition> elements;
		}

		// Token: 0x02000095 RID: 149
		public static class Factory
		{
			// Token: 0x06000636 RID: 1590 RVA: 0x000162DA File Offset: 0x000144DA
			public static PlayerController Create(PlayerController.Definition definition)
			{
				return new PlayerController(definition);
			}
		}

		// Token: 0x02000096 RID: 150
		public class Axis : PlayerController.ElementWithSource
		{
			// Token: 0x06000637 RID: 1591 RVA: 0x000162E2 File Offset: 0x000144E2
			internal Axis(PlayerController A_1, PlayerController.Axis.Definition A_2)
				: base(A_1, A_2)
			{
				this.xnuCEbHKHFvENRxZMUhpoAhvDqiGA = A_2.absoluteToRelativeSensitivity;
				this.XExNRSNKCDCJIMKHQRCxnqtguGAt = A_2.coordinateMode;
			}

			// Token: 0x1700021D RID: 541
			// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001630F File Offset: 0x0001450F
			// (set) Token: 0x06000639 RID: 1593 RVA: 0x00016317 File Offset: 0x00014517
			public float absoluteToRelativeSensitivity
			{
				get
				{
					return this.xnuCEbHKHFvENRxZMUhpoAhvDqiGA;
				}
				set
				{
					if (value < 0f)
					{
						value = 0f;
					}
					this.xnuCEbHKHFvENRxZMUhpoAhvDqiGA = value;
				}
			}

			// Token: 0x1700021E RID: 542
			// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001632F File Offset: 0x0001452F
			public AxisCoordinateMode coordinateMode
			{
				get
				{
					return this.XExNRSNKCDCJIMKHQRCxnqtguGAt;
				}
			}

			// Token: 0x1700021F RID: 543
			// (get) Token: 0x0600063B RID: 1595 RVA: 0x00045B5C File Offset: 0x00043D5C
			public virtual float value
			{
				get
				{
					if (!base.rDBiBefYVboFSZZOCOAJNsQTjjDp || base.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
					{
						return 0f;
					}
					float num = base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetAxis(base.actionId);
					AxisCoordinateMode axisCoordinateMode = base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetAxisCoordinateMode(base.actionId);
					if (axisCoordinateMode != AxisCoordinateMode.Absolute)
					{
						if (axisCoordinateMode == AxisCoordinateMode.Relative && this.XExNRSNKCDCJIMKHQRCxnqtguGAt == AxisCoordinateMode.Absolute)
						{
							return 0f;
						}
					}
					else if (this.XExNRSNKCDCJIMKHQRCxnqtguGAt == AxisCoordinateMode.Relative)
					{
						num *= (float)ReInput.unscaledDeltaTime * this.xnuCEbHKHFvENRxZMUhpoAhvDqiGA;
					}
					return num;
				}
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x0600063C RID: 1596 RVA: 0x00016337 File Offset: 0x00014537
			public virtual float valueRaw
			{
				get
				{
					if (!base.rDBiBefYVboFSZZOCOAJNsQTjjDp || base.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
					{
						return 0f;
					}
					return base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetAxisRaw(base.actionId);
				}
			}

			// Token: 0x040003AB RID: 939
			internal const float axNqPfuTuOWIxwFhKQChudaFbOjR = 1f;

			// Token: 0x040003AC RID: 940
			[CustomObfuscation(rename = false)]
			internal const AxisCoordinateMode defaultAxisCoordinateMode = AxisCoordinateMode.Absolute;

			// Token: 0x040003AD RID: 941
			private float xnuCEbHKHFvENRxZMUhpoAhvDqiGA = 1f;

			// Token: 0x040003AE RID: 942
			private AxisCoordinateMode XExNRSNKCDCJIMKHQRCxnqtguGAt;

			// Token: 0x02000097 RID: 151
			public new class Definition : PlayerController.ElementWithSource.Definition
			{
				// Token: 0x0600063D RID: 1597 RVA: 0x00016360 File Offset: 0x00014560
				public Definition()
				{
					this.coordinateMode = AxisCoordinateMode.Absolute;
					this.absoluteToRelativeSensitivity = 1f;
				}

				// Token: 0x0600063E RID: 1598 RVA: 0x0001637A File Offset: 0x0001457A
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.Axis(A_1, this);
				}

				// Token: 0x040003AF RID: 943
				public AxisCoordinateMode coordinateMode;

				// Token: 0x040003B0 RID: 944
				public float absoluteToRelativeSensitivity;
			}
		}

		// Token: 0x02000098 RID: 152
		public class MouseAxis : PlayerController.Axis
		{
			// Token: 0x0600063F RID: 1599 RVA: 0x00016383 File Offset: 0x00014583
			internal MouseAxis(PlayerController A_1, PlayerController.MouseAxis.Definition A_2)
				: base(A_1, A_2)
			{
			}

			// Token: 0x17000221 RID: 545
			// (get) Token: 0x06000640 RID: 1600 RVA: 0x00045BD4 File Offset: 0x00043DD4
			public override float value
			{
				get
				{
					float num = base.value;
					if (num == 0f)
					{
						return 0f;
					}
					if (base.coordinateMode == AxisCoordinateMode.Relative && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetAxisCoordinateMode(base.actionId) == AxisCoordinateMode.Absolute)
					{
						num *= (float)Screen.currentResolution.width / 1920f;
					}
					return num;
				}
			}

			// Token: 0x040003B1 RID: 945
			[CustomObfuscation(rename = false)]
			internal new const AxisCoordinateMode defaultAxisCoordinateMode = AxisCoordinateMode.Relative;

			// Token: 0x040003B2 RID: 946
			[CustomObfuscation(rename = false)]
			internal const float defaultAbsoluteToRelativeSensitivity = 600f;

			// Token: 0x02000099 RID: 153
			public new class Definition : PlayerController.Axis.Definition
			{
				// Token: 0x06000641 RID: 1601 RVA: 0x0001638D File Offset: 0x0001458D
				public Definition()
				{
					this.coordinateMode = AxisCoordinateMode.Relative;
					this.absoluteToRelativeSensitivity = 600f;
				}

				// Token: 0x06000642 RID: 1602 RVA: 0x000163A7 File Offset: 0x000145A7
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.MouseAxis(A_1, this);
				}
			}
		}

		// Token: 0x0200009A RID: 154
		public class Axis2D : PlayerController.CompoundElement
		{
			// Token: 0x06000643 RID: 1603 RVA: 0x000163B0 File Offset: 0x000145B0
			internal Axis2D(PlayerController A_1, PlayerController.Axis2D.Definition A_2, PlayerController.Element.Definition[] A_3)
				: base(A_1, A_2, A_3)
			{
			}

			// Token: 0x06000644 RID: 1604 RVA: 0x00045C2C File Offset: 0x00043E2C
			internal Axis2D(PlayerController A_1, PlayerController.Axis2D.Definition A_2)
			{
				PlayerController.Element.Definition[] array;
				if (A_2 == null)
				{
					array = null;
				}
				else
				{
					PlayerController.Element.Definition[] array2 = new PlayerController.Element.Definition[2];
					array2[0] = ((A_2.xAxis != null) ? A_2.xAxis : new PlayerController.Axis.Definition());
					array = array2;
					array2[1] = ((A_2.yAxis != null) ? A_2.yAxis : new PlayerController.Axis.Definition());
				}
				base..ctor(A_1, A_2, array);
			}

			// Token: 0x17000222 RID: 546
			// (get) Token: 0x06000645 RID: 1605 RVA: 0x000163BB File Offset: 0x000145BB
			public PlayerController.Axis xAxis
			{
				get
				{
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.Axis>(0);
				}
			}

			// Token: 0x17000223 RID: 547
			// (get) Token: 0x06000646 RID: 1606 RVA: 0x000163C4 File Offset: 0x000145C4
			public PlayerController.Axis yAxis
			{
				get
				{
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.Axis>(1);
				}
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x06000647 RID: 1607 RVA: 0x000163CD File Offset: 0x000145CD
			public virtual Vector2 value
			{
				get
				{
					return new Vector2(base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.Axis>(0).value, base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.Axis>(1).value);
				}
			}

			// Token: 0x17000225 RID: 549
			// (get) Token: 0x06000648 RID: 1608 RVA: 0x000163EC File Offset: 0x000145EC
			public virtual Vector2 valueRaw
			{
				get
				{
					return new Vector2(base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.Axis>(0).valueRaw, base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.Axis>(1).valueRaw);
				}
			}

			// Token: 0x040003B3 RID: 947
			internal const int FdUvwyvECjvdOoJaOCRHFZgcIwNE = 0;

			// Token: 0x040003B4 RID: 948
			internal const int RKTFIbYhJUlJlcPDoKtlHpMAJgPX = 1;

			// Token: 0x040003B5 RID: 949
			internal const int VswPJIYxunqljusHvjdIuEYxhpzo = 2;

			// Token: 0x0200009B RID: 155
			public new class Definition : PlayerController.CompoundElement.Definition
			{
				// Token: 0x17000226 RID: 550
				// (get) Token: 0x0600064A RID: 1610 RVA: 0x00016413 File Offset: 0x00014613
				// (set) Token: 0x0600064B RID: 1611 RVA: 0x0001641B File Offset: 0x0001461B
				public PlayerController.Axis.Definition xAxis
				{
					get
					{
						return this.lfzqphWDMvaqNFiFKOFegsMATiXQ;
					}
					set
					{
						this.lfzqphWDMvaqNFiFKOFegsMATiXQ = value;
					}
				}

				// Token: 0x17000227 RID: 551
				// (get) Token: 0x0600064C RID: 1612 RVA: 0x00016424 File Offset: 0x00014624
				// (set) Token: 0x0600064D RID: 1613 RVA: 0x0001642C File Offset: 0x0001462C
				public PlayerController.Axis.Definition yAxis
				{
					get
					{
						return this.dFqmcANGGubZwdBYNbwefTGrkaWHb;
					}
					set
					{
						this.dFqmcANGGubZwdBYNbwefTGrkaWHb = value;
					}
				}

				// Token: 0x0600064E RID: 1614 RVA: 0x00016435 File Offset: 0x00014635
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.Axis2D(A_1, this);
				}

				// Token: 0x040003B6 RID: 950
				private PlayerController.Axis.Definition lfzqphWDMvaqNFiFKOFegsMATiXQ;

				// Token: 0x040003B7 RID: 951
				private PlayerController.Axis.Definition dFqmcANGGubZwdBYNbwefTGrkaWHb;
			}
		}

		// Token: 0x0200009C RID: 156
		public sealed class MouseAxis2D : PlayerController.Axis2D
		{
			// Token: 0x0600064F RID: 1615 RVA: 0x00045C80 File Offset: 0x00043E80
			internal MouseAxis2D(PlayerController A_1, PlayerController.MouseAxis2D.Definition A_2)
			{
				PlayerController.Element.Definition[] array;
				if (A_2 == null)
				{
					array = null;
				}
				else
				{
					PlayerController.Element.Definition[] array2 = new PlayerController.Element.Definition[2];
					array2[0] = ((A_2.xAxis != null) ? A_2.xAxis : new PlayerController.MouseAxis.Definition());
					array = array2;
					array2[1] = ((A_2.yAxis != null) ? A_2.yAxis : new PlayerController.MouseAxis.Definition());
				}
				base..ctor(A_1, A_2, array);
			}

			// Token: 0x17000228 RID: 552
			// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001643E File Offset: 0x0001463E
			public new PlayerController.MouseAxis xAxis
			{
				get
				{
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.MouseAxis>(0);
				}
			}

			// Token: 0x17000229 RID: 553
			// (get) Token: 0x06000651 RID: 1617 RVA: 0x00016447 File Offset: 0x00014647
			public new PlayerController.MouseAxis yAxis
			{
				get
				{
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.MouseAxis>(1);
				}
			}

			// Token: 0x0200009D RID: 157
			public new class Definition : PlayerController.Axis2D.Definition
			{
				// Token: 0x1700022A RID: 554
				// (get) Token: 0x06000653 RID: 1619 RVA: 0x00016458 File Offset: 0x00014658
				// (set) Token: 0x06000654 RID: 1620 RVA: 0x00016465 File Offset: 0x00014665
				public new PlayerController.MouseAxis.Definition xAxis
				{
					get
					{
						return base.xAxis as PlayerController.MouseAxis.Definition;
					}
					set
					{
						base.xAxis = value;
					}
				}

				// Token: 0x1700022B RID: 555
				// (get) Token: 0x06000655 RID: 1621 RVA: 0x0001646E File Offset: 0x0001466E
				// (set) Token: 0x06000656 RID: 1622 RVA: 0x0001647B File Offset: 0x0001467B
				public new PlayerController.MouseAxis.Definition yAxis
				{
					get
					{
						return base.yAxis as PlayerController.MouseAxis.Definition;
					}
					set
					{
						base.yAxis = value;
					}
				}

				// Token: 0x06000657 RID: 1623 RVA: 0x00016484 File Offset: 0x00014684
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.MouseAxis2D(A_1, this);
				}
			}
		}

		// Token: 0x0200009E RID: 158
		public sealed class Button : PlayerController.ElementWithSource
		{
			// Token: 0x06000658 RID: 1624 RVA: 0x0001648D File Offset: 0x0001468D
			internal Button(PlayerController A_1, PlayerController.Button.Definition A_2)
				: base(A_1, A_2)
			{
			}

			// Token: 0x1700022C RID: 556
			// (get) Token: 0x06000659 RID: 1625 RVA: 0x00016497 File Offset: 0x00014697
			public bool value
			{
				get
				{
					return base.rDBiBefYVboFSZZOCOAJNsQTjjDp && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetButton(base.actionId);
				}
			}

			// Token: 0x1700022D RID: 557
			// (get) Token: 0x0600065A RID: 1626 RVA: 0x000164BC File Offset: 0x000146BC
			public bool valuePrev
			{
				get
				{
					return base.rDBiBefYVboFSZZOCOAJNsQTjjDp && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetButtonPrev(base.actionId);
				}
			}

			// Token: 0x1700022E RID: 558
			// (get) Token: 0x0600065B RID: 1627 RVA: 0x000164E1 File Offset: 0x000146E1
			public bool justPressed
			{
				get
				{
					return base.rDBiBefYVboFSZZOCOAJNsQTjjDp && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetButtonDown(base.actionId);
				}
			}

			// Token: 0x1700022F RID: 559
			// (get) Token: 0x0600065C RID: 1628 RVA: 0x00016506 File Offset: 0x00014706
			public bool justReleased
			{
				get
				{
					return base.rDBiBefYVboFSZZOCOAJNsQTjjDp && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR != null && base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetButtonUp(base.actionId);
				}
			}

			// Token: 0x0200009F RID: 159
			public new class Definition : PlayerController.ElementWithSource.Definition
			{
				// Token: 0x0600065E RID: 1630 RVA: 0x00016533 File Offset: 0x00014733
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.Button(A_1, this);
				}
			}
		}

		// Token: 0x020000A0 RID: 160
		public abstract class CompoundElement : PlayerController.Element
		{
			// Token: 0x0600065F RID: 1631 RVA: 0x00045CD4 File Offset: 0x00043ED4
			internal CompoundElement(PlayerController A_1, PlayerController.CompoundElement.Definition A_2, PlayerController.Element.Definition[] A_3)
				: base(A_1, A_2)
			{
				this.acTYCHyynJioaZYURtFjlFvWaewDA = new List<PlayerController.Element>();
				if (A_3 != null)
				{
					for (int i = 0; i < A_3.Length; i++)
					{
						if (A_3[i] != null)
						{
							this.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(A_3[i].OfgDAziylQzWAmgEqmUxEOQQxpqf(A_1));
						}
					}
				}
			}

			// Token: 0x17000230 RID: 560
			// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001653C File Offset: 0x0001473C
			internal int MHkVkkcJJtZuGLcDraEyVkFhgPMIA
			{
				get
				{
					return this.acTYCHyynJioaZYURtFjlFvWaewDA.Count;
				}
			}

			// Token: 0x06000661 RID: 1633 RVA: 0x00045D1C File Offset: 0x00043F1C
			internal \u0001 enmNWzyNioDpVFmLDPlwnqEkqVIq<\u0001>(int A_1) where \u0001 : PlayerController.Element
			{
				if (A_1 >= this.acTYCHyynJioaZYURtFjlFvWaewDA.Count)
				{
					return default(\u0001);
				}
				return this.acTYCHyynJioaZYURtFjlFvWaewDA[A_1] as \u0001;
			}

			// Token: 0x06000662 RID: 1634 RVA: 0x00045D58 File Offset: 0x00043F58
			internal void rrVRvCifbMoUAXfIoUStUJCeLByX(List<PlayerController.Element> A_1)
			{
				for (int i = 0; i < this.acTYCHyynJioaZYURtFjlFvWaewDA.Count; i++)
				{
					if (this.acTYCHyynJioaZYURtFjlFvWaewDA[i] is PlayerController.CompoundElement)
					{
						(this.acTYCHyynJioaZYURtFjlFvWaewDA[i] as PlayerController.CompoundElement).rrVRvCifbMoUAXfIoUStUJCeLByX(A_1);
					}
					else
					{
						A_1.Add(this.acTYCHyynJioaZYURtFjlFvWaewDA[i]);
					}
				}
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x00016549 File Offset: 0x00014749
			internal void ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(PlayerController.Element A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("element");
				}
				this.acTYCHyynJioaZYURtFjlFvWaewDA.Add(A_1);
				A_1.IZwdVbfeoKsLFJZxkxFxCpvyWmuoA = true;
			}

			// Token: 0x040003B8 RID: 952
			private readonly List<PlayerController.Element> acTYCHyynJioaZYURtFjlFvWaewDA;

			// Token: 0x020000A1 RID: 161
			public new abstract class Definition : PlayerController.Element.Definition
			{
				// Token: 0x06000664 RID: 1636 RVA: 0x0001656C File Offset: 0x0001476C
				public Definition()
				{
				}
			}
		}

		// Token: 0x020000A2 RID: 162
		public abstract class Element
		{
			// Token: 0x06000665 RID: 1637 RVA: 0x00045DBC File Offset: 0x00043FBC
			internal Element(PlayerController A_1, PlayerController.Element.Definition A_2)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("parent");
				}
				if (A_2 == null)
				{
					throw new ArgumentNullException("definition");
				}
				this.nusfbvcihdtKbShXoKRaktyqVvjz = A_1;
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = A_2.enabled;
				this.cThpMIMwABeOIHYQbsAbNnnwbFLm = A_2.name;
			}

			// Token: 0x17000231 RID: 561
			// (get) Token: 0x06000666 RID: 1638 RVA: 0x00016574 File Offset: 0x00014774
			protected Player QoPzDigcAwRaeDvSAhRZwZAfJjYR
			{
				get
				{
					if (!ReInput.isReady)
					{
						return null;
					}
					return ReInput.players.GetPlayer(this.nusfbvcihdtKbShXoKRaktyqVvjz.KQmbrMECOMiHTPKZaCzqyypWvGSMA);
				}
			}

			// Token: 0x17000232 RID: 562
			// (get) Token: 0x06000667 RID: 1639 RVA: 0x00016594 File Offset: 0x00014794
			protected bool rDBiBefYVboFSZZOCOAJNsQTjjDp
			{
				get
				{
					return this.rxtlvrHnUnMbylxERfREDYZtKkxg && this.nusfbvcihdtKbShXoKRaktyqVvjz.rxtlvrHnUnMbylxERfREDYZtKkxg;
				}
			}

			// Token: 0x17000233 RID: 563
			// (get) Token: 0x06000668 RID: 1640 RVA: 0x000165AB File Offset: 0x000147AB
			// (set) Token: 0x06000669 RID: 1641 RVA: 0x000165B3 File Offset: 0x000147B3
			internal bool IZwdVbfeoKsLFJZxkxFxCpvyWmuoA
			{
				get
				{
					return this.UdrdGCRicNaIlESeOVIlizQRZCFIA;
				}
				set
				{
					this.UdrdGCRicNaIlESeOVIlizQRZCFIA = true;
				}
			}

			// Token: 0x17000234 RID: 564
			// (get) Token: 0x0600066A RID: 1642 RVA: 0x000165BC File Offset: 0x000147BC
			// (set) Token: 0x0600066B RID: 1643 RVA: 0x000165C4 File Offset: 0x000147C4
			public bool enabled
			{
				get
				{
					return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
				}
				set
				{
					if (this.rxtlvrHnUnMbylxERfREDYZtKkxg == value)
					{
						return;
					}
					this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
					this.EnabledStateChanged(value);
				}
			}

			// Token: 0x17000235 RID: 565
			// (get) Token: 0x0600066C RID: 1644 RVA: 0x000165DE File Offset: 0x000147DE
			// (set) Token: 0x0600066D RID: 1645 RVA: 0x000165E6 File Offset: 0x000147E6
			public string name
			{
				get
				{
					return this.cThpMIMwABeOIHYQbsAbNnnwbFLm;
				}
				set
				{
					this.cThpMIMwABeOIHYQbsAbNnnwbFLm = value;
				}
			}

			// Token: 0x0600066E RID: 1646 RVA: 0x00011D31 File Offset: 0x0000FF31
			internal virtual void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
			{
			}

			// Token: 0x0600066F RID: 1647 RVA: 0x00011D31 File Offset: 0x0000FF31
			protected virtual void EnabledStateChanged(bool state)
			{
			}

			// Token: 0x06000670 RID: 1648 RVA: 0x000165EF File Offset: 0x000147EF
			[CustomObfuscation(rename = false)]
			internal static bool IsTypeWithSource(PlayerController.Element.Type type)
			{
				if (PlayerController.Element.xrPDnzfYkpscfcAUrplXRLSjlZQb == null)
				{
					PlayerController.Element.xrPDnzfYkpscfcAUrplXRLSjlZQb = (int[])Enum.GetValues(typeof(PlayerController.Element.TypeWithSource));
				}
				return ArrayTools.Contains<int>(PlayerController.Element.xrPDnzfYkpscfcAUrplXRLSjlZQb, (int)type);
			}

			// Token: 0x06000671 RID: 1649 RVA: 0x0001661C File Offset: 0x0001481C
			[CustomObfuscation(rename = false)]
			internal static bool IsCompoundType(PlayerController.Element.Type type)
			{
				if (PlayerController.Element.pyVeGMCamoNRCwKaQfbdfYjTgTmD == null)
				{
					PlayerController.Element.pyVeGMCamoNRCwKaQfbdfYjTgTmD = (int[])Enum.GetValues(typeof(PlayerController.Element.CompoundTypes));
				}
				return ArrayTools.Contains<int>(PlayerController.Element.pyVeGMCamoNRCwKaQfbdfYjTgTmD, (int)type);
			}

			// Token: 0x06000672 RID: 1650 RVA: 0x00016649 File Offset: 0x00014849
			[CustomObfuscation(rename = false)]
			internal static int GetMaxElementCount(PlayerController.Element.Type type)
			{
				if (PlayerController.Element.IsTypeWithSource(type))
				{
					return 1;
				}
				if (!PlayerController.Element.IsCompoundType(type))
				{
					throw new NotImplementedException();
				}
				switch (type)
				{
				case PlayerController.Element.Type.Axis2D:
					return 2;
				case PlayerController.Element.Type.MouseAxis2D:
					return 2;
				case PlayerController.Element.Type.MouseWheel:
					return 2;
				default:
					throw new NotImplementedException();
				}
			}

			// Token: 0x06000673 RID: 1651 RVA: 0x00045E14 File Offset: 0x00044014
			[CustomObfuscation(rename = false)]
			internal static string GetElementTitle(PlayerController.Element.Type type, int index)
			{
				if (index < 0 || index > PlayerController.Element.GetMaxElementCount(type))
				{
					return null;
				}
				if (PlayerController.Element.IsTypeWithSource(type))
				{
					return null;
				}
				if (!PlayerController.Element.IsCompoundType(type))
				{
					throw new NotImplementedException();
				}
				if (type - PlayerController.Element.Type.Axis2D > 2)
				{
					throw new NotImplementedException();
				}
				if (index != 0)
				{
					return "Y Axis";
				}
				return "X Axis";
			}

			// Token: 0x06000674 RID: 1652 RVA: 0x00045E64 File Offset: 0x00044064
			[CustomObfuscation(rename = false)]
			internal static PlayerController.Element.Definition CreateDefinition(PlayerController.Element.Type type)
			{
				switch (type)
				{
				case PlayerController.Element.Type.Button:
					return new PlayerController.Button.Definition();
				case PlayerController.Element.Type.Axis:
					return new PlayerController.Axis.Definition();
				case PlayerController.Element.Type.MouseAxis:
					return new PlayerController.MouseAxis.Definition();
				case PlayerController.Element.Type.MouseWheelAxis:
					return new PlayerController.MouseWheelAxis.Definition();
				default:
					switch (type)
					{
					case PlayerController.Element.Type.Axis2D:
						return new PlayerController.Axis2D.Definition();
					case PlayerController.Element.Type.MouseAxis2D:
						return new PlayerController.MouseAxis2D.Definition();
					case PlayerController.Element.Type.MouseWheel:
						return new PlayerController.MouseWheel.Definition();
					default:
						throw new NotImplementedException();
					}
					break;
				}
			}

			// Token: 0x040003B9 RID: 953
			[CustomObfuscation(rename = false)]
			internal const bool defaultEnabled = true;

			// Token: 0x040003BA RID: 954
			private readonly PlayerController nusfbvcihdtKbShXoKRaktyqVvjz;

			// Token: 0x040003BB RID: 955
			private bool UdrdGCRicNaIlESeOVIlizQRZCFIA;

			// Token: 0x040003BC RID: 956
			private bool rxtlvrHnUnMbylxERfREDYZtKkxg = true;

			// Token: 0x040003BD RID: 957
			private string cThpMIMwABeOIHYQbsAbNnnwbFLm;

			// Token: 0x040003BE RID: 958
			private static int[] xrPDnzfYkpscfcAUrplXRLSjlZQb;

			// Token: 0x040003BF RID: 959
			private static int[] pyVeGMCamoNRCwKaQfbdfYjTgTmD;

			// Token: 0x020000A3 RID: 163
			[CustomObfuscation(rename = false)]
			internal enum Type
			{
				// Token: 0x040003C1 RID: 961
				[CustomObfuscation(rename = false)]
				Button,
				// Token: 0x040003C2 RID: 962
				[CustomObfuscation(rename = false)]
				Axis,
				// Token: 0x040003C3 RID: 963
				[CustomObfuscation(rename = false)]
				MouseAxis,
				// Token: 0x040003C4 RID: 964
				[CustomObfuscation(rename = false)]
				MouseWheelAxis,
				// Token: 0x040003C5 RID: 965
				[CustomObfuscation(rename = false)]
				Axis2D = 100,
				// Token: 0x040003C6 RID: 966
				[CustomObfuscation(rename = false)]
				MouseAxis2D,
				// Token: 0x040003C7 RID: 967
				[CustomObfuscation(rename = false)]
				MouseWheel
			}

			// Token: 0x020000A4 RID: 164
			[CustomObfuscation(rename = false)]
			internal enum TypeWithSource
			{
				// Token: 0x040003C9 RID: 969
				[CustomObfuscation(rename = false)]
				Button,
				// Token: 0x040003CA RID: 970
				[CustomObfuscation(rename = false)]
				Axis,
				// Token: 0x040003CB RID: 971
				[CustomObfuscation(rename = false)]
				MouseAxis,
				// Token: 0x040003CC RID: 972
				[CustomObfuscation(rename = false)]
				MouseWheelAxis
			}

			// Token: 0x020000A5 RID: 165
			[CustomObfuscation(rename = false)]
			internal enum CompoundTypes
			{
				// Token: 0x040003CE RID: 974
				[CustomObfuscation(rename = false)]
				Axis2D = 100,
				// Token: 0x040003CF RID: 975
				[CustomObfuscation(rename = false)]
				MouseAxis2D,
				// Token: 0x040003D0 RID: 976
				[CustomObfuscation(rename = false)]
				MouseWheel
			}

			// Token: 0x020000A6 RID: 166
			public abstract class Definition
			{
				// Token: 0x06000675 RID: 1653 RVA: 0x00016685 File Offset: 0x00014885
				public Definition()
				{
					this.enabled = true;
					this.name = null;
				}

				// Token: 0x06000676 RID: 1654
				internal abstract PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController);

				// Token: 0x040003D1 RID: 977
				public bool enabled;

				// Token: 0x040003D2 RID: 978
				public string name;
			}

			// Token: 0x020000A7 RID: 167
			internal struct myJOOEriOHBWuyRJEOmbMRJWfASD
			{
				// Token: 0x06000677 RID: 1655 RVA: 0x0001669B File Offset: 0x0001489B
				public myJOOEriOHBWuyRJEOmbMRJWfASD(ControllerElementType A_1, int A_2, float A_3)
				{
					this.DPFNZeHgCAdhNLpdBOojEJNdIkGcA = A_1;
					this.CdxQOLislCVcByNXjErsCCmpCDOmA = A_2;
					this.tkanFLmeRPeexFzEtxjzudHDkIbNA = A_3;
				}

				// Token: 0x040003D3 RID: 979
				public ControllerElementType DPFNZeHgCAdhNLpdBOojEJNdIkGcA;

				// Token: 0x040003D4 RID: 980
				public int CdxQOLislCVcByNXjErsCCmpCDOmA;

				// Token: 0x040003D5 RID: 981
				public float tkanFLmeRPeexFzEtxjzudHDkIbNA;
			}
		}

		// Token: 0x020000A8 RID: 168
		public abstract class ElementWithSource : PlayerController.Element
		{
			// Token: 0x06000678 RID: 1656 RVA: 0x000166B2 File Offset: 0x000148B2
			internal ElementWithSource(PlayerController A_1, PlayerController.ElementWithSource.Definition A_2)
				: base(A_1, A_2)
			{
				this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = A_2.actionId;
			}

			// Token: 0x17000236 RID: 566
			// (get) Token: 0x06000679 RID: 1657 RVA: 0x000166CF File Offset: 0x000148CF
			// (set) Token: 0x0600067A RID: 1658 RVA: 0x000166D7 File Offset: 0x000148D7
			public int actionId
			{
				get
				{
					return this.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
				}
				set
				{
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = value;
				}
			}

			// Token: 0x17000237 RID: 567
			// (get) Token: 0x0600067B RID: 1659 RVA: 0x00045ED0 File Offset: 0x000440D0
			// (set) Token: 0x0600067C RID: 1660 RVA: 0x00045F0C File Offset: 0x0004410C
			public string actionName
			{
				get
				{
					if (!ReInput.isReady || this.WGaCwMFnzJIRwKFtVSKYoRxdFCic < 0)
					{
						return null;
					}
					InputAction action = ReInput.mapping.GetAction(this.WGaCwMFnzJIRwKFtVSKYoRxdFCic);
					if (action == null)
					{
						return null;
					}
					return action.name;
				}
				set
				{
					if (!ReInput.isReady)
					{
						return;
					}
					InputAction action = ReInput.mapping.GetAction(value);
					if (action == null)
					{
						this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;
						return;
					}
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = action.id;
				}
			}

			// Token: 0x040003D6 RID: 982
			[CustomObfuscation(rename = false)]
			internal const int defaultActionId = -1;

			// Token: 0x040003D7 RID: 983
			private int WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;

			// Token: 0x020000A9 RID: 169
			public new abstract class Definition : PlayerController.Element.Definition
			{
				// Token: 0x0600067D RID: 1661 RVA: 0x000166E0 File Offset: 0x000148E0
				public Definition()
				{
					this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;
				}

				// Token: 0x17000238 RID: 568
				// (get) Token: 0x0600067E RID: 1662 RVA: 0x000166EF File Offset: 0x000148EF
				// (set) Token: 0x0600067F RID: 1663 RVA: 0x000166F7 File Offset: 0x000148F7
				public int actionId
				{
					get
					{
						return this.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
					}
					set
					{
						this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = value;
					}
				}

				// Token: 0x17000239 RID: 569
				// (get) Token: 0x06000680 RID: 1664 RVA: 0x00045F44 File Offset: 0x00044144
				// (set) Token: 0x06000681 RID: 1665 RVA: 0x00045F80 File Offset: 0x00044180
				public string actionName
				{
					get
					{
						if (!ReInput.isReady || this.WGaCwMFnzJIRwKFtVSKYoRxdFCic < 0)
						{
							return null;
						}
						InputAction action = ReInput.mapping.GetAction(this.WGaCwMFnzJIRwKFtVSKYoRxdFCic);
						if (action == null)
						{
							return null;
						}
						return action.name;
					}
					set
					{
						if (!ReInput.isReady)
						{
							Logger.LogError("You cannot set an Action Name because Rewired has not been intialized.");
							return;
						}
						InputAction action = ReInput.mapping.GetAction(value);
						if (action == null)
						{
							this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;
							return;
						}
						this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = action.id;
					}
				}

				// Token: 0x040003D8 RID: 984
				private int WGaCwMFnzJIRwKFtVSKYoRxdFCic;
			}
		}

		// Token: 0x020000AA RID: 170
		public sealed class MouseWheel : PlayerController.Axis2D
		{
			// Token: 0x06000682 RID: 1666 RVA: 0x00045FC4 File Offset: 0x000441C4
			internal MouseWheel(PlayerController A_1, PlayerController.MouseWheel.Definition A_2)
			{
				PlayerController.Element.Definition[] array;
				if (A_2 == null)
				{
					array = null;
				}
				else
				{
					PlayerController.Element.Definition[] array2 = new PlayerController.Element.Definition[2];
					array2[0] = ((A_2.xAxis != null) ? A_2.xAxis : new PlayerController.MouseWheelAxis.Definition());
					array = array2;
					array2[1] = ((A_2.yAxis != null) ? A_2.yAxis : new PlayerController.MouseWheelAxis.Definition());
				}
				base..ctor(A_1, A_2, array);
			}

			// Token: 0x1700023A RID: 570
			// (get) Token: 0x06000683 RID: 1667 RVA: 0x00016700 File Offset: 0x00014900
			public new PlayerController.MouseWheelAxis xAxis
			{
				get
				{
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.MouseWheelAxis>(0);
				}
			}

			// Token: 0x1700023B RID: 571
			// (get) Token: 0x06000684 RID: 1668 RVA: 0x00016709 File Offset: 0x00014909
			public new PlayerController.MouseWheelAxis yAxis
			{
				get
				{
					return base.enmNWzyNioDpVFmLDPlwnqEkqVIq<PlayerController.MouseWheelAxis>(1);
				}
			}

			// Token: 0x020000AB RID: 171
			public new class Definition : PlayerController.Axis2D.Definition
			{
				// Token: 0x1700023C RID: 572
				// (get) Token: 0x06000686 RID: 1670 RVA: 0x00016712 File Offset: 0x00014912
				// (set) Token: 0x06000687 RID: 1671 RVA: 0x00016465 File Offset: 0x00014665
				public new PlayerController.MouseWheelAxis.Definition xAxis
				{
					get
					{
						return base.xAxis as PlayerController.MouseWheelAxis.Definition;
					}
					set
					{
						base.xAxis = value;
					}
				}

				// Token: 0x1700023D RID: 573
				// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001671F File Offset: 0x0001491F
				// (set) Token: 0x06000689 RID: 1673 RVA: 0x0001647B File Offset: 0x0001467B
				public new PlayerController.MouseWheelAxis.Definition yAxis
				{
					get
					{
						return base.yAxis as PlayerController.MouseWheelAxis.Definition;
					}
					set
					{
						base.yAxis = value;
					}
				}

				// Token: 0x0600068A RID: 1674 RVA: 0x0001672C File Offset: 0x0001492C
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.MouseWheel(A_1, this);
				}
			}
		}

		// Token: 0x020000AC RID: 172
		public sealed class MouseWheelAxis : PlayerController.Axis
		{
			// Token: 0x0600068B RID: 1675 RVA: 0x00016735 File Offset: 0x00014935
			internal MouseWheelAxis(PlayerController A_1, PlayerController.MouseWheelAxis.Definition A_2)
				: base(A_1, A_2)
			{
				this.repeatRate = A_2.repeatRate;
			}

			// Token: 0x1700023E RID: 574
			// (get) Token: 0x0600068C RID: 1676 RVA: 0x00016756 File Offset: 0x00014956
			// (set) Token: 0x0600068D RID: 1677 RVA: 0x00016777 File Offset: 0x00014977
			public float repeatRate
			{
				get
				{
					if (this.RAfQaFcesubmqjidanXeiLoqfgS == 0f)
					{
						return 0f;
					}
					return 1f / this.RAfQaFcesubmqjidanXeiLoqfgS;
				}
				set
				{
					if (value < 0f)
					{
						value = 0f;
					}
					if (value == 0f)
					{
						this.RAfQaFcesubmqjidanXeiLoqfgS = 0f;
						return;
					}
					this.RAfQaFcesubmqjidanXeiLoqfgS = 1f / value;
				}
			}

			// Token: 0x1700023F RID: 575
			// (get) Token: 0x0600068E RID: 1678 RVA: 0x000167A9 File Offset: 0x000149A9
			public override float value
			{
				get
				{
					if (!base.rDBiBefYVboFSZZOCOAJNsQTjjDp)
					{
						return 0f;
					}
					return this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA;
				}
			}

			// Token: 0x0600068F RID: 1679 RVA: 0x000167BF File Offset: 0x000149BF
			internal override void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
			{
				base.mCOoPmlqmXBcfzoXPbliQNisdEYfA();
				if (!base.rDBiBefYVboFSZZOCOAJNsQTjjDp)
				{
					return;
				}
				this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA = this.txxoehRguuMMVVqxnRFWRZGEgcmD();
			}

			// Token: 0x06000690 RID: 1680 RVA: 0x000167DC File Offset: 0x000149DC
			protected override void EnabledStateChanged(bool state)
			{
				base.EnabledStateChanged(state);
				if (!state)
				{
					this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				}
			}

			// Token: 0x06000691 RID: 1681 RVA: 0x00046018 File Offset: 0x00044218
			private float txxoehRguuMMVVqxnRFWRZGEgcmD()
			{
				if (base.QoPzDigcAwRaeDvSAhRZwZAfJjYR == null)
				{
					return 0f;
				}
				float num = base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetAxis(base.actionId);
				AxisCoordinateMode axisCoordinateMode = base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetAxisCoordinateMode(base.actionId);
				if (axisCoordinateMode != AxisCoordinateMode.Absolute)
				{
					if (axisCoordinateMode != AxisCoordinateMode.Relative)
					{
					}
				}
				else
				{
					bool flag = false;
					if (base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetButtonDown(base.actionId))
					{
						flag = true;
						num = 1f;
					}
					else if (base.QoPzDigcAwRaeDvSAhRZwZAfJjYR.GetNegativeButtonDown(base.actionId))
					{
						flag = true;
						num = -1f;
					}
					if (!flag && ReInput.unscaledTime < this.rvdHodBAQSeNgqqgcnwPKpEcadzX + (double)this.RAfQaFcesubmqjidanXeiLoqfgS)
					{
						return 0f;
					}
					if (Mathf.Abs(num) <= 0.01f)
					{
						return 0f;
					}
					num = Mathf.Sign(num);
					num *= base.absoluteToRelativeSensitivity;
					this.rvdHodBAQSeNgqqgcnwPKpEcadzX = ReInput.unscaledTime;
				}
				return num;
			}

			// Token: 0x06000692 RID: 1682 RVA: 0x000167EE File Offset: 0x000149EE
			private void XAirnyQMgVEOfKycQSuOAyFtPbzG()
			{
				this.nXsMDDsANfEXZKDBxjHFKjvmTAlVA = 0f;
				this.rvdHodBAQSeNgqqgcnwPKpEcadzX = 0.0;
			}

			// Token: 0x040003D9 RID: 985
			[CustomObfuscation(rename = false)]
			internal const float defaultRepeatRate = 4f;

			// Token: 0x040003DA RID: 986
			[CustomObfuscation(rename = false)]
			internal new const AxisCoordinateMode defaultAxisCoordinateMode = AxisCoordinateMode.Relative;

			// Token: 0x040003DB RID: 987
			private const float tdNaPWGaGdeHncNrhVEIDWroTpQo = 0.01f;

			// Token: 0x040003DC RID: 988
			private float RAfQaFcesubmqjidanXeiLoqfgS = 0.25f;

			// Token: 0x040003DD RID: 989
			private double rvdHodBAQSeNgqqgcnwPKpEcadzX;

			// Token: 0x040003DE RID: 990
			private float nXsMDDsANfEXZKDBxjHFKjvmTAlVA;

			// Token: 0x020000AD RID: 173
			public new class Definition : PlayerController.Axis.Definition
			{
				// Token: 0x06000693 RID: 1683 RVA: 0x0001680A File Offset: 0x00014A0A
				public Definition()
				{
					this.coordinateMode = AxisCoordinateMode.Relative;
					this.repeatRate = 4f;
				}

				// Token: 0x06000694 RID: 1684 RVA: 0x00016824 File Offset: 0x00014A24
				internal override PlayerController.Element OfgDAziylQzWAmgEqmUxEOQQxpqf(PlayerController A_1)
				{
					return new PlayerController.MouseWheelAxis(A_1, this);
				}

				// Token: 0x040003DF RID: 991
				public float repeatRate;
			}
		}
	}
}
