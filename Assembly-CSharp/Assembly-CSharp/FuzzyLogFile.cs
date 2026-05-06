using System;
using System.Diagnostics;

// Token: 0x0200002F RID: 47
public static class FuzzyLogFile
{
	// Token: 0x06000171 RID: 369 RVA: 0x0000E16E File Offset: 0x0000C36E
	[Conditional("ENABLE_FUZZY_LOG_FILE")]
	public static void BeginLogSession(string sExtraMessage = "")
	{
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000E170 File Offset: 0x0000C370
	[Conditional("ENABLE_FUZZY_LOG_FILE")]
	public static void EndLogSession()
	{
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000E172 File Offset: 0x0000C372
	[Conditional("ENABLE_FUZZY_LOG_FILE")]
	public static void OnEnterRoom(RoomParent hRoomParent)
	{
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000E174 File Offset: 0x0000C374
	[Conditional("ENABLE_FUZZY_LOG_FILE")]
	public static void OnInteractEvent(Interact hInteract, Interact.DIALOG hDialog, Interact.EVENT hEvent)
	{
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000E176 File Offset: 0x0000C376
	[Conditional("ENABLE_FUZZY_LOG_FILE")]
	public static void OnMemoryUnlocked(PhotographicMemoryItem hMemory)
	{
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000E178 File Offset: 0x0000C378
	[Conditional("ENABLE_FUZZY_LOG_FILE")]
	public static void OnPuzzleViewSolved(PuzzleView hPuzzleView)
	{
	}
}
