using System;

namespace Terraria.Social.Base
{
	// Token: 0x02000315 RID: 789
	public abstract class UserJoinToServerRequest
	{
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x00534B21 File Offset: 0x00532D21
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x00534B29 File Offset: 0x00532D29
		internal string UserDisplayName { get; private set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x00534B32 File Offset: 0x00532D32
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x00534B3A File Offset: 0x00532D3A
		internal string UserFullIdentifier { get; private set; }

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06002465 RID: 9317 RVA: 0x00534B44 File Offset: 0x00532D44
		// (remove) Token: 0x06002466 RID: 9318 RVA: 0x00534B7C File Offset: 0x00532D7C
		public event Action OnAccepted;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06002467 RID: 9319 RVA: 0x00534BB4 File Offset: 0x00532DB4
		// (remove) Token: 0x06002468 RID: 9320 RVA: 0x00534BEC File Offset: 0x00532DEC
		public event Action OnRejected;

		// Token: 0x06002469 RID: 9321 RVA: 0x00534C21 File Offset: 0x00532E21
		public UserJoinToServerRequest(string userDisplayName, string fullIdentifier)
		{
			this.UserDisplayName = userDisplayName;
			this.UserFullIdentifier = fullIdentifier;
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x00534C37 File Offset: 0x00532E37
		public void Accept()
		{
			if (this.OnAccepted != null)
			{
				this.OnAccepted();
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x00534C4C File Offset: 0x00532E4C
		public void Reject()
		{
			if (this.OnRejected != null)
			{
				this.OnRejected();
			}
		}

		// Token: 0x0600246C RID: 9324
		public abstract bool IsValid();

		// Token: 0x0600246D RID: 9325
		public abstract string GetUserWrapperText();
	}
}
