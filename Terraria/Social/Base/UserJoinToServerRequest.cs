using System;

namespace Terraria.Social.Base
{
	// Token: 0x02000361 RID: 865
	public abstract class UserJoinToServerRequest
	{
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x0055BF69 File Offset: 0x0055A169
		// (set) Token: 0x06002801 RID: 10241 RVA: 0x0055BF71 File Offset: 0x0055A171
		internal string UserDisplayName { get; private set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x0055BF7A File Offset: 0x0055A17A
		// (set) Token: 0x06002803 RID: 10243 RVA: 0x0055BF82 File Offset: 0x0055A182
		internal string UserFullIdentifier { get; private set; }

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06002804 RID: 10244 RVA: 0x0055BF8C File Offset: 0x0055A18C
		// (remove) Token: 0x06002805 RID: 10245 RVA: 0x0055BFC4 File Offset: 0x0055A1C4
		public event Action OnAccepted;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06002806 RID: 10246 RVA: 0x0055BFFC File Offset: 0x0055A1FC
		// (remove) Token: 0x06002807 RID: 10247 RVA: 0x0055C034 File Offset: 0x0055A234
		public event Action OnRejected;

		// Token: 0x06002808 RID: 10248 RVA: 0x0055C069 File Offset: 0x0055A269
		public UserJoinToServerRequest(string userDisplayName, string fullIdentifier)
		{
			this.UserDisplayName = userDisplayName;
			this.UserFullIdentifier = fullIdentifier;
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x0055C07F File Offset: 0x0055A27F
		public void Accept()
		{
			if (this.OnAccepted != null)
			{
				this.OnAccepted();
			}
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x0055C094 File Offset: 0x0055A294
		public void Reject()
		{
			if (this.OnRejected != null)
			{
				this.OnRejected();
			}
		}

		// Token: 0x0600280B RID: 10251
		public abstract bool IsValid();

		// Token: 0x0600280C RID: 10252
		public abstract string GetUserWrapperText();
	}
}
