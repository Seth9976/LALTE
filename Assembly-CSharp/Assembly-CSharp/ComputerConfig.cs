using System;
using UnityEngine;

// Token: 0x0200017B RID: 379
[CreateAssetMenu(fileName = "New Load Save Menu Config", menuName = "Perspective Asset/Config/Load Save Menu", order = -500)]
public class ComputerConfig : ScriptableObject
{
	// Token: 0x040016D3 RID: 5843
	[InlineEditableScriptableObject]
	public TextPreset computerTextPreset;

	// Token: 0x040016D4 RID: 5844
	[Header("Screen Position")]
	public float screenOffsetX;

	// Token: 0x040016D5 RID: 5845
	public float screenOffsetY;

	// Token: 0x040016D6 RID: 5846
	[Header("Insert Disc")]
	public GameObject insertDiscPrefab;

	// Token: 0x040016D7 RID: 5847
	[Header("Slots")]
	public float saveGameSlotHeight;

	// Token: 0x040016D8 RID: 5848
	public float saveGameSlotPadding;

	// Token: 0x040016D9 RID: 5849
	public Vector2 saveGameRoomOffset;

	// Token: 0x040016DA RID: 5850
	public Vector2 saveGameTimeOffset;

	// Token: 0x040016DB RID: 5851
	public float saveGameTimeOffsetEA = 5f;

	// Token: 0x040016DC RID: 5852
	public Vector2 saveGamePlayTimeOffset;

	// Token: 0x040016DD RID: 5853
	public bool showPlayTimeAfterDateTime;

	// Token: 0x040016DE RID: 5854
	[Header("Misc")]
	public SGScriptAudio onChangeSelectionSound;

	// Token: 0x040016DF RID: 5855
	public SGScriptAudio onConfirmSound;

	// Token: 0x040016E0 RID: 5856
	public SGScriptAudio onBackSound;

	// Token: 0x040016E1 RID: 5857
	public SGScriptAudio onSaveSound;

	// Token: 0x040016E2 RID: 5858
	public SGScriptAudio onSaveCompleteSound;

	// Token: 0x040016E3 RID: 5859
	public SGScriptAudio onLoadSound;

	// Token: 0x040016E4 RID: 5860
	public SGScriptAudio onLoadCompleteSound;

	// Token: 0x040016E5 RID: 5861
	public SGScriptAudio onDeleteSound;

	// Token: 0x040016E6 RID: 5862
	public SGScriptAudio onDeleteCompleteSound;

	// Token: 0x040016E7 RID: 5863
	public AudioPreset onLoadFailSound;

	// Token: 0x040016E8 RID: 5864
	public TransitionSettings computerScreenTransition;

	// Token: 0x040016E9 RID: 5865
	public TransitionSettings saveGameLoadedTransition;

	// Token: 0x040016EA RID: 5866
	public float actionCompleteDelay = 2.5f;

	// Token: 0x040016EB RID: 5867
	[Header("Cursor")]
	public string cursorCharacter = "_";

	// Token: 0x040016EC RID: 5868
	public float cursorBlinkFrequency = 2f;

	// Token: 0x040016ED RID: 5869
	public bool showCursorWhenSaving = true;

	// Token: 0x040016EE RID: 5870
	[Header("Header")]
	[SGLocalizedTextArea(4, 4)]
	public string headerInitialScreen = "Simogo Save System";

	// Token: 0x040016EF RID: 5871
	[SGLocalizedTextArea(4, 4)]
	public string headerLoadGame = "Load Game";

	// Token: 0x040016F0 RID: 5872
	[SGLocalizedTextArea(4, 4)]
	public string headerLoadError = "Load Game Error";

	// Token: 0x040016F1 RID: 5873
	[SGLocalizedTextArea(4, 4)]
	public string headerSaveGame = "Save Game";

	// Token: 0x040016F2 RID: 5874
	[SGLocalizedTextArea(4, 4)]
	public string headerDeleteGame = "Delete Game";

	// Token: 0x040016F3 RID: 5875
	[SGLocalizedTextArea(4, 4)]
	public string headerLoadingGame = "Loading";

	// Token: 0x040016F4 RID: 5876
	[SGLocalizedTextArea(4, 4)]
	public string headerSavingGame = "Saving";

	// Token: 0x040016F5 RID: 5877
	[SGLocalizedTextArea(4, 4)]
	public string headerDeleting = "Deleting";

	// Token: 0x040016F6 RID: 5878
	[SGLocalizedTextArea(4, 4)]
	public string headerLoadComplete = "Game Loaded";

	// Token: 0x040016F7 RID: 5879
	[SGLocalizedTextArea(4, 4)]
	public string headerSaveComplete = "Game Saved";

	// Token: 0x040016F8 RID: 5880
	[SGLocalizedTextArea(4, 4)]
	public string headerDeleteComplete = "Game Deleted";

	// Token: 0x040016F9 RID: 5881
	[SGLocalizedTextArea(4, 4)]
	public string headerConfirmLoad = "Load Game?";

	// Token: 0x040016FA RID: 5882
	[SGLocalizedTextArea(4, 4)]
	public string headerConfirmSave = "Save Game?";

	// Token: 0x040016FB RID: 5883
	[SGLocalizedTextArea(4, 4)]
	public string headerConfirmSaveOverwrite = "Overwrite Save Game?";

	// Token: 0x040016FC RID: 5884
	[SGLocalizedTextArea(4, 4)]
	public string headerConfirmDeleteGame = "Delete Game?";

	// Token: 0x040016FD RID: 5885
	[Header("Text")]
	[SGLocalizedString]
	public string saveGameString = "Save Game";

	// Token: 0x040016FE RID: 5886
	[SGLocalizedString]
	public string loadGameString = "Load Game";

	// Token: 0x040016FF RID: 5887
	[SGLocalizedString]
	public string deleteGameString = "Delete Game";

	// Token: 0x04001700 RID: 5888
	[SGLocalizedString]
	public string runStatisticsString = "RUN STATISTICS PROGRAM";

	// Token: 0x04001701 RID: 5889
	[SGLocalizedString]
	public string insertDiscString = "Insert Disc";

	// Token: 0x04001702 RID: 5890
	[SGLocalizedString]
	public string logOutString = "Log Out";

	// Token: 0x04001703 RID: 5891
	[Space(10f)]
	[SGLocalizedString]
	public string confirmLoadSaveYesString = "Yes";

	// Token: 0x04001704 RID: 5892
	[SGLocalizedString]
	public string confirmLoadSaveNoString = "No";

	// Token: 0x04001705 RID: 5893
	[SGLocalizedString]
	public string cancelString = "Cancel";

	// Token: 0x04001706 RID: 5894
	[SGLocalizedString]
	public string emptySaveString = "EMPTY SAVE";

	// Token: 0x04001707 RID: 5895
	[SGLocalizedString]
	public string playTimeString = "PLAY TIME";
}
