using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired;
using Rewired.Data;

// Token: 0x02000104 RID: 260
internal class CpKwoXBKnpRrpulFVawerszWEyfEA
{
	// Token: 0x06000941 RID: 2369 RVA: 0x0001880E File Offset: 0x00016A0E
	public CpKwoXBKnpRrpulFVawerszWEyfEA(ConfigVars A_1)
	{
		this.kBIVBAnptZIPqZxdFccWYxPmgbeY = A_1;
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06000942 RID: 2370 RVA: 0x0001881D File Offset: 0x00016A1D
	public int ZbacbiJJOBjPXALlLmOiZCMZjPxC
	{
		get
		{
			return this.fOJDSsOgolpjEmqvuWphDisTdLEp;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06000943 RID: 2371 RVA: 0x00018825 File Offset: 0x00016A25
	public int gMpGKmqwDuTDsKbEQWKSOtEFVBk
	{
		get
		{
			return this.fJTwcGIPrWgqLhqfAzAFJWLJSEGmA;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06000944 RID: 2372 RVA: 0x0001882D File Offset: 0x00016A2D
	public Player[] AtAUGWstXfsGNuWkiTxEUHtLbZzm
	{
		get
		{
			return this.GMyCdDyPlabLrsLxBcceOXZwCxObA;
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06000945 RID: 2373 RVA: 0x00018835 File Offset: 0x00016A35
	public Player[] WFyVDctbLoKUpSGbjPjNqYjHYdsE
	{
		get
		{
			return this.VKMBxPSkWnWUTMWVQlocgDXIPLII;
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06000946 RID: 2374 RVA: 0x0001883D File Offset: 0x00016A3D
	public IList<Player> RxhRYJGYqAxMcgdwGoNdKfPCrZLL
	{
		get
		{
			return this.WyvfNdIiOJefddpCGlnVZnvirLDT;
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06000947 RID: 2375 RVA: 0x00018845 File Offset: 0x00016A45
	public IList<Player> TRvUaLrMncncNICwNGjxXhhpJuuS
	{
		get
		{
			return this.LrvCHIDSuDXTdrEyYKKUxAWAitBkA;
		}
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x0004F3C8 File Offset: 0x0004D5C8
	public void ghcFXaeluEzFoqotslqiBdlfTausB()
	{
		if (this.gndUKWRWorcSDOnRbQywHuwZeDut)
		{
			return;
		}
		this.fJTwcGIPrWgqLhqfAzAFJWLJSEGmA = ReInput.UserData.playerCount;
		this.fOJDSsOgolpjEmqvuWphDisTdLEp = this.fJTwcGIPrWgqLhqfAzAFJWLJSEGmA - 1;
		this.VKMBxPSkWnWUTMWVQlocgDXIPLII = new Player[this.fOJDSsOgolpjEmqvuWphDisTdLEp];
		this.GMyCdDyPlabLrsLxBcceOXZwCxObA = new Player[this.fJTwcGIPrWgqLhqfAzAFJWLJSEGmA];
		IList<Player_Editor> list = ReInput.UserData.TRvUaLrMncncNICwNGjxXhhpJuuS;
		if (list == null)
		{
			throw new ArgumentNullException("Players cannot be null!");
		}
		for (int i = 0; i < list.Count; i++)
		{
			Player_Editor player_Editor = list[i];
			bbMuRPYWjKCvjepVeNbEOzLQMFvp bbMuRPYWjKCvjepVeNbEOzLQMFvp = player_Editor.kbojyeETnnbbUABnnhvXGWjZRhAE();
			ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA nOtansuTQNETpiIAFLyWZtWaFGBxA = player_Editor.controllerMapLayoutManagerSettings.zAwAtaSXJDjPOBiUoKggHhsGIkXDb();
			ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp lrBwLqLFedzNwAsPkFqzHmQVXoDp = player_Editor.controllerMapEnablerSettings.zAwAtaSXJDjPOBiUoKggHhsGIkXDb();
			Player player;
			if (i == 0)
			{
				player = new Player(true, 9999999, player_Editor.name, player_Editor.descriptiveName, bbMuRPYWjKCvjepVeNbEOzLQMFvp, nOtansuTQNETpiIAFLyWZtWaFGBxA, lrBwLqLFedzNwAsPkFqzHmQVXoDp);
				this.oEkowILveFBarSwNmtLYRDtolOaL = player;
			}
			else
			{
				player = new Player(false, i - 1, player_Editor.name, player_Editor.descriptiveName, bbMuRPYWjKCvjepVeNbEOzLQMFvp, nOtansuTQNETpiIAFLyWZtWaFGBxA, lrBwLqLFedzNwAsPkFqzHmQVXoDp);
				this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i - 1] = player;
			}
			this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i] = player;
			player.isPlaying = player_Editor.startPlaying;
			player.controllers.hasMouse = player_Editor.assignMouseOnStart;
			player.controllers.hasKeyboard = player_Editor.assignKeyboardOnStart;
			player.controllers.excludeFromControllerAutoAssignment = player_Editor.excludeFromControllerAutoAssignment;
			player.controllers.maps.bfMfwblMfcfDvQBKOOdcZkuaqlKe(true);
			player.controllers.maps.gMDWusaDaqGplKwNQlBkgITONMfyA(true);
		}
		this.LrvCHIDSuDXTdrEyYKKUxAWAitBkA = new ReadOnlyCollection<Player>(this.VKMBxPSkWnWUTMWVQlocgDXIPLII);
		this.WyvfNdIiOJefddpCGlnVZnvirLDT = new ReadOnlyCollection<Player>(this.GMyCdDyPlabLrsLxBcceOXZwCxObA);
		this.gndUKWRWorcSDOnRbQywHuwZeDut = true;
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x0004F564 File Offset: 0x0004D764
	public void NTofOPfSgUFdOmnfjxYpZkQjtlVp(Joystick A_1)
	{
		if (ReInput.controllerAssigner != null && ReInput.controllerAssigner.CanHandleAssignment(ControllerType.Joystick, A_1))
		{
			ReInput.controllerAssigner.AssignController(ControllerType.Joystick, A_1);
			return;
		}
		if (this.kBIVBAnptZIPqZxdFccWYxPmgbeY.reassignJoystickToPreviousOwnerOnReconnect && this.DhSJCdnCTNrWAjmoJEhbCZOnwzbE(A_1))
		{
			return;
		}
		this.VOQSMoEpEKBQOgpBemxJqRIeOoxzA(A_1);
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0001884D File Offset: 0x00016A4D
	public void kVqTqrVboWFNoBZqpCAGRzZLtATLA(Joystick A_1)
	{
		if (this.kBIVBAnptZIPqZxdFccWYxPmgbeY.autoAssignJoysticks)
		{
			this.NTofOPfSgUFdOmnfjxYpZkQjtlVp(A_1);
		}
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x0004F5B4 File Offset: 0x0004D7B4
	public void hWlnJXgYXgABtfjYhmRTIimhuQwE(ControllerType A_1, int A_2)
	{
		for (int i = 0; i < this.fJTwcGIPrWgqLhqfAzAFJWLJSEGmA; i++)
		{
			this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i].controllers.RemoveController(A_1, A_2);
		}
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x0004F5E8 File Offset: 0x0004D7E8
	public Player rdwEyZeVoKvhVdTZCGBTblnkIBfJc(int A_1)
	{
		if (A_1 != 9999999 && (A_1 < 0 || A_1 >= this.fOJDSsOgolpjEmqvuWphDisTdLEp))
		{
			Logger.LogError("Player id " + A_1.ToString() + " does not exist!");
			return null;
		}
		if (A_1 == 9999999)
		{
			return this.oEkowILveFBarSwNmtLYRDtolOaL;
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			if (this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].id == A_1)
			{
				return this.VKMBxPSkWnWUTMWVQlocgDXIPLII[A_1];
			}
		}
		return null;
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x0004F664 File Offset: 0x0004D864
	public Player rdwEyZeVoKvhVdTZCGBTblnkIBfJc(string A_1)
	{
		if (A_1 != null && !(A_1 == string.Empty))
		{
			if (this.oEkowILveFBarSwNmtLYRDtolOaL.name.Equals(A_1, 5))
			{
				return this.oEkowILveFBarSwNmtLYRDtolOaL;
			}
			for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
			{
				if (this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].name.Equals(A_1, 5))
				{
					return this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i];
				}
			}
		}
		Logger.LogError("Player \"" + A_1 + "\" does not exist!");
		return null;
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x00018863 File Offset: 0x00016A63
	public Player eyprSwbnyMpwhnDTrJvaSChKfteiA()
	{
		return this.oEkowILveFBarSwNmtLYRDtolOaL;
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x0004F6E4 File Offset: 0x0004D8E4
	public int MTEFchGIEESgCkHCOaclEiyhXHOZB(string A_1)
	{
		if (A_1 == null || A_1 == string.Empty)
		{
			return -1;
		}
		if (this.oEkowILveFBarSwNmtLYRDtolOaL.name.Equals(A_1, 5))
		{
			return 9999999;
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			if (this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].name.Equals(A_1, 5))
			{
				return this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].id;
			}
		}
		return -1;
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x0001886B File Offset: 0x00016A6B
	public bool sgvfTxyTLtEaqxALoNbWhjWEbMxeA(int A_1)
	{
		return A_1 == 9999999 || (A_1 >= 0 && A_1 < this.fOJDSsOgolpjEmqvuWphDisTdLEp);
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x0004F754 File Offset: 0x0004D954
	public Player[] JdNASfeXCaIyJCkRCwQhlzqqVcSHA(bool A_1)
	{
		int num = this.fOJDSsOgolpjEmqvuWphDisTdLEp;
		if (A_1)
		{
			num++;
		}
		Player[] array = new Player[num];
		int num2 = 0;
		if (A_1)
		{
			array[0] = this.oEkowILveFBarSwNmtLYRDtolOaL;
			num2 = 1;
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			array[num2 + i] = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i];
		}
		return array;
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x0004F7A8 File Offset: 0x0004D9A8
	public string[] JPzCyprbTBdEVflWGYMdrJhLWNvAA(bool A_1)
	{
		int num = this.fOJDSsOgolpjEmqvuWphDisTdLEp;
		if (A_1)
		{
			num++;
		}
		string[] array = new string[num];
		int num2 = 0;
		if (A_1)
		{
			array[0] = this.oEkowILveFBarSwNmtLYRDtolOaL.name;
			num2 = 1;
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			array[num2 + i] = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].name;
		}
		return array;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x0004F804 File Offset: 0x0004DA04
	public string[] BxyBvMFRFgUpKmEminXEBnfcEZCUA(bool A_1)
	{
		int num = this.fOJDSsOgolpjEmqvuWphDisTdLEp;
		if (A_1)
		{
			num++;
		}
		string[] array = new string[num];
		int num2 = 0;
		if (A_1)
		{
			array[0] = this.oEkowILveFBarSwNmtLYRDtolOaL.descriptiveName;
			num2 = 1;
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			array[num2 + i] = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].descriptiveName;
		}
		return array;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x0004F860 File Offset: 0x0004DA60
	public int[] XLxqrVhGwvDKwwgjfhiBnAYZeZoFA(bool A_1)
	{
		int num = this.fOJDSsOgolpjEmqvuWphDisTdLEp;
		if (A_1)
		{
			num++;
		}
		int[] array = new int[num];
		int num2 = 0;
		if (A_1)
		{
			array[0] = this.oEkowILveFBarSwNmtLYRDtolOaL.id;
			num2 = 1;
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			array[num2 + i] = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].id;
		}
		return array;
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x00018885 File Offset: 0x00016A85
	public bool OOOhRGPcnIiOLztltBKfjBOaiQIdA(Controller A_1)
	{
		return A_1 != null && this.GMyCdDyPlabLrsLxBcceOXZwCxObA != null && this.OOOhRGPcnIiOLztltBKfjBOaiQIdA(A_1.type, A_1.id);
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0004F8BC File Offset: 0x0004DABC
	public bool OOOhRGPcnIiOLztltBKfjBOaiQIdA(ControllerType A_1, int A_2)
	{
		if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA == null)
		{
			return false;
		}
		for (int i = 0; i < this.GMyCdDyPlabLrsLxBcceOXZwCxObA.Length; i++)
		{
			if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i].controllers.ContainsController(A_1, A_2))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x0004F900 File Offset: 0x0004DB00
	public bool dOJdutgWwamzGOFARmwXpVuVZruH(ControllerType A_1, int A_2, int A_3)
	{
		Player player = this.rdwEyZeVoKvhVdTZCGBTblnkIBfJc(A_3);
		return player != null && player.controllers.ContainsController(A_1, A_2);
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x0004F928 File Offset: 0x0004DB28
	public void EkTLtRgLxrCJJOoVTpEzhcKJJWaS(Controller A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_2)
		{
			this.oEkowILveFBarSwNmtLYRDtolOaL.controllers.RemoveController(A_1);
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].controllers.RemoveController(A_1);
		}
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x0004F974 File Offset: 0x0004DB74
	public void EkTLtRgLxrCJJOoVTpEzhcKJJWaS(ControllerType A_1, int A_2, bool A_3)
	{
		Controller controller = ReInput.controllers.GetController(A_1, A_2);
		if (controller == null)
		{
			return;
		}
		this.EkTLtRgLxrCJJOoVTpEzhcKJJWaS(controller, A_3);
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x0004F99C File Offset: 0x0004DB9C
	public bool uymMAXwvxcBDBcMmDgoVMJMIeZvC(Joystick A_1)
	{
		if (A_1 == null || this.GMyCdDyPlabLrsLxBcceOXZwCxObA == null)
		{
			return false;
		}
		for (int i = 0; i < this.GMyCdDyPlabLrsLxBcceOXZwCxObA.Length; i++)
		{
			if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i].controllers.ContainsController(A_1))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0004F9E4 File Offset: 0x0004DBE4
	public bool uymMAXwvxcBDBcMmDgoVMJMIeZvC(int A_1)
	{
		if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA == null)
		{
			return false;
		}
		for (int i = 0; i < this.GMyCdDyPlabLrsLxBcceOXZwCxObA.Length; i++)
		{
			if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i].controllers.ContainsController(ControllerType.Joystick, A_1))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x0004FA28 File Offset: 0x0004DC28
	public bool GxLgamLdopAMIeLokDokyyvXkUrZ(int A_1, int A_2)
	{
		Player player = this.rdwEyZeVoKvhVdTZCGBTblnkIBfJc(A_2);
		return player != null && player.controllers.ContainsController(ControllerType.Joystick, A_1);
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x0004FA50 File Offset: 0x0004DC50
	public void IqXnJhWGrChRjmIBlIZZMtgfzmYQ(Joystick A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_2)
		{
			this.oEkowILveFBarSwNmtLYRDtolOaL.controllers.BtjfavjwnYkWdEtcQwJmQcxaozGN(A_1);
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].controllers.BtjfavjwnYkWdEtcQwJmQcxaozGN(A_1);
		}
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x0004FA9C File Offset: 0x0004DC9C
	public void IqXnJhWGrChRjmIBlIZZMtgfzmYQ(int A_1, bool A_2)
	{
		Joystick joystick = ReInput.controllers.GetJoystick(A_1);
		if (joystick == null)
		{
			return;
		}
		this.IqXnJhWGrChRjmIBlIZZMtgfzmYQ(joystick, A_2);
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x0004F99C File Offset: 0x0004DB9C
	public bool jNIdsozpuEGmBpastIgiBRcomJbm(CustomController A_1)
	{
		if (A_1 == null || this.GMyCdDyPlabLrsLxBcceOXZwCxObA == null)
		{
			return false;
		}
		for (int i = 0; i < this.GMyCdDyPlabLrsLxBcceOXZwCxObA.Length; i++)
		{
			if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i].controllers.ContainsController(A_1))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x0004FAC4 File Offset: 0x0004DCC4
	public bool jNIdsozpuEGmBpastIgiBRcomJbm(int A_1)
	{
		if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA == null)
		{
			return false;
		}
		for (int i = 0; i < this.GMyCdDyPlabLrsLxBcceOXZwCxObA.Length; i++)
		{
			if (this.GMyCdDyPlabLrsLxBcceOXZwCxObA[i].controllers.ContainsController(ControllerType.Custom, A_1))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x0004FB08 File Offset: 0x0004DD08
	public bool ajyuqIAWOOvqPwAUhmGdPuvfErWW(int A_1, int A_2)
	{
		Player player = this.rdwEyZeVoKvhVdTZCGBTblnkIBfJc(A_2);
		return player != null && player.controllers.ContainsController(ControllerType.Custom, A_1);
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x0004FB30 File Offset: 0x0004DD30
	public void PKGMROJCFIMnvFrUMhZqSbNfezWs(CustomController A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_2)
		{
			this.oEkowILveFBarSwNmtLYRDtolOaL.controllers.zgUCnjxSJFTGmPWWGrCwitvxtgad(A_1);
		}
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i].controllers.zgUCnjxSJFTGmPWWGrCwitvxtgad(A_1);
		}
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x0004FB7C File Offset: 0x0004DD7C
	public void PKGMROJCFIMnvFrUMhZqSbNfezWs(int A_1, bool A_2)
	{
		CustomController customController = ReInput.controllers.GetCustomController(A_1);
		if (customController == null)
		{
			return;
		}
		this.PKGMROJCFIMnvFrUMhZqSbNfezWs(customController, A_2);
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x0004FBA4 File Offset: 0x0004DDA4
	private bool DhSJCdnCTNrWAjmoJEhbCZOnwzbE(Joystick A_1)
	{
		if (this.kBIVBAnptZIPqZxdFccWYxPmgbeY.distributeJoysticksEvenly)
		{
			int num = this.fmuyffcjITlslGqNzQeCuzKfBIPl();
			if (num < 0)
			{
				return false;
			}
			int num2 = this.hZeEVLFfsVTOKQeGWecQGRfeUxYo(A_1.id);
			if (num2 < 0)
			{
				return false;
			}
			Player player = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[num];
			Player player2 = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[num2];
			if (num2 >= 0 && player2.controllers.joystickCount <= player.controllers.joystickCount)
			{
				this.VKMBxPSkWnWUTMWVQlocgDXIPLII[num2].controllers.fnEpSvDpKrBfshGjfmavVeTzJKAt(A_1, true);
				return true;
			}
			return false;
		}
		else
		{
			int num3 = this.hZeEVLFfsVTOKQeGWecQGRfeUxYo(A_1.id);
			if (num3 < 0)
			{
				return false;
			}
			this.VKMBxPSkWnWUTMWVQlocgDXIPLII[num3].controllers.fnEpSvDpKrBfshGjfmavVeTzJKAt(A_1, true);
			return true;
		}
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0004FC50 File Offset: 0x0004DE50
	private bool VOQSMoEpEKBQOgpBemxJqRIeOoxzA(Joystick A_1)
	{
		if (this.kBIVBAnptZIPqZxdFccWYxPmgbeY.distributeJoysticksEvenly)
		{
			int num = this.fmuyffcjITlslGqNzQeCuzKfBIPl();
			if (num >= 0)
			{
				this.VKMBxPSkWnWUTMWVQlocgDXIPLII[num].controllers.fnEpSvDpKrBfshGjfmavVeTzJKAt(A_1, true);
				return true;
			}
		}
		else
		{
			for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
			{
				Player player = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i];
				if (!player.controllers.excludeFromControllerAutoAssignment && (!this.kBIVBAnptZIPqZxdFccWYxPmgbeY.assignJoysticksToPlayingPlayersOnly || player.isPlaying) && player.controllers.joystickCount < this.kBIVBAnptZIPqZxdFccWYxPmgbeY.maxJoysticksPerPlayer)
				{
					player.controllers.fnEpSvDpKrBfshGjfmavVeTzJKAt(A_1, true);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x0004FCF0 File Offset: 0x0004DEF0
	private int fmuyffcjITlslGqNzQeCuzKfBIPl()
	{
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			Player player = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i];
			if (!player.controllers.excludeFromControllerAutoAssignment && (!this.kBIVBAnptZIPqZxdFccWYxPmgbeY.assignJoysticksToPlayingPlayersOnly || player.isPlaying))
			{
				int joystickCount = player.controllers.joystickCount;
				if (joystickCount < this.kBIVBAnptZIPqZxdFccWYxPmgbeY.maxJoysticksPerPlayer && (num == -1 || joystickCount < num2))
				{
					num = i;
					num2 = joystickCount;
				}
			}
		}
		return num;
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0004FD68 File Offset: 0x0004DF68
	public int hZeEVLFfsVTOKQeGWecQGRfeUxYo(int A_1)
	{
		int num = -1;
		double num2 = 0.0;
		for (int i = 0; i < this.fOJDSsOgolpjEmqvuWphDisTdLEp; i++)
		{
			Player player = this.VKMBxPSkWnWUTMWVQlocgDXIPLII[i];
			if (!player.controllers.excludeFromControllerAutoAssignment && (!this.kBIVBAnptZIPqZxdFccWYxPmgbeY.assignJoysticksToPlayingPlayersOnly || player.isPlaying) && player.controllers.joystickCount < this.kBIVBAnptZIPqZxdFccWYxPmgbeY.maxJoysticksPerPlayer)
			{
				double num3 = player.controllers.vbFgOtuwGHIwPBYTscXHquvtgEvtA(A_1);
				if (num3 >= 0.0 && (num < 0 || num3 > num2))
				{
					num2 = num3;
					num = i;
				}
			}
		}
		return num;
	}

	// Token: 0x040006F5 RID: 1781
	private int fOJDSsOgolpjEmqvuWphDisTdLEp;

	// Token: 0x040006F6 RID: 1782
	private int fJTwcGIPrWgqLhqfAzAFJWLJSEGmA;

	// Token: 0x040006F7 RID: 1783
	private Player oEkowILveFBarSwNmtLYRDtolOaL;

	// Token: 0x040006F8 RID: 1784
	private Player[] GMyCdDyPlabLrsLxBcceOXZwCxObA;

	// Token: 0x040006F9 RID: 1785
	private Player[] VKMBxPSkWnWUTMWVQlocgDXIPLII;

	// Token: 0x040006FA RID: 1786
	private IList<Player> LrvCHIDSuDXTdrEyYKKUxAWAitBkA;

	// Token: 0x040006FB RID: 1787
	private IList<Player> WyvfNdIiOJefddpCGlnVZnvirLDT;

	// Token: 0x040006FC RID: 1788
	private ConfigVars kBIVBAnptZIPqZxdFccWYxPmgbeY;

	// Token: 0x040006FD RID: 1789
	private bool gndUKWRWorcSDOnRbQywHuwZeDut;
}
