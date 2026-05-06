using System;

namespace Valve.Steamworks
{
	// Token: 0x0200008A RID: 138
	public enum EResult
	{
		// Token: 0x0400008D RID: 141
		k_EResultOK = 1,
		// Token: 0x0400008E RID: 142
		k_EResultFail,
		// Token: 0x0400008F RID: 143
		k_EResultNoConnection,
		// Token: 0x04000090 RID: 144
		k_EResultInvalidPassword = 5,
		// Token: 0x04000091 RID: 145
		k_EResultLoggedInElsewhere,
		// Token: 0x04000092 RID: 146
		k_EResultInvalidProtocolVer,
		// Token: 0x04000093 RID: 147
		k_EResultInvalidParam,
		// Token: 0x04000094 RID: 148
		k_EResultFileNotFound,
		// Token: 0x04000095 RID: 149
		k_EResultBusy,
		// Token: 0x04000096 RID: 150
		k_EResultInvalidState,
		// Token: 0x04000097 RID: 151
		k_EResultInvalidName,
		// Token: 0x04000098 RID: 152
		k_EResultInvalidEmail,
		// Token: 0x04000099 RID: 153
		k_EResultDuplicateName,
		// Token: 0x0400009A RID: 154
		k_EResultAccessDenied,
		// Token: 0x0400009B RID: 155
		k_EResultTimeout,
		// Token: 0x0400009C RID: 156
		k_EResultBanned,
		// Token: 0x0400009D RID: 157
		k_EResultAccountNotFound,
		// Token: 0x0400009E RID: 158
		k_EResultInvalidSteamID,
		// Token: 0x0400009F RID: 159
		k_EResultServiceUnavailable,
		// Token: 0x040000A0 RID: 160
		k_EResultNotLoggedOn,
		// Token: 0x040000A1 RID: 161
		k_EResultPending,
		// Token: 0x040000A2 RID: 162
		k_EResultEncryptionFailure,
		// Token: 0x040000A3 RID: 163
		k_EResultInsufficientPrivilege,
		// Token: 0x040000A4 RID: 164
		k_EResultLimitExceeded,
		// Token: 0x040000A5 RID: 165
		k_EResultRevoked,
		// Token: 0x040000A6 RID: 166
		k_EResultExpired,
		// Token: 0x040000A7 RID: 167
		k_EResultAlreadyRedeemed,
		// Token: 0x040000A8 RID: 168
		k_EResultDuplicateRequest,
		// Token: 0x040000A9 RID: 169
		k_EResultAlreadyOwned,
		// Token: 0x040000AA RID: 170
		k_EResultIPNotFound,
		// Token: 0x040000AB RID: 171
		k_EResultPersistFailed,
		// Token: 0x040000AC RID: 172
		k_EResultLockingFailed,
		// Token: 0x040000AD RID: 173
		k_EResultLogonSessionReplaced,
		// Token: 0x040000AE RID: 174
		k_EResultConnectFailed,
		// Token: 0x040000AF RID: 175
		k_EResultHandshakeFailed,
		// Token: 0x040000B0 RID: 176
		k_EResultIOFailure,
		// Token: 0x040000B1 RID: 177
		k_EResultRemoteDisconnect,
		// Token: 0x040000B2 RID: 178
		k_EResultShoppingCartNotFound,
		// Token: 0x040000B3 RID: 179
		k_EResultBlocked,
		// Token: 0x040000B4 RID: 180
		k_EResultIgnored,
		// Token: 0x040000B5 RID: 181
		k_EResultNoMatch,
		// Token: 0x040000B6 RID: 182
		k_EResultAccountDisabled,
		// Token: 0x040000B7 RID: 183
		k_EResultServiceReadOnly,
		// Token: 0x040000B8 RID: 184
		k_EResultAccountNotFeatured,
		// Token: 0x040000B9 RID: 185
		k_EResultAdministratorOK,
		// Token: 0x040000BA RID: 186
		k_EResultContentVersion,
		// Token: 0x040000BB RID: 187
		k_EResultTryAnotherCM,
		// Token: 0x040000BC RID: 188
		k_EResultPasswordRequiredToKickSession,
		// Token: 0x040000BD RID: 189
		k_EResultAlreadyLoggedInElsewhere,
		// Token: 0x040000BE RID: 190
		k_EResultSuspended,
		// Token: 0x040000BF RID: 191
		k_EResultCancelled,
		// Token: 0x040000C0 RID: 192
		k_EResultDataCorruption,
		// Token: 0x040000C1 RID: 193
		k_EResultDiskFull,
		// Token: 0x040000C2 RID: 194
		k_EResultRemoteCallFailed,
		// Token: 0x040000C3 RID: 195
		k_EResultPasswordUnset,
		// Token: 0x040000C4 RID: 196
		k_EResultExternalAccountUnlinked,
		// Token: 0x040000C5 RID: 197
		k_EResultPSNTicketInvalid,
		// Token: 0x040000C6 RID: 198
		k_EResultExternalAccountAlreadyLinked,
		// Token: 0x040000C7 RID: 199
		k_EResultRemoteFileConflict,
		// Token: 0x040000C8 RID: 200
		k_EResultIllegalPassword,
		// Token: 0x040000C9 RID: 201
		k_EResultSameAsPreviousValue,
		// Token: 0x040000CA RID: 202
		k_EResultAccountLogonDenied,
		// Token: 0x040000CB RID: 203
		k_EResultCannotUseOldPassword,
		// Token: 0x040000CC RID: 204
		k_EResultInvalidLoginAuthCode,
		// Token: 0x040000CD RID: 205
		k_EResultAccountLogonDeniedNoMail,
		// Token: 0x040000CE RID: 206
		k_EResultHardwareNotCapableOfIPT,
		// Token: 0x040000CF RID: 207
		k_EResultIPTInitError,
		// Token: 0x040000D0 RID: 208
		k_EResultParentalControlRestricted,
		// Token: 0x040000D1 RID: 209
		k_EResultFacebookQueryError,
		// Token: 0x040000D2 RID: 210
		k_EResultExpiredLoginAuthCode,
		// Token: 0x040000D3 RID: 211
		k_EResultIPLoginRestrictionFailed,
		// Token: 0x040000D4 RID: 212
		k_EResultAccountLockedDown,
		// Token: 0x040000D5 RID: 213
		k_EResultAccountLogonDeniedVerifiedEmailRequired,
		// Token: 0x040000D6 RID: 214
		k_EResultNoMatchingURL,
		// Token: 0x040000D7 RID: 215
		k_EResultBadResponse,
		// Token: 0x040000D8 RID: 216
		k_EResultRequirePasswordReEntry,
		// Token: 0x040000D9 RID: 217
		k_EResultValueOutOfRange,
		// Token: 0x040000DA RID: 218
		k_EResultUnexpectedError,
		// Token: 0x040000DB RID: 219
		k_EResultDisabled,
		// Token: 0x040000DC RID: 220
		k_EResultInvalidCEGSubmission,
		// Token: 0x040000DD RID: 221
		k_EResultRestrictedDevice,
		// Token: 0x040000DE RID: 222
		k_EResultRegionLocked,
		// Token: 0x040000DF RID: 223
		k_EResultRateLimitExceeded,
		// Token: 0x040000E0 RID: 224
		k_EResultAccountLoginDeniedNeedTwoFactor,
		// Token: 0x040000E1 RID: 225
		k_EResultItemDeleted,
		// Token: 0x040000E2 RID: 226
		k_EResultAccountLoginDeniedThrottle,
		// Token: 0x040000E3 RID: 227
		k_EResultTwoFactorCodeMismatch,
		// Token: 0x040000E4 RID: 228
		k_EResultTwoFactorActivationCodeMismatch,
		// Token: 0x040000E5 RID: 229
		k_EResultAccountAssociatedToMultiplePartners,
		// Token: 0x040000E6 RID: 230
		k_EResultNotModified,
		// Token: 0x040000E7 RID: 231
		k_EResultNoMobileDevice,
		// Token: 0x040000E8 RID: 232
		k_EResultTimeNotSynced,
		// Token: 0x040000E9 RID: 233
		k_EResultSmsCodeFailed,
		// Token: 0x040000EA RID: 234
		k_EResultAccountLimitExceeded,
		// Token: 0x040000EB RID: 235
		k_EResultAccountActivityLimitExceeded,
		// Token: 0x040000EC RID: 236
		k_EResultPhoneActivityLimitExceeded,
		// Token: 0x040000ED RID: 237
		k_EResultRefundToWallet,
		// Token: 0x040000EE RID: 238
		k_EResultEmailSendFailure,
		// Token: 0x040000EF RID: 239
		k_EResultNotSettled,
		// Token: 0x040000F0 RID: 240
		k_EResultNeedCaptcha,
		// Token: 0x040000F1 RID: 241
		k_EResultGSLTDenied,
		// Token: 0x040000F2 RID: 242
		k_EResultGSOwnerDenied,
		// Token: 0x040000F3 RID: 243
		k_EResultInvalidItemType,
		// Token: 0x040000F4 RID: 244
		k_EResultIPBanned,
		// Token: 0x040000F5 RID: 245
		k_EResultGSLTExpired,
		// Token: 0x040000F6 RID: 246
		k_EResultInsufficientFunds,
		// Token: 0x040000F7 RID: 247
		k_EResultTooManyPending,
		// Token: 0x040000F8 RID: 248
		k_EResultNoSiteLicensesFound,
		// Token: 0x040000F9 RID: 249
		k_EResultWGNetworkSendExceeded,
		// Token: 0x040000FA RID: 250
		k_EResultAccountNotFriends,
		// Token: 0x040000FB RID: 251
		k_EResultLimitedUserAccount
	}
}
