using System;

namespace Terraria.Social.WeGame
{
	// Token: 0x0200032A RID: 810
	public class MessageDispatcherClient
	{
		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060026D7 RID: 9943 RVA: 0x00557E5C File Offset: 0x0055605C
		// (remove) Token: 0x060026D8 RID: 9944 RVA: 0x00557E94 File Offset: 0x00556094
		public event Action<IPCMessage> OnMessage;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060026D9 RID: 9945 RVA: 0x00557ECC File Offset: 0x005560CC
		// (remove) Token: 0x060026DA RID: 9946 RVA: 0x00557F04 File Offset: 0x00556104
		public event Action OnConnected;

		// Token: 0x060026DB RID: 9947 RVA: 0x00557F3C File Offset: 0x0055613C
		public void Init(string clientName, string serverName)
		{
			this._clientName = clientName;
			this._severName = serverName;
			this._ipcClient.Init(clientName);
			this._ipcClient.OnDataArrive += this.OnDataArrive;
			this._ipcClient.OnConnected += this.OnServerConnected;
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x00557F91 File Offset: 0x00556191
		public void Start()
		{
			this._ipcClient.ConnectTo(this._severName);
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x00557FA4 File Offset: 0x005561A4
		private void OnDataArrive(byte[] data)
		{
			IPCMessage ipcmessage = new IPCMessage();
			ipcmessage.BuildFrom(data);
			if (this.OnMessage != null)
			{
				this.OnMessage(ipcmessage);
			}
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x00557FD2 File Offset: 0x005561D2
		private void OnServerConnected()
		{
			if (this.OnConnected != null)
			{
				this.OnConnected();
			}
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x00557FE7 File Offset: 0x005561E7
		public void Tick()
		{
			this._ipcClient.Tick();
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x00557FF4 File Offset: 0x005561F4
		public bool SendMessage(IPCMessage msg)
		{
			return this._ipcClient.Send(msg.GetBytes());
		}

		// Token: 0x04001F5E RID: 8030
		private IPCClient _ipcClient = new IPCClient();

		// Token: 0x04001F5F RID: 8031
		private string _severName;

		// Token: 0x04001F60 RID: 8032
		private string _clientName;
	}
}
