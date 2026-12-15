using System;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000329 RID: 809
	public class MessageDispatcherServer
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060026CC RID: 9932 RVA: 0x00557CBC File Offset: 0x00555EBC
		// (remove) Token: 0x060026CD RID: 9933 RVA: 0x00557CF4 File Offset: 0x00555EF4
		public event Action OnIPCClientAccess;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060026CE RID: 9934 RVA: 0x00557D2C File Offset: 0x00555F2C
		// (remove) Token: 0x060026CF RID: 9935 RVA: 0x00557D64 File Offset: 0x00555F64
		public event Action<IPCMessage> OnMessage;

		// Token: 0x060026D0 RID: 9936 RVA: 0x00557D99 File Offset: 0x00555F99
		public void Init(string serverName)
		{
			this._ipcSever.Init(serverName);
			this._ipcSever.OnDataArrive += this.OnDataArrive;
			this._ipcSever.OnClientAccess += this.OnClientAccess;
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x00557DD5 File Offset: 0x00555FD5
		public void OnClientAccess()
		{
			if (this.OnIPCClientAccess != null)
			{
				this.OnIPCClientAccess();
			}
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x00557DEA File Offset: 0x00555FEA
		public void Start()
		{
			this._ipcSever.StartListen();
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x00557DF8 File Offset: 0x00555FF8
		private void OnDataArrive(byte[] data)
		{
			IPCMessage ipcmessage = new IPCMessage();
			ipcmessage.BuildFrom(data);
			if (this.OnMessage != null)
			{
				this.OnMessage(ipcmessage);
			}
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x00557E26 File Offset: 0x00556026
		public void Tick()
		{
			this._ipcSever.Tick();
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x00557E33 File Offset: 0x00556033
		public bool SendMessage(IPCMessage msg)
		{
			return this._ipcSever.Send(msg.GetBytes());
		}

		// Token: 0x04001F5B RID: 8027
		private IPCServer _ipcSever = new IPCServer();
	}
}
