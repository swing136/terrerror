using System;
using System.Collections.Generic;
using System.IO;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria.Net
{
	// Token: 0x0200035C RID: 860
	public class NetManager
	{
		// Token: 0x060026A4 RID: 9892 RVA: 0x00540A3E File Offset: 0x0053EC3E
		private NetManager()
		{
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x00540A54 File Offset: 0x0053EC54
		public void Register<T>() where T : NetModule, new()
		{
			T t = Activator.CreateInstance<T>();
			NetManager.PacketTypeStorage<T>.Id = this._moduleCount;
			NetManager.PacketTypeStorage<T>.Module = t;
			this._modules[this._moduleCount] = t;
			this._moduleCount += 1;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x00540A9E File Offset: 0x0053EC9E
		public NetModule GetModule<T>() where T : NetModule
		{
			return NetManager.PacketTypeStorage<T>.Module;
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x00540AAA File Offset: 0x0053ECAA
		public ushort GetId<T>() where T : NetModule
		{
			return NetManager.PacketTypeStorage<T>.Id;
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x00540AB1 File Offset: 0x0053ECB1
		public void Read(BinaryReader reader, int userId, int readLength)
		{
			this.Read(reader, userId, readLength, true);
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x00540AC0 File Offset: 0x0053ECC0
		private void Read(BinaryReader reader, int userId, int readLength, bool addToDiagnostics)
		{
			ushort num = reader.ReadUInt16();
			if (this._modules.ContainsKey(num))
			{
				this._modules[num].Deserialize(reader, userId);
			}
			if (addToDiagnostics)
			{
				Main.ActiveNetDiagnosticsUI.CountReadModuleMessage((int)num, readLength);
			}
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x00540B08 File Offset: 0x0053ED08
		public void Broadcast(NetPacket packet, int ignoreClient = -1)
		{
			Invariant.Assert(Main.dedServ, "Packets can only be broadcast from a server.");
			for (int i = 0; i < 256; i++)
			{
				if (i != ignoreClient && Netplay.Clients[i].IsConnected())
				{
					this.SendData(Netplay.Clients[i].Socket, packet);
				}
			}
			packet.Recycle();
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x00540B60 File Offset: 0x0053ED60
		public void Broadcast(NetPacket packet, NetManager.BroadcastCondition conditionToBroadcast, int ignoreClient = -1)
		{
			Invariant.Assert(Main.dedServ, "Packets can only be broadcast from a server.");
			for (int i = 0; i < 256; i++)
			{
				if (i != ignoreClient && Netplay.Clients[i].IsConnected() && conditionToBroadcast(i))
				{
					this.SendData(Netplay.Clients[i].Socket, packet);
				}
			}
			packet.Recycle();
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x00540BC1 File Offset: 0x0053EDC1
		private void SendToSelf(NetPacket packet)
		{
			packet.Reader.BaseStream.Position = 3L;
			this.Read(packet.Reader, Main.myPlayer, packet.Length, false);
			packet.Recycle();
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x00540BF7 File Offset: 0x0053EDF7
		public void BroadcastOrLoopback(NetPacket packet)
		{
			if (Main.netMode == 2)
			{
				this.Broadcast(packet, -1);
				return;
			}
			if (Main.netMode == 0)
			{
				this.SendToSelf(packet);
				return;
			}
			packet.Recycle();
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x00540C20 File Offset: 0x0053EE20
		public void SendToServerOrLoopback(NetPacket packet)
		{
			if (Main.netMode == 1)
			{
				this.SendToServer(packet);
				return;
			}
			if (Main.netMode == 0)
			{
				this.SendToSelf(packet);
				return;
			}
			packet.Recycle();
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x00540C48 File Offset: 0x0053EE48
		public void SendToServerOrBroadcast(NetPacket packet)
		{
			if (Main.netMode == 1)
			{
				this.SendToServer(packet);
				return;
			}
			if (Main.netMode == 2)
			{
				this.Broadcast(packet, -1);
				return;
			}
			packet.Recycle();
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x00540C72 File Offset: 0x0053EE72
		public void SendToServer(NetPacket packet)
		{
			Invariant.Assert(!Main.dedServ, "Packets can only be sent to the server from a client.");
			this.SendData(Netplay.Connection.Socket, packet);
			packet.Recycle();
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x00540C9E File Offset: 0x0053EE9E
		public void SendToClient(NetPacket packet, int playerId)
		{
			Invariant.Assert(Main.dedServ, "Packets can only be sent to a client from a server.");
			if (Netplay.Clients[playerId].IsConnected())
			{
				this.SendData(Netplay.Clients[playerId].Socket, packet);
			}
			packet.Recycle();
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x00540CD7 File Offset: 0x0053EED7
		public void SendToClientOrLoopback(NetPacket packet, int playerId)
		{
			if (Main.netMode == 0 && playerId == Main.myPlayer)
			{
				this.SendToSelf(packet);
				return;
			}
			this.SendToClient(packet, playerId);
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x00540CF8 File Offset: 0x0053EEF8
		private void SendData(ISocket socket, NetPacket packet)
		{
			if (Main.netMode == 0)
			{
				return;
			}
			packet.ShrinkToFit();
			try
			{
				Main.ActiveNetDiagnosticsUI.CountSentModuleMessage((int)packet.Id, packet.Length);
				socket.AsyncSend(packet.Buffer.Data, 0, packet.Length, new SocketSendCallback(NetManager.EmptyCallback), null);
			}
			catch
			{
			}
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x0001997E File Offset: 0x00017B7E
		private static void EmptyCallback(object state)
		{
		}

		// Token: 0x04001EED RID: 7917
		public static readonly NetManager Instance = new NetManager();

		// Token: 0x04001EEE RID: 7918
		private Dictionary<ushort, NetModule> _modules = new Dictionary<ushort, NetModule>();

		// Token: 0x04001EEF RID: 7919
		private ushort _moduleCount;

		// Token: 0x0200035D RID: 861
		private class PacketTypeStorage<T> where T : NetModule
		{
			// Token: 0x04001EF0 RID: 7920
			public static ushort Id;

			// Token: 0x04001EF1 RID: 7921
			public static T Module;
		}

		// Token: 0x0200035E RID: 862
		// (Invoke) Token: 0x060026B8 RID: 9912
		public delegate bool BroadcastCondition(int clientIndex);
	}
}
