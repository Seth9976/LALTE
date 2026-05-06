using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

// Token: 0x02000018 RID: 24
internal class kLQfphIbxIBSaSqoaiVCURcwkqlsA
{
	// Token: 0x06000161 RID: 353 RVA: 0x00038A94 File Offset: 0x00036C94
	public kLQfphIbxIBSaSqoaiVCURcwkqlsA(Type[] A_1, Type[] A_2)
	{
		if (A_1.Length != A_2.Length)
		{
			throw new Exception("Controller template types and controller template interface types array lengths do not match.");
		}
		this.AFQjcpQoWYsujVtRNHBfIKaEiaFZ = A_1;
		this.glrZkxJRyHdOYjKcpqeFnShDajXQ = A_2;
		this.UAsaDofooDAAoCGicQxqgfTDywPuA = this.AFQjcpQoWYsujVtRNHBfIKaEiaFZ.Length;
		this.dwxeRpbVhlnhntaziRLPwFYeqiYt = new AList<kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv>();
		for (int i = 0; i < this.UAsaDofooDAAoCGicQxqgfTDywPuA; i++)
		{
			this.dwxeRpbVhlnhntaziRLPwFYeqiYt.Add(new kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv(this.glrZkxJRyHdOYjKcpqeFnShDajXQ[i]));
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00038B0C File Offset: 0x00036D0C
	public void xFktdDKxyAvLPKkcFFjasedljYGB(Controller A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		int templateCount = A_1.templateCount;
		for (int i = 0; i < templateCount; i++)
		{
			IControllerTemplate controllerTemplate = A_1.Templates[i];
			if (controllerTemplate == null)
			{
				Logger.LogError("Template was null.");
			}
			else
			{
				Type type = this.BGmWZrpJgCHRsgdtJYmddzJXOmcV(controllerTemplate.GetType());
				if (type == null)
				{
					Logger.LogError("Interface type " + controllerTemplate.GetType().Name + " was not found.");
				}
				else
				{
					kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv werqkWvnMLAItjIiigGrcdNPkKLv = this.gQHKqIbeQcYoNkegUmGqvRMybQTm(type);
					if (werqkWvnMLAItjIiigGrcdNPkKLv != null)
					{
						werqkWvnMLAItjIiigGrcdNPkKLv.OOfzIWcAQLfUxDTsomjCKRPYGigF(controllerTemplate);
					}
				}
			}
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00038B94 File Offset: 0x00036D94
	public void OPMxMSwYLOJSYSrrSqsyllVdkTHr(Controller A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		int templateCount = A_1.templateCount;
		for (int i = 0; i < templateCount; i++)
		{
			IControllerTemplate controllerTemplate = A_1.Templates[i];
			if (controllerTemplate == null)
			{
				Logger.LogError("Template was null.");
			}
			else
			{
				Type type = this.BGmWZrpJgCHRsgdtJYmddzJXOmcV(controllerTemplate.GetType());
				if (type == null)
				{
					Logger.LogError("Interface type " + controllerTemplate.GetType().Name + " was not found.");
				}
				else
				{
					kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv werqkWvnMLAItjIiigGrcdNPkKLv = this.gQHKqIbeQcYoNkegUmGqvRMybQTm(type);
					if (werqkWvnMLAItjIiigGrcdNPkKLv != null)
					{
						werqkWvnMLAItjIiigGrcdNPkKLv.lnPqGQTqcqaULhQZyHHBRVbypAoW(controllerTemplate);
					}
				}
			}
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00038C1C File Offset: 0x00036E1C
	public IList<\u0001> xeaaMXRduwbNwHwykabZMzHxfShH<\u0001>() where \u0001 : IControllerTemplate
	{
		Type typeFromHandle = typeof(\u0001);
		for (int i = 0; i < this.dwxeRpbVhlnhntaziRLPwFYeqiYt._count; i++)
		{
			kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv werqkWvnMLAItjIiigGrcdNPkKLv = this.dwxeRpbVhlnhntaziRLPwFYeqiYt._items[i];
			if (werqkWvnMLAItjIiigGrcdNPkKLv.zFueuHJioSOfecYIjpSncEfZlVjs == typeFromHandle)
			{
				return werqkWvnMLAItjIiigGrcdNPkKLv.xeaaMXRduwbNwHwykabZMzHxfShH<\u0001>();
			}
		}
		string text = "";
		for (int j = 0; j < this.glrZkxJRyHdOYjKcpqeFnShDajXQ.Length; j++)
		{
			text += this.glrZkxJRyHdOYjKcpqeFnShDajXQ[j].Name;
			if (j != this.glrZkxJRyHdOYjKcpqeFnShDajXQ.Length - 1)
			{
				text += "\n";
			}
		}
		Logger.LogError("Invalid Controller Template type \"" + typeFromHandle.Name + "\". Only the following Controller Template interface types are allowed:\n" + text);
		return EmptyObjects<\u0001>.EmptyReadOnlyIListT;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00038CD4 File Offset: 0x00036ED4
	private kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv gQHKqIbeQcYoNkegUmGqvRMybQTm(Type A_1)
	{
		for (int i = 0; i < this.dwxeRpbVhlnhntaziRLPwFYeqiYt._count; i++)
		{
			if (A_1 == this.dwxeRpbVhlnhntaziRLPwFYeqiYt._items[i].zFueuHJioSOfecYIjpSncEfZlVjs)
			{
				return this.dwxeRpbVhlnhntaziRLPwFYeqiYt._items[i];
			}
		}
		return null;
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00038D1C File Offset: 0x00036F1C
	private Type BGmWZrpJgCHRsgdtJYmddzJXOmcV(Type A_1)
	{
		for (int i = 0; i < this.UAsaDofooDAAoCGicQxqgfTDywPuA; i++)
		{
			if (this.AFQjcpQoWYsujVtRNHBfIKaEiaFZ[i] == A_1)
			{
				return this.glrZkxJRyHdOYjKcpqeFnShDajXQ[i];
			}
		}
		return null;
	}

	// Token: 0x0400008A RID: 138
	private readonly AList<kLQfphIbxIBSaSqoaiVCURcwkqlsA.werqkWvnMLAItjIiigGrcdNPkKLv> dwxeRpbVhlnhntaziRLPwFYeqiYt;

	// Token: 0x0400008B RID: 139
	private readonly Type[] AFQjcpQoWYsujVtRNHBfIKaEiaFZ;

	// Token: 0x0400008C RID: 140
	private readonly Type[] glrZkxJRyHdOYjKcpqeFnShDajXQ;

	// Token: 0x0400008D RID: 141
	private readonly int UAsaDofooDAAoCGicQxqgfTDywPuA;

	// Token: 0x02000019 RID: 25
	private class werqkWvnMLAItjIiigGrcdNPkKLv
	{
		// Token: 0x06000167 RID: 359 RVA: 0x0001226B File Offset: 0x0001046B
		public werqkWvnMLAItjIiigGrcdNPkKLv(Type A_1)
		{
			this.zFueuHJioSOfecYIjpSncEfZlVjs = A_1;
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi = new AList<IControllerTemplate>();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00012285 File Offset: 0x00010485
		public IList<\u0001> xeaaMXRduwbNwHwykabZMzHxfShH<\u0001>() where \u0001 : IControllerTemplate
		{
			if (this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS == null)
			{
				this.gsIbHzmOruFrtkqoxfeqHUdmOMCZA<\u0001>();
			}
			return this.pSwCYeSNFQiAsnSbtThAFpmJERpx as IList<\u0001>;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000122A0 File Offset: 0x000104A0
		public void OOfzIWcAQLfUxDTsomjCKRPYGigF(IControllerTemplate A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi.Add(A_1);
			if (this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS != null)
			{
				this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS.Add(A_1);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000122C8 File Offset: 0x000104C8
		public void lnPqGQTqcqaULhQZyHHBRVbypAoW(IControllerTemplate A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.uliEJrhGmJOuMTHkekiPVAxpQQpi.Remove(A_1);
			if (this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS != null)
			{
				this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS.Remove(A_1);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00038D50 File Offset: 0x00036F50
		private void gsIbHzmOruFrtkqoxfeqHUdmOMCZA<\u0001>() where \u0001 : IControllerTemplate
		{
			this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS = new AList<\u0001>();
			this.pSwCYeSNFQiAsnSbtThAFpmJERpx = new ReadOnlyCollection<\u0001>((AList<\u0001>)this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS);
			for (int i = 0; i < this.uliEJrhGmJOuMTHkekiPVAxpQQpi._count; i++)
			{
				this.ELgVvbTFbyvxBfgxaNtCdFnVLrbS.Add(this.uliEJrhGmJOuMTHkekiPVAxpQQpi._items[i]);
			}
		}

		// Token: 0x0400008E RID: 142
		private readonly AList<IControllerTemplate> uliEJrhGmJOuMTHkekiPVAxpQQpi;

		// Token: 0x0400008F RID: 143
		private IList ELgVvbTFbyvxBfgxaNtCdFnVLrbS;

		// Token: 0x04000090 RID: 144
		private IList pSwCYeSNFQiAsnSbtThAFpmJERpx;

		// Token: 0x04000091 RID: 145
		public readonly Type zFueuHJioSOfecYIjpSncEfZlVjs;
	}
}
