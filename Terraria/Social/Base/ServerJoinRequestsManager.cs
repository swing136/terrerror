using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Terraria.Social.Base
{
	// Token: 0x0200035F RID: 863
	public class ServerJoinRequestsManager
	{
		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060027F4 RID: 10228 RVA: 0x0055BD00 File Offset: 0x00559F00
		// (remove) Token: 0x060027F5 RID: 10229 RVA: 0x0055BD38 File Offset: 0x00559F38
		public event ServerJoinRequestEvent OnRequestAdded;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060027F6 RID: 10230 RVA: 0x0055BD70 File Offset: 0x00559F70
		// (remove) Token: 0x060027F7 RID: 10231 RVA: 0x0055BDA8 File Offset: 0x00559FA8
		public event ServerJoinRequestEvent OnRequestRemoved;

		// Token: 0x060027F8 RID: 10232 RVA: 0x0055BDDD File Offset: 0x00559FDD
		public ServerJoinRequestsManager()
		{
			this._requests = new List<UserJoinToServerRequest>();
			this.CurrentRequests = new ReadOnlyCollection<UserJoinToServerRequest>(this._requests);
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x0055BE04 File Offset: 0x0055A004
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

		// Token: 0x060027FA RID: 10234 RVA: 0x0055BE44 File Offset: 0x0055A044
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

		// Token: 0x060027FB RID: 10235 RVA: 0x0055BEF8 File Offset: 0x0055A0F8
		private void RemoveRequestAtIndex(int i)
		{
			UserJoinToServerRequest request = this._requests[i];
			this._requests.RemoveAt(i);
			if (this.OnRequestRemoved != null)
			{
				this.OnRequestRemoved(request);
			}
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x0055BF32 File Offset: 0x0055A132
		private void RemoveRequest(UserJoinToServerRequest request)
		{
			if (this._requests.Remove(request) && this.OnRequestRemoved != null)
			{
				this.OnRequestRemoved(request);
			}
		}

		// Token: 0x04001FFF RID: 8191
		private readonly List<UserJoinToServerRequest> _requests;

		// Token: 0x04002000 RID: 8192
		public readonly ReadOnlyCollection<UserJoinToServerRequest> CurrentRequests;
	}
}
