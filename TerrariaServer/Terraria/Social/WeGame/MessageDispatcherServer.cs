using System;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D6 RID: 726
	public class MessageDispatcherServer
	{
		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06002318 RID: 8984 RVA: 0x005305F8 File Offset: 0x0052E7F8
		// (remove) Token: 0x06002319 RID: 8985 RVA: 0x00530630 File Offset: 0x0052E830
		public event Action OnIPCClientAccess;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x0600231A RID: 8986 RVA: 0x00530668 File Offset: 0x0052E868
		// (remove) Token: 0x0600231B RID: 8987 RVA: 0x005306A0 File Offset: 0x0052E8A0
		public event Action<IPCMessage> OnMessage;

		// Token: 0x0600231C RID: 8988 RVA: 0x005306D5 File Offset: 0x0052E8D5
		public void Init(string serverName)
		{
			this._ipcSever.Init(serverName);
			this._ipcSever.OnDataArrive += this.OnDataArrive;
			this._ipcSever.OnClientAccess += this.OnClientAccess;
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x00530711 File Offset: 0x0052E911
		public void OnClientAccess()
		{
			if (this.OnIPCClientAccess != null)
			{
				this.OnIPCClientAccess();
			}
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x00530726 File Offset: 0x0052E926
		public void Start()
		{
			this._ipcSever.StartListen();
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x00530734 File Offset: 0x0052E934
		private void OnDataArrive(byte[] data)
		{
			IPCMessage ipcmessage = new IPCMessage();
			ipcmessage.BuildFrom(data);
			if (this.OnMessage != null)
			{
				this.OnMessage(ipcmessage);
			}
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x00530762 File Offset: 0x0052E962
		public void Tick()
		{
			this._ipcSever.Tick();
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x0053076F File Offset: 0x0052E96F
		public bool SendMessage(IPCMessage msg)
		{
			return this._ipcSever.Send(msg.GetBytes());
		}

		// Token: 0x04001CE8 RID: 7400
		private IPCServer _ipcSever = new IPCServer();
	}
}
