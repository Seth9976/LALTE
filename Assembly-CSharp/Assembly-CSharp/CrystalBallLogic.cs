using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000D4 RID: 212
[RequireComponent(typeof(Interact))]
public class CrystalBallLogic : MonoBehaviour
{
	// Token: 0x06000A3B RID: 2619 RVA: 0x000461BC File Offset: 0x000443BC
	public void Init(RoomParent hRoomParent)
	{
		hRoomParent.OnPassiveUpdateCallback = (RoomParent.UpdateCallback)Delegate.Combine(hRoomParent.OnPassiveUpdateCallback, new RoomParent.UpdateCallback(this.OnPassiveUpdate));
		this.m_hCrystalBallInteract = base.GetComponent<Interact>();
		Interact hCrystalBallInteract = this.m_hCrystalBallInteract;
		hCrystalBallInteract.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(hCrystalBallInteract.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
		Interact hCrystalBallInteract2 = this.m_hCrystalBallInteract;
		hCrystalBallInteract2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(hCrystalBallInteract2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
		Interact hCrystalBallInteract3 = this.m_hCrystalBallInteract;
		hCrystalBallInteract3.OnInteractOptionConfirmedCallback = (Interact.InteractOptionConfirmed)Delegate.Combine(hCrystalBallInteract3.OnInteractOptionConfirmedCallback, new Interact.InteractOptionConfirmed(this.OnInteractOptionConfirmed));
		Interact hCrystalBallInteract4 = this.m_hCrystalBallInteract;
		hCrystalBallInteract4.OnInteractOptionCompletedCallback = (Interact.InteractOptionCompleted)Delegate.Combine(hCrystalBallInteract4.OnInteractOptionCompletedCallback, new Interact.InteractOptionCompleted(this.OnInteractOptionCompleted));
		if (this.cavePaintingInteract != null)
		{
			Interact interact = this.cavePaintingInteract;
			interact.OnInteractBeginCallback = (Interact.InteractBeginCallback)Delegate.Combine(interact.OnInteractBeginCallback, new Interact.InteractBeginCallback(this.OnInteractBegin));
			Interact interact2 = this.cavePaintingInteract;
			interact2.OnInteractCompleteCallback = (Interact.InteractCompleteCallback)Delegate.Combine(interact2.OnInteractCompleteCallback, new Interact.InteractCompleteCallback(this.OnInteractComplete));
			Interact interact3 = this.cavePaintingInteract;
			interact3.OnInteractOptionConfirmedCallback = (Interact.InteractOptionConfirmed)Delegate.Combine(interact3.OnInteractOptionConfirmedCallback, new Interact.InteractOptionConfirmed(this.OnInteractOptionConfirmed));
		}
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x00046318 File Offset: 0x00044518
	public void RandomizeSolution()
	{
		this.correctPath[0] = (CrystalBallLogic.CaveDirection)global::UnityEngine.Random.Range(0, 4);
		this.m_hCaveDirections[0] = this.caveTextFirstYouWillGo;
		this.m_sCaveFirstDir = this.ResolveCaveDirection(this.correctPath[0]);
		CrystalBallLogic.CaveDirection caveDirection = CrystalBallLogic.CaveDirection.None;
		switch (this.correctPath[0])
		{
		case CrystalBallLogic.CaveDirection.North:
		case CrystalBallLogic.CaveDirection.South:
			caveDirection = ((global::UnityEngine.Random.value > 0.5f) ? CrystalBallLogic.CaveDirection.East : CrystalBallLogic.CaveDirection.West);
			break;
		case CrystalBallLogic.CaveDirection.East:
		case CrystalBallLogic.CaveDirection.West:
			caveDirection = ((global::UnityEngine.Random.value > 0.5f) ? CrystalBallLogic.CaveDirection.North : CrystalBallLogic.CaveDirection.South);
			break;
		}
		this.correctPath[2] = this.GetOppositeDirection(this.correctPath[0]);
		this.m_hCaveDirections[2] = this.caveTextOppositeFirstDirection;
		this.correctPath[4] = this.correctPath[0];
		this.m_hCaveDirections[4] = this.caveTextSameAsFirstDirection;
		this.correctPath[6] = this.correctPath[2];
		this.m_hCaveDirections[6] = this.caveTextSameAsThirdDirection;
		switch (global::UnityEngine.Random.Range(0, 6))
		{
		case 0:
			this.correctPath[1] = caveDirection;
			this.m_hCaveDirections[1] = this.caveTextThenYouWillGo;
			this.m_sCaveThenDir = this.ResolveCaveDirection(this.correctPath[1]);
			this.correctPath[3] = this.correctPath[2];
			this.m_hCaveDirections[3] = this.caveTextSameDirectionAsBefore;
			this.correctPath[5] = this.GetLeftTurnDirection(this.correctPath[4]);
			this.m_hCaveDirections[5] = this.caveTextTurnLeftAndGoForward;
			break;
		case 1:
			this.correctPath[1] = caveDirection;
			this.m_hCaveDirections[1] = this.caveTextThenYouWillGo;
			this.m_sCaveThenDir = this.ResolveCaveDirection(this.correctPath[1]);
			this.correctPath[5] = this.correctPath[4];
			this.m_hCaveDirections[5] = this.caveTextSameDirectionAsBefore;
			this.correctPath[3] = this.GetLeftTurnDirection(this.correctPath[2]);
			this.m_hCaveDirections[3] = this.caveTextTurnLeftAndGoForward;
			break;
		case 2:
			this.correctPath[3] = caveDirection;
			this.m_hCaveDirections[3] = this.caveTextThenYouWillGo;
			this.m_sCaveThenDir = this.ResolveCaveDirection(this.correctPath[3]);
			this.correctPath[1] = this.correctPath[0];
			this.m_hCaveDirections[1] = this.caveTextSameDirectionAsBefore;
			this.correctPath[5] = this.GetLeftTurnDirection(this.correctPath[4]);
			this.m_hCaveDirections[5] = this.caveTextTurnLeftAndGoForward;
			break;
		case 3:
			this.correctPath[3] = caveDirection;
			this.m_hCaveDirections[3] = this.caveTextThenYouWillGo;
			this.m_sCaveThenDir = this.ResolveCaveDirection(this.correctPath[3]);
			this.correctPath[5] = this.correctPath[4];
			this.m_hCaveDirections[5] = this.caveTextSameDirectionAsBefore;
			this.correctPath[1] = this.GetLeftTurnDirection(this.correctPath[0]);
			this.m_hCaveDirections[1] = this.caveTextTurnLeftAndGoForward;
			break;
		case 4:
			this.correctPath[5] = caveDirection;
			this.m_hCaveDirections[5] = this.caveTextThenYouWillGo;
			this.m_sCaveThenDir = this.ResolveCaveDirection(this.correctPath[5]);
			this.correctPath[1] = this.correctPath[0];
			this.m_hCaveDirections[1] = this.caveTextSameDirectionAsBefore;
			this.correctPath[3] = this.GetLeftTurnDirection(this.correctPath[2]);
			this.m_hCaveDirections[3] = this.caveTextTurnLeftAndGoForward;
			break;
		case 5:
			this.correctPath[5] = caveDirection;
			this.m_hCaveDirections[5] = this.caveTextThenYouWillGo;
			this.m_sCaveThenDir = this.ResolveCaveDirection(this.correctPath[5]);
			this.correctPath[3] = this.correctPath[2];
			this.m_hCaveDirections[3] = this.caveTextSameDirectionAsBefore;
			this.correctPath[1] = this.GetLeftTurnDirection(this.correctPath[0]);
			this.m_hCaveDirections[1] = this.caveTextTurnLeftAndGoForward;
			break;
		}
		this.correctPaintings.Clear();
		while (this.correctPaintings.Count < 3)
		{
			this.correctPaintings.AddUnique((CrystalBallLogic.CavePainting)global::UnityEngine.Random.Range(0, 7));
		}
		for (int i = 0; i < 3; i++)
		{
			if (this.cavePaintingsInScene[i] != null)
			{
				this.cavePaintingsInScene[i].mesh = null;
				this.cavePaintingsInScene[i].sharedMesh = this.cavePaintingSprites[(int)this.correctPaintings[i]];
			}
		}
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x00046744 File Offset: 0x00044944
	private string ResolveCaveDirection(CrystalBallLogic.CaveDirection nDir)
	{
		switch (nDir)
		{
		case CrystalBallLogic.CaveDirection.North:
			return this.caveDirectionNorth;
		case CrystalBallLogic.CaveDirection.East:
			return this.caveDirectionEast;
		case CrystalBallLogic.CaveDirection.South:
			return this.caveDirectionSouth;
		case CrystalBallLogic.CaveDirection.West:
			return this.caveDirectionWest;
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x00046780 File Offset: 0x00044980
	private CrystalBallLogic.CaveDirection GetOppositeDirection(CrystalBallLogic.CaveDirection nDir)
	{
		CrystalBallLogic.CaveDirection caveDirection = CrystalBallLogic.CaveDirection.None;
		switch (nDir)
		{
		case CrystalBallLogic.CaveDirection.North:
			caveDirection = CrystalBallLogic.CaveDirection.South;
			break;
		case CrystalBallLogic.CaveDirection.East:
			caveDirection = CrystalBallLogic.CaveDirection.West;
			break;
		case CrystalBallLogic.CaveDirection.South:
			caveDirection = CrystalBallLogic.CaveDirection.North;
			break;
		case CrystalBallLogic.CaveDirection.West:
			caveDirection = CrystalBallLogic.CaveDirection.East;
			break;
		}
		return caveDirection;
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x000467B8 File Offset: 0x000449B8
	private CrystalBallLogic.CaveDirection GetLeftTurnDirection(CrystalBallLogic.CaveDirection nDir)
	{
		CrystalBallLogic.CaveDirection caveDirection = CrystalBallLogic.CaveDirection.None;
		switch (nDir)
		{
		case CrystalBallLogic.CaveDirection.North:
			caveDirection = CrystalBallLogic.CaveDirection.West;
			break;
		case CrystalBallLogic.CaveDirection.East:
			caveDirection = CrystalBallLogic.CaveDirection.North;
			break;
		case CrystalBallLogic.CaveDirection.South:
			caveDirection = CrystalBallLogic.CaveDirection.East;
			break;
		case CrystalBallLogic.CaveDirection.West:
			caveDirection = CrystalBallLogic.CaveDirection.South;
			break;
		}
		return caveDirection;
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x000467F0 File Offset: 0x000449F0
	public string GetCaveText(FuzzyLogic.GameplayTextID nID)
	{
		string empty = string.Empty;
		switch (nID)
		{
		case FuzzyLogic.GameplayTextID.CaveDirection01:
			return this.m_hCaveDirections[0];
		case FuzzyLogic.GameplayTextID.CaveDirection02:
			return this.m_hCaveDirections[1];
		case FuzzyLogic.GameplayTextID.CaveDirection03:
			return this.m_hCaveDirections[2];
		case FuzzyLogic.GameplayTextID.CaveDirection04:
			return this.m_hCaveDirections[3];
		case FuzzyLogic.GameplayTextID.CaveDirection05:
			return this.m_hCaveDirections[4];
		case FuzzyLogic.GameplayTextID.CaveDirection06:
			return this.m_hCaveDirections[5];
		case FuzzyLogic.GameplayTextID.CaveDirection07:
			return this.m_hCaveDirections[6];
		case FuzzyLogic.GameplayTextID.CaveFirstDir:
			return this.m_sCaveFirstDir;
		case FuzzyLogic.GameplayTextID.CaveThenDir:
			return this.m_sCaveThenDir;
		default:
			return empty;
		}
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x00046880 File Offset: 0x00044A80
	private void OnInteractBegin(Interact hInteract)
	{
		this.m_nConfirmCount = 0;
		this.m_nCorrectCount = 0;
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x00046890 File Offset: 0x00044A90
	private void OnInteractComplete(Interact hInteract)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (hInteract == this.m_hCrystalBallInteract)
		{
			if (this.m_nCorrectCount == this.correctPath.Length)
			{
				if (this.solvedInteract != null)
				{
					levelLogic.RequestInteract(this.solvedInteract, false);
					return;
				}
			}
			else if (this.m_nConfirmCount == this.correctPath.Length && this.failedInteract != null)
			{
				levelLogic.RequestInteract(this.failedInteract, false);
				return;
			}
		}
		else if (hInteract == this.cavePaintingInteract)
		{
			if (this.m_nCorrectCount == this.correctPaintings.Count && this.solvedInteract != null && this.solvedInteract.HasBeenShown())
			{
				if (this.cavePaintingSolved != null)
				{
					levelLogic.RequestInteract(this.cavePaintingSolved, false);
					return;
				}
			}
			else if (this.m_nConfirmCount == this.correctPaintings.Count && this.cavePaintingFailed != null)
			{
				levelLogic.RequestInteract(this.cavePaintingFailed, false);
			}
		}
	}

	// Token: 0x06000A43 RID: 2627 RVA: 0x000469A0 File Offset: 0x00044BA0
	private void OnInteractOptionConfirmed(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption, int nTotalOptions, float fFadeDuration)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (hInteract == this.m_hCrystalBallInteract)
		{
			if (nTotalOptions == 4 && this.m_nConfirmCount < this.correctPath.Length)
			{
				this.m_fTimeSinceOptionConfirmed = 0f;
				this.m_fOptionConfirmAnimDuration = fFadeDuration;
				this.optionConfirmSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
				switch (nSelectedOption)
				{
				case 0:
					this.goNorthSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					if (this.goNorthTransition != null)
					{
						levelLogic.SetGameViewTransition(this.goNorthTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					this.m_vOptionConfirmAnimOffset.x = 0f;
					this.m_vOptionConfirmAnimOffset.y = this.optionAnimOffset;
					break;
				case 1:
					this.goEastSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					if (this.goEastTransition != null)
					{
						levelLogic.SetGameViewTransition(this.goEastTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					this.m_vOptionConfirmAnimOffset.x = this.optionAnimOffset;
					this.m_vOptionConfirmAnimOffset.y = 0f;
					break;
				case 2:
					this.goSouthSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					if (this.goSouthTransition != null)
					{
						levelLogic.SetGameViewTransition(this.goSouthTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					this.m_vOptionConfirmAnimOffset.x = 0f;
					this.m_vOptionConfirmAnimOffset.y = -this.optionAnimOffset;
					break;
				case 3:
					this.goWestSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
					if (this.goWestTransition != null)
					{
						levelLogic.SetGameViewTransition(this.goWestTransition, FuzzyTransition.TransitionType.Interact, 0f);
					}
					this.m_vOptionConfirmAnimOffset.x = -this.optionAnimOffset;
					this.m_vOptionConfirmAnimOffset.y = 0f;
					break;
				}
				CrystalBallLogic.CaveDirection[] array = this.correctPath;
				int num = this.m_nConfirmCount;
				this.m_nConfirmCount = num + 1;
				if (array[num] == nSelectedOption)
				{
					this.m_nCorrectCount++;
					return;
				}
			}
		}
		else if (hInteract == this.cavePaintingInteract && hActiveDialog.sDesc.Contains("OPTION0") && this.m_nConfirmCount < this.correctPaintings.Count)
		{
			List<CrystalBallLogic.CavePainting> list = this.correctPaintings;
			int num = this.m_nConfirmCount;
			this.m_nConfirmCount = num + 1;
			if (list[num] == (CrystalBallLogic.CavePainting)nSelectedOption)
			{
				this.m_nCorrectCount++;
			}
		}
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x00046C86 File Offset: 0x00044E86
	private void OnInteractOptionCompleted(Interact hInteract, Interact.DIALOG hActiveDialog, int nSelectedOption, int nTotalOptions)
	{
		this.m_fTimeSinceOptionConfirmed = float.MaxValue;
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x00046C94 File Offset: 0x00044E94
	private void OnPassiveUpdate(float fDeltaTime)
	{
		if (this.m_fTimeSinceOptionConfirmed < this.m_fOptionConfirmAnimDuration)
		{
			this.m_fTimeSinceOptionConfirmed += fDeltaTime;
			Vector2 vector = Vector2.Lerp(Vector2.zero, this.m_vOptionConfirmAnimOffset, this.optionAnimationCurve.Evaluate(this.m_fTimeSinceOptionConfirmed / this.m_fOptionConfirmAnimDuration));
			InteractHandler.Instance.GetInteractScreen().SetAnimationOffset(vector);
		}
	}

	// Token: 0x04000AD3 RID: 2771
	[HideInInspector]
	public bool includeInProgress;

	// Token: 0x04000AD4 RID: 2772
	[HideInInspector]
	public string puzzleDescription = string.Empty;

	// Token: 0x04000AD5 RID: 2773
	[HideInInspector]
	public string solutionDescription = string.Empty;

	// Token: 0x04000AD6 RID: 2774
	[HideInInspector]
	public FuzzyLogic.RandomSolution randomSolution;

	// Token: 0x04000AD7 RID: 2775
	public Interact solvedInteract;

	// Token: 0x04000AD8 RID: 2776
	public Interact failedInteract;

	// Token: 0x04000AD9 RID: 2777
	public float optionAnimOffset = 64f;

	// Token: 0x04000ADA RID: 2778
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve optionAnimationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});

	// Token: 0x04000ADB RID: 2779
	public SGScriptAudio optionConfirmSound = new SGScriptAudio();

	// Token: 0x04000ADC RID: 2780
	public SGScriptAudio goNorthSound = new SGScriptAudio();

	// Token: 0x04000ADD RID: 2781
	public SGScriptAudio goEastSound = new SGScriptAudio();

	// Token: 0x04000ADE RID: 2782
	public SGScriptAudio goWestSound = new SGScriptAudio();

	// Token: 0x04000ADF RID: 2783
	public SGScriptAudio goSouthSound = new SGScriptAudio();

	// Token: 0x04000AE0 RID: 2784
	public TransitionSettings goNorthTransition;

	// Token: 0x04000AE1 RID: 2785
	public TransitionSettings goEastTransition;

	// Token: 0x04000AE2 RID: 2786
	public TransitionSettings goWestTransition;

	// Token: 0x04000AE3 RID: 2787
	public TransitionSettings goSouthTransition;

	// Token: 0x04000AE4 RID: 2788
	public CrystalBallLogic.CaveDirection[] correctPath = new CrystalBallLogic.CaveDirection[]
	{
		CrystalBallLogic.CaveDirection.North,
		CrystalBallLogic.CaveDirection.East,
		CrystalBallLogic.CaveDirection.South,
		CrystalBallLogic.CaveDirection.South,
		CrystalBallLogic.CaveDirection.North,
		CrystalBallLogic.CaveDirection.West,
		CrystalBallLogic.CaveDirection.South
	};

	// Token: 0x04000AE5 RID: 2789
	public List<CrystalBallLogic.CavePainting> correctPaintings = new List<CrystalBallLogic.CavePainting>
	{
		CrystalBallLogic.CavePainting.Ox,
		CrystalBallLogic.CavePainting.Pig,
		CrystalBallLogic.CavePainting.Horse
	};

	// Token: 0x04000AE6 RID: 2790
	public Interact cavePaintingInteract;

	// Token: 0x04000AE7 RID: 2791
	public Interact cavePaintingSolved;

	// Token: 0x04000AE8 RID: 2792
	public Interact cavePaintingFailed;

	// Token: 0x04000AE9 RID: 2793
	public Mesh[] cavePaintingSprites = new Mesh[7];

	// Token: 0x04000AEA RID: 2794
	public MeshFilter[] cavePaintingsInScene = new MeshFilter[3];

	// Token: 0x04000AEB RID: 2795
	private string caveDirectionEast = "SGT_CRYSTAL_EAST";

	// Token: 0x04000AEC RID: 2796
	private string caveDirectionWest = "SGT_CRYSTAL_WEST";

	// Token: 0x04000AED RID: 2797
	private string caveDirectionNorth = "SGT_CRYSTAL_NORTH";

	// Token: 0x04000AEE RID: 2798
	private string caveDirectionSouth = "SGT_CRYSTAL_SOUTH";

	// Token: 0x04000AEF RID: 2799
	private string caveTextFirstYouWillGo = "SGT_CRYSTAL_FIRST";

	// Token: 0x04000AF0 RID: 2800
	private string caveTextThenYouWillGo = "SGT_CRYSTAL_THEN";

	// Token: 0x04000AF1 RID: 2801
	private string caveTextSameDirectionAsBefore = "SGT_CRYSTAL_SAME_AS_BEFORE";

	// Token: 0x04000AF2 RID: 2802
	private string caveTextTurnLeftAndGoForward = "SGT_CRYSTAL_LEFT_FORWARD";

	// Token: 0x04000AF3 RID: 2803
	private string caveTextOppositeFirstDirection = "SGT_CRYSTAL_OPPOSITE_FIRST";

	// Token: 0x04000AF4 RID: 2804
	private string caveTextSameAsFirstDirection = "SGT_CRYSTAL_SAME_FIRST";

	// Token: 0x04000AF5 RID: 2805
	private string caveTextSameAsThirdDirection = "SGT_CRYSTAL_SAME_THIRD";

	// Token: 0x04000AF6 RID: 2806
	private Interact m_hCrystalBallInteract;

	// Token: 0x04000AF7 RID: 2807
	private int m_nConfirmCount;

	// Token: 0x04000AF8 RID: 2808
	private int m_nCorrectCount;

	// Token: 0x04000AF9 RID: 2809
	private string m_sCaveFirstDir = "SGT_CRYSTAL_NORTH";

	// Token: 0x04000AFA RID: 2810
	private string m_sCaveThenDir = "SGT_CRYSTAL_NORTH";

	// Token: 0x04000AFB RID: 2811
	private string[] m_hCaveDirections = new string[]
	{
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty,
		string.Empty
	};

	// Token: 0x04000AFC RID: 2812
	private Vector2 m_vOptionConfirmAnimOffset = Vector2.zero;

	// Token: 0x04000AFD RID: 2813
	private float m_fOptionConfirmAnimDuration;

	// Token: 0x04000AFE RID: 2814
	private float m_fTimeSinceOptionConfirmed = float.MaxValue;

	// Token: 0x020002DD RID: 733
	public enum CaveDirection
	{
		// Token: 0x04002453 RID: 9299
		None = -1,
		// Token: 0x04002454 RID: 9300
		North,
		// Token: 0x04002455 RID: 9301
		East,
		// Token: 0x04002456 RID: 9302
		South,
		// Token: 0x04002457 RID: 9303
		West
	}

	// Token: 0x020002DE RID: 734
	public enum CavePainting
	{
		// Token: 0x04002459 RID: 9305
		None = -1,
		// Token: 0x0400245A RID: 9306
		Ox,
		// Token: 0x0400245B RID: 9307
		Pig,
		// Token: 0x0400245C RID: 9308
		Horse,
		// Token: 0x0400245D RID: 9309
		Human,
		// Token: 0x0400245E RID: 9310
		Bird,
		// Token: 0x0400245F RID: 9311
		Lizard,
		// Token: 0x04002460 RID: 9312
		Turtle
	}
}
