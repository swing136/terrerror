using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Terraria.Social.Base
{
	// Token: 0x02000313 RID: 787
	public class ServerJoinRequestsManager
	{
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06002455 RID: 9301 RVA: 0x005348B8 File Offset: 0x00532AB8
		// (remove) Token: 0x06002456 RID: 9302 RVA: 0x005348F0 File Offset: 0x00532AF0
		public event ServerJoinRequestEvent OnRequestAdded;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06002457 RID: 9303 RVA: 0x00534928 File Offset: 0x00532B28
		// (remove) Token: 0x06002458 RID: 9304 RVA: 0x00534960 File Offset: 0x00532B60
		public event ServerJoinRequestEvent OnRequestRemoved;

		// Token: 0x06002459 RID: 9305 RVA: 0x00534995 File Offset: 0x00532B95
		public ServerJoinRequestsManager()
		{
			this._requests = new List<UserJoinToServerRequest>();
			this.CurrentRequests = new ReadOnlyCollection<UserJoinToServerRequest>(this._requests);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x005349BC File Offset: 0x00532BBC
		public void Update()
		{
			for (int i = this._requests.Count - 1; i >= 0; i--)
			{
				if (!this._requests[i].IsValid())
				{
					this.RemoveRequestAtIndex(i);
				}
			}
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x005349FC File Offset: 0x00532BFC
		public void Add(UserJoinToServerRequest request)
		{
			for (int i = this._requests.Count - 1; i >= 0; i--)
			{
				if (this._requests[i].Equals(request))
				{
					this.RemoveRequestAtIndex(i);
				}
			}
			this._requests.Add(request);
			request.OnAccepted += delegate()
			{
				this.RemoveRequest(request);
			};
			request.OnRejected += delegate()
			{
				this.RemoveRequest(request);
			};
			if (this.OnRequestAdded != null)
			{
				this.OnRequestAdded(request);
			}
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00534AB0 File Offset: 0x00532CB0
		private void RemoveRequestAtIndex(int i)
		{
			UserJoinToServerRequest request = this._requests[i];
			this._requests.RemoveAt(i);
			if (this.OnRequestRemoved != null)
			{
				this.OnRequestRemoved(request);
			}
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00534AEA File Offset: 0x00532CEA
		private void RemoveRequest(UserJoinToServerRequest request)
		{
			if (this._requests.Remove(request) && this.OnRequestRemoved != null)
			{
				this.OnRequestRemoved(request);
			}
		}

		// Token: 0x04001D9F RID: 7583
		private readonly List<UserJoinToServerRequest> _requests;

		// Token: 0x04001DA0 RID: 7584
		public readonly ReadOnlyCollection<UserJoinToServerRequest> CurrentRequests;
	}
}
