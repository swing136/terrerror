using System;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D7 RID: 727
	public class MessageDispatcherClient
	{
		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06002323 RID: 8995 RVA: 0x00530798 File Offset: 0x0052E998
		// (remove) Token: 0x06002324 RID: 8996 RVA: 0x005307D0 File Offset: 0x0052E9D0
		public event Action<IPCMessage> OnMessage;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002325 RID: 8997 RVA: 0x00530808 File Offset: 0x0052EA08
		// (remove) Token: 0x06002326 RID: 8998 RVA: 0x00530840 File Offset: 0x0052EA40
		public event Action OnConnected;

		// Token: 0x06002327 RID: 8999 RVA: 0x00530878 File Offset: 0x0052EA78
		public void Init(string clientName, string serverName)
		{
			this._clientName = clientName;
			this._severName = serverName;
			this._ipcClient.Init(clientName);
			this._ipcClient.OnDataArrive += this.OnDataArrive;
			this._ipcClient.OnConnected += this.OnServerConnected;
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x005308CD File Offset: 0x0052EACD
		public void Start()
		{
			this._ipcClient.ConnectTo(this._severName);
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x005308E0 File Offset: 0x0052EAE0
		private void OnDataArrive(byte[] data)
		{
			IPCMessage ipcmessage = new IPCMessage();
			ipcmessage.BuildFrom(data);
			if (this.OnMessage != null)
			{
				this.OnMessage(ipcmessage);
			}
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x0053090E File Offset: 0x0052EB0E
		private void OnServerConnected()
		{
			if (this.OnConnected != null)
			{
				this.OnConnected();
			}
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x00530923 File Offset: 0x0052EB23
		public void Tick()
		{
			this._ipcClient.Tick();
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x00530930 File Offset: 0x0052EB30
		public bool SendMessage(IPCMessage msg)
		{
			return this._ipcClient.Send(msg.GetBytes());
		}

		// Token: 0x04001CEB RID: 7403
		private IPCClient _ipcClient = new IPCClient();

		// Token: 0x04001CEC RID: 7404
		private string _severName;

		// Token: 0x04001CED RID: 7405
		private string _clientName;
	}
}
