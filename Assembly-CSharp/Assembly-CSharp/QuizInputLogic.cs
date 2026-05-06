using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[DisallowMultipleComponent]
public class QuizInputLogic : MonoBehaviour
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0004F086 File Offset: 0x0004D286
	public static QuizInputLogic Instance
	{
		get
		{
			return QuizInputLogic.l_hInstance;
		}
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x06000B07 RID: 2823 RVA: 0x0004F08D File Offset: 0x0004D28D
	public static bool IsInitiated
	{
		get
		{
			return QuizInputLogic.l_hInstance != null;
		}
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x0004F09A File Offset: 0x0004D29A
	private void OnEnterRedCorridor(RoomParent hRoom)
	{
		this.m_bIsInRedCorridor = true;
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x0004F0A4 File Offset: 0x0004D2A4
	private void OnLeaveRedCorridor(RoomParent hRoom)
	{
		this.m_bIsInRedCorridor = false;
		int i = 0;
		int count = this.m_hQuizKeeperPool.Count;
		while (i < count)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hKeeper != null)
			{
				quizKeeperPoolInstance.OnDeactivate();
			}
			i++;
		}
	}

	// Token: 0x06000B0A RID: 2826 RVA: 0x0004F0EC File Offset: 0x0004D2EC
	public void Init()
	{
		if (QuizInputLogic.l_hInstance != null)
		{
			return;
		}
		RoomParent componentInParent_IncludeSelf = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent_IncludeSelf<RoomParent>(base.transform);
		if (componentInParent_IncludeSelf != null)
		{
			RoomParent roomParent = componentInParent_IncludeSelf;
			roomParent.OnEnterRoomCallback = (RoomParent.EnterRoomCallback)Delegate.Combine(roomParent.OnEnterRoomCallback, new RoomParent.EnterRoomCallback(this.OnEnterRedCorridor));
			RoomParent roomParent2 = componentInParent_IncludeSelf;
			roomParent2.OnLeaveRoomCallback = (RoomParent.LeaveRoomCallback)Delegate.Combine(roomParent2.OnLeaveRoomCallback, new RoomParent.LeaveRoomCallback(this.OnLeaveRedCorridor));
		}
		QuizInputLogic.l_hInstance = this;
		GameObject gameObject = base.gameObject;
		this.m_hKeeperInactiveParent = gameObject.transform.parent;
		for (int i = 0; i < 5; i++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, this.m_hKeeperInactiveParent);
			gameObject2.name = string.Format("QuizKeeperInstance0{0}", i + 1);
			gameObject2.transform.localPosition = QuizInputLogic.KeeperInactivePos;
			gameObject2.transform.localRotation = Quaternion.identity;
			global::UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<NodeInteractFlagResponder>());
			global::UnityEngine.Object.DestroyImmediate(gameObject2.GetComponent<QuizInputLogic>());
			Interact component = gameObject2.GetComponent<Interact>();
			component.SetIncludeInSaveGame(false);
			Interact interact = component;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact2 = component;
			interact2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = new QuizInputLogic.QuizKeeperPoolInstance(gameObject2.transform, component);
			quizKeeperPoolInstance.Init();
			this.m_hQuizKeeperPool.Add(quizKeeperPoolInstance);
		}
		for (int j = 0; j < this.quizKeepers.Count; j++)
		{
			QuizInputLogic.QuizKeeper quizKeeper = this.quizKeepers[j];
			if (!(quizKeeper.gateKeeper == null))
			{
				NodeInteractFlagResponder nodeInteractFlagResponder;
				if (quizKeeper.gateKeeper.TryGetComponent<NodeInteractFlagResponder>(out nodeInteractFlagResponder))
				{
					quizKeeper.solvedFlag = nodeInteractFlagResponder.flag;
				}
				quizKeeper.keeperTransform = quizKeeper.gateKeeper.transform;
				quizKeeper.m_vWorldTransform = quizKeeper.keeperTransform.position;
				quizKeeper.keeperTransform.GetLocalPositionAndRotation(out quizKeeper.m_vLocalPosition, out quizKeeper.m_qLocalRotation);
				quizKeeper.m_sQuizKeeperNameTag = string.Format("[QUIZ_KEEPER_{0}]", (j + 1).ToString("d02"));
				this.m_hQuestionTags.Add(string.Format("[QUIZ_QUESTION_{0}]", (j + 1).ToString("d02")));
				this.m_hKeeperNameTags.Add(quizKeeper.m_sQuizKeeperNameTag);
				for (int k = 0; k < quizKeeper.possibleQuestions.Count; k++)
				{
					QuizInputLogic.QuizKeeper.QandA qandA = quizKeeper.possibleQuestions[k];
					qandA.possibleAnswers.Clear();
					qandA.possibleAnswers.AddRange(qandA.answer.Split(new char[] { ',' }));
				}
			}
		}
		if (this.failedInteract != null)
		{
			Interact interact3 = this.failedInteract;
			interact3.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact3.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact4 = this.failedInteract;
			interact4.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact4.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
		if (this.solvedInteract != null)
		{
			Interact interact5 = this.solvedInteract;
			interact5.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact5.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact6 = this.solvedInteract;
			interact6.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact6.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		}
		global::UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Interact>());
		global::UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<BoxCollider>());
		for (int l = gameObject.transform.childCount - 1; l >= 0; l--)
		{
			global::UnityEngine.Object.DestroyImmediate(gameObject.transform.GetChild(l).gameObject);
		}
		if (this.quizKeepers.Count > 0)
		{
			QuizInputLogic.QuizKeeperPoolInstance poolInstance = this.GetPoolInstance();
			if (poolInstance != null)
			{
				poolInstance.OnActivate(this.quizKeepers[0]);
				this.QuizPool_RotateQuizKeepers();
				poolInstance.OnDeactivate();
			}
		}
	}

	// Token: 0x06000B0B RID: 2827 RVA: 0x0004F4ED File Offset: 0x0004D6ED
	public void OnDestroy()
	{
		if (QuizInputLogic.l_hInstance == this)
		{
			QuizInputLogic.l_hInstance = null;
		}
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x0004F504 File Offset: 0x0004D704
	public void RandomizeSolution()
	{
		for (int i = 0; i < this.quizKeepers.Count; i++)
		{
			QuizInputLogic.QuizKeeper quizKeeper = this.quizKeepers[i];
			quizKeeper.randomIndex = global::UnityEngine.Random.Range(0, quizKeeper.possibleQuestions.Count);
		}
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0004F54C File Offset: 0x0004D74C
	public void OnReset()
	{
		this.m_bSolutionAttemptPending = false;
		for (int i = 0; i < this.m_hQuizKeeperPool.Count; i++)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hKeeper != null)
			{
				quizKeeperPoolInstance.OnDeactivate();
			}
		}
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0004F594 File Offset: 0x0004D794
	public bool CheckTextTag(char cFirstTagCharacter, string sText, int nStringIndex, ref string sTagOut)
	{
		if (cFirstTagCharacter == 'Q')
		{
			int length = sText.Length;
			if (nStringIndex + 6 >= length)
			{
				return false;
			}
			char c = sText[nStringIndex + 6];
			if (c == 'Q')
			{
				for (int i = 0; i < this.m_hQuestionTags.Count; i++)
				{
					if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, this.m_hQuestionTags[i], ref sTagOut))
					{
						return true;
					}
				}
			}
			if (c == 'K')
			{
				for (int j = 0; j < this.m_hKeeperNameTags.Count; j++)
				{
					if (InteractHandler.CheckTextTag(cFirstTagCharacter, sText, nStringIndex, this.m_hKeeperNameTags[j], ref sTagOut))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0004F630 File Offset: 0x0004D830
	public bool ResolveTag(string sTag, ref string sText)
	{
		int num = this.m_hQuestionTags.IndexOf(sTag);
		if (num != -1)
		{
			sText = this.quizKeepers[num].GetText();
			return true;
		}
		int num2 = this.m_hKeeperNameTags.IndexOf(sTag);
		if (num2 != -1)
		{
			sText = this.quizKeepers[num2].GetName();
			return true;
		}
		return false;
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x0004F68C File Offset: 0x0004D88C
	private void OnInteractBegin(Interact hInteract)
	{
		for (int i = 0; i < this.m_hQuizKeeperPool.Count; i++)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hLorenzoPoser != null)
			{
				bool flag = quizKeeperPoolInstance.m_hQuizInteract == hInteract;
				quizKeeperPoolInstance.m_hLorenzoPoser.visualMode = (flag ? CharacterVisualMode.Mode.Normal : CharacterVisualMode.Mode.Hide);
			}
		}
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x0004F6EC File Offset: 0x0004D8EC
	private void OnInteractComplete(Interact hInteract)
	{
		if (!this.m_bSolutionAttemptPending || hInteract == this.failedInteract || hInteract == this.solvedInteract)
		{
			this.m_bSolutionAttemptPending = false;
			for (int i = 0; i < this.m_hQuizKeeperPool.Count; i++)
			{
				QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
				if (quizKeeperPoolInstance.m_hLorenzoPoser != null)
				{
					quizKeeperPoolInstance.m_hLorenzoPoser.visualMode = CharacterVisualMode.Mode.Normal;
				}
			}
		}
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x0004F761 File Offset: 0x0004D961
	public string GetQuestionTotalString()
	{
		return string.Format("{0:00}", this.quizKeepers.Count + 1);
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x0004F780 File Offset: 0x0004D980
	public string GetQuestionCompletedString()
	{
		int num = (this.minotaurSolvedInteract.HasBeenShown() ? 1 : 0);
		for (int i = 0; i < this.quizKeepers.Count; i++)
		{
			if (InteractHandler.Instance.HasFlag(this.quizKeepers[i].solvedFlag))
			{
				num++;
			}
		}
		return string.Format("{0:00}", num);
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x0004F7E8 File Offset: 0x0004D9E8
	public bool GetQuestionText(Interact hInteract, out string sText)
	{
		int i = 0;
		int count = this.m_hQuizKeeperPool.Count;
		while (i < count)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hQuizInteract == hInteract)
			{
				sText = quizKeeperPoolInstance.m_hKeeper.GetText();
				return true;
			}
			i++;
		}
		sText = string.Empty;
		return false;
	}

	// Token: 0x06000B15 RID: 2837 RVA: 0x0004F840 File Offset: 0x0004DA40
	public bool TrySolution(Interact hKeeperInteract, string sInput, List<int> hIndices, out Interact hInteract)
	{
		hInteract = this.failedInteract;
		if (hKeeperInteract == this.minotaurKeeper)
		{
			hInteract = this.minotaurFailedInteract;
			if (ConsoleLogic.IsInitiated && ConsoleLogic.Instance.IsMinotaurInputCorrect(hIndices))
			{
				hInteract = this.minotaurSolvedInteract;
			}
		}
		else
		{
			int i = 0;
			int count = this.m_hQuizKeeperPool.Count;
			while (i < count)
			{
				QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
				if (!(quizKeeperPoolInstance.m_hQuizInteract != hKeeperInteract))
				{
					QuizInputLogic.QuizKeeper hKeeper = quizKeeperPoolInstance.m_hKeeper;
					if (hKeeper.IsCorrectAnswer(sInput))
					{
						hInteract = this.solvedInteract;
						if (hKeeper.solvedFlag.Length > 0)
						{
							InteractHandler.Instance.External_AddFlag(hKeeper.solvedFlag, false);
						}
						InteractHandler.Instance.External_AddPersonalHistory(hKeeper.GetHistoryText(), null, false);
						quizKeeperPoolInstance.OnDeactivate();
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
		}
		this.m_bSolutionAttemptPending = hInteract != null;
		return this.m_bSolutionAttemptPending;
	}

	// Token: 0x06000B16 RID: 2838 RVA: 0x0004F930 File Offset: 0x0004DB30
	private QuizInputLogic.QuizKeeperPoolInstance GetPoolInstance()
	{
		for (int i = 0; i < this.m_hQuizKeeperPool.Count; i++)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hKeeper == null)
			{
				return quizKeeperPoolInstance;
			}
		}
		return null;
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x0004F96C File Offset: 0x0004DB6C
	private bool IsKeeperInRange(QuizInputLogic.QuizKeeper hKeeper)
	{
		return (FuzzyGameState.LoreleiState.l_vPosition - hKeeper.m_vWorldTransform).sqrMagnitude < 25f && hKeeper.gateKeeper.activeInHierarchy;
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x0004F9A8 File Offset: 0x0004DBA8
	private void QuizPool_DeactivateOutOfRange()
	{
		for (int i = 0; i < this.m_hQuizKeeperPool.Count; i++)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hKeeper != null && !this.IsKeeperInRange(quizKeeperPoolInstance.m_hKeeper))
			{
				quizKeeperPoolInstance.OnDeactivate();
			}
		}
	}

	// Token: 0x06000B19 RID: 2841 RVA: 0x0004F9F4 File Offset: 0x0004DBF4
	private void QuizPool_ActivateInRange()
	{
		for (int i = 0; i < this.quizKeepers.Count; i++)
		{
			QuizInputLogic.QuizKeeper quizKeeper = this.quizKeepers[i];
			if (!quizKeeper.m_bHasPooledInstance && this.IsKeeperInRange(quizKeeper))
			{
				QuizInputLogic.QuizKeeperPoolInstance poolInstance = this.GetPoolInstance();
				if (poolInstance != null)
				{
					poolInstance.OnActivate(quizKeeper);
				}
			}
		}
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x0004FA48 File Offset: 0x0004DC48
	private void QuizPool_RotateQuizKeepers()
	{
		for (int i = 0; i < this.m_hQuizKeeperPool.Count; i++)
		{
			QuizInputLogic.QuizKeeperPoolInstance quizKeeperPoolInstance = this.m_hQuizKeeperPool[i];
			if (quizKeeperPoolInstance.m_hKeeper != null)
			{
				Transform hInstanceTransform = quizKeeperPoolInstance.m_hInstanceTransform;
				if (!SGFW.GameUtils.IsPointBehindPlane(FuzzyGameState.LoreleiState.l_vPosition, quizKeeperPoolInstance.m_hKeeper.m_vWorldTransform, hInstanceTransform.forward))
				{
					hInstanceTransform.Rotate(Vector3.up, 180f);
				}
			}
		}
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
	public void OnUpdate(float fDeltaTime)
	{
		if (!this.m_bIsInRedCorridor)
		{
			return;
		}
		this.QuizPool_DeactivateOutOfRange();
		this.QuizPool_ActivateInRange();
		this.QuizPool_RotateQuizKeepers();
	}

	// Token: 0x04000C0F RID: 3087
	private static QuizInputLogic l_hInstance;

	// Token: 0x04000C10 RID: 3088
	[HideInInspector]
	public string puzzleDescription = string.Empty;

	// Token: 0x04000C11 RID: 3089
	[HideInInspector]
	public string solutionDescription = string.Empty;

	// Token: 0x04000C12 RID: 3090
	[HideInInspector]
	public FuzzyLogic.RandomSolution randomSolution;

	// Token: 0x04000C13 RID: 3091
	public Interact failedInteract;

	// Token: 0x04000C14 RID: 3092
	public Interact solvedInteract;

	// Token: 0x04000C15 RID: 3093
	[Space(10f)]
	public List<QuizInputLogic.QuizKeeper> quizKeepers = new List<QuizInputLogic.QuizKeeper>();

	// Token: 0x04000C16 RID: 3094
	[Space(10f)]
	public Interact minotaurKeeper;

	// Token: 0x04000C17 RID: 3095
	public Interact minotaurFailedInteract;

	// Token: 0x04000C18 RID: 3096
	public Interact minotaurSolvedInteract;

	// Token: 0x04000C19 RID: 3097
	[Space(10f)]
	public List<Interact> renateGhostWithKeys = new List<Interact>();

	// Token: 0x04000C1A RID: 3098
	public List<Interact> graveStoneSlabPickups = new List<Interact>();

	// Token: 0x04000C1B RID: 3099
	private bool m_bSolutionAttemptPending;

	// Token: 0x04000C1C RID: 3100
	private bool m_bIsInRedCorridor;

	// Token: 0x04000C1D RID: 3101
	private List<string> m_hQuestionTags = new List<string>(25);

	// Token: 0x04000C1E RID: 3102
	private List<string> m_hKeeperNameTags = new List<string>(25);

	// Token: 0x04000C1F RID: 3103
	private Transform m_hKeeperInactiveParent;

	// Token: 0x04000C20 RID: 3104
	private static readonly Vector3 KeeperInactivePos = new Vector3(0f, 100000f, 0f);

	// Token: 0x04000C21 RID: 3105
	private List<QuizInputLogic.QuizKeeperPoolInstance> m_hQuizKeeperPool = new List<QuizInputLogic.QuizKeeperPoolInstance>(5);

	// Token: 0x020002FB RID: 763
	[Serializable]
	public class QuizKeeper
	{
		// Token: 0x06001D37 RID: 7479 RVA: 0x000EA07D File Offset: 0x000E827D
		public string GetName()
		{
			return this.name;
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x000EA088 File Offset: 0x000E8288
		public string GetText()
		{
			string text = string.Empty;
			if (this.randomIndex < this.possibleQuestions.Count)
			{
				text = this.possibleQuestions[this.randomIndex].question;
			}
			return text;
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x000EA0C6 File Offset: 0x000E82C6
		public string GetHistoryText()
		{
			return this.historyText;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x000EA0D0 File Offset: 0x000E82D0
		public bool IsCorrectAnswer(string sQuestion)
		{
			if (this.randomIndex < this.possibleQuestions.Count)
			{
				QuizInputLogic.QuizKeeper.QandA qandA = this.possibleQuestions[this.randomIndex];
				for (int i = 0; i < qandA.possibleAnswers.Count; i++)
				{
					if (qandA.possibleAnswers[i].Equals(sQuestion, StringComparison.InvariantCultureIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040024D0 RID: 9424
		[NonSerialized]
		public int randomIndex;

		// Token: 0x040024D1 RID: 9425
		public GameObject gateKeeper;

		// Token: 0x040024D2 RID: 9426
		public string name = "Brother";

		// Token: 0x040024D3 RID: 9427
		public string historyText = "Gave the correct answer to .";

		// Token: 0x040024D4 RID: 9428
		[NonSerialized]
		public Transform keeperTransform;

		// Token: 0x040024D5 RID: 9429
		[NonSerialized]
		public string solvedFlag = string.Empty;

		// Token: 0x040024D6 RID: 9430
		public List<QuizInputLogic.QuizKeeper.QandA> possibleQuestions = new List<QuizInputLogic.QuizKeeper.QandA>();

		// Token: 0x040024D7 RID: 9431
		[NonSerialized]
		public Vector3 m_vWorldTransform;

		// Token: 0x040024D8 RID: 9432
		[NonSerialized]
		public Vector3 m_vLocalPosition;

		// Token: 0x040024D9 RID: 9433
		[NonSerialized]
		public Quaternion m_qLocalRotation;

		// Token: 0x040024DA RID: 9434
		[NonSerialized]
		public string m_sQuizKeeperNameTag;

		// Token: 0x040024DB RID: 9435
		[NonSerialized]
		public bool m_bHasPooledInstance;

		// Token: 0x0200050A RID: 1290
		[Serializable]
		public class QandA
		{
			// Token: 0x04002F08 RID: 12040
			public string question = string.Empty;

			// Token: 0x04002F09 RID: 12041
			public string answer = string.Empty;

			// Token: 0x04002F0A RID: 12042
			[NonSerialized]
			public List<string> possibleAnswers = new List<string>();
		}
	}

	// Token: 0x020002FC RID: 764
	private class QuizKeeperPoolInstance
	{
		// Token: 0x06001D3C RID: 7484 RVA: 0x000EA164 File Offset: 0x000E8364
		public QuizKeeperPoolInstance(Transform hTransform, Interact hInteract)
		{
			this.m_hQuizInteract = hInteract;
			this.m_hInstanceTransform = hTransform;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x000EA17C File Offset: 0x000E837C
		public void Init()
		{
			this.m_hAnimator = this.m_hInstanceTransform.GetComponentInChildren<Animator>(true);
			this.m_hGradientCenterOverride = this.m_hInstanceTransform.GetComponentInChildren<SGGradientOverlayCenterOverride>(true);
			foreach (Poser poser in this.m_hQuizInteract.GetComponentsInChildren<Poser>(true))
			{
				if (poser.poserID == Poser.ID.Lorenzo)
				{
					this.m_hLorenzoPoser = poser;
					break;
				}
			}
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.enabled = false;
			}
			if (this.m_hGradientCenterOverride != null)
			{
				this.m_hGradientCenterOverride.SetActive(false);
			}
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x000EA214 File Offset: 0x000E8414
		public void OnActivate(QuizInputLogic.QuizKeeper hParentKeeper)
		{
			this.m_hKeeper = hParentKeeper;
			this.m_hKeeper.m_bHasPooledInstance = true;
			this.m_hInstanceTransform.SetLocalPositionAndRotation(this.m_hKeeper.m_vLocalPosition, this.m_hKeeper.m_qLocalRotation);
			this.m_hQuizInteract.infoString = hParentKeeper.m_sQuizKeeperNameTag;
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.enabled = true;
			}
			if (this.m_hLorenzoPoser != null)
			{
				this.m_hLorenzoPoser.visualMode = CharacterVisualMode.Mode.Normal;
			}
			if (this.m_hGradientCenterOverride != null)
			{
				this.m_hGradientCenterOverride.SetActive(true);
			}
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000EA2B4 File Offset: 0x000E84B4
		public void OnDeactivate()
		{
			this.m_hKeeper.m_bHasPooledInstance = false;
			this.m_hKeeper = null;
			if (this.m_hAnimator != null)
			{
				this.m_hAnimator.enabled = false;
			}
			if (this.m_hGradientCenterOverride != null)
			{
				this.m_hGradientCenterOverride.SetActive(false);
			}
			this.m_hInstanceTransform.localPosition = QuizInputLogic.KeeperInactivePos;
		}

		// Token: 0x040024DC RID: 9436
		public Interact m_hQuizInteract;

		// Token: 0x040024DD RID: 9437
		public Transform m_hInstanceTransform;

		// Token: 0x040024DE RID: 9438
		public Animator m_hAnimator;

		// Token: 0x040024DF RID: 9439
		public Poser m_hLorenzoPoser;

		// Token: 0x040024E0 RID: 9440
		public SGGradientOverlayCenterOverride m_hGradientCenterOverride;

		// Token: 0x040024E1 RID: 9441
		public QuizInputLogic.QuizKeeper m_hKeeper;
	}
}
