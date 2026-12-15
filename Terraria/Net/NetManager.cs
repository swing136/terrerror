using System;
using System.Collections.Generic;
using System.IO;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria.Net
{
	// Token: 0x02000382 RID: 898
	public class NetManager
	{
		// Token: 0x060028B3 RID: 10419 RVA: 0x0055CFB3 File Offset: 0x0055B1B3
		private NetManager()
		{
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x0055CFC8 File Offset: 0x0055B1C8
		public void Register<T>() where T : NetModule, new()
		{
			T t = Activator.CreateInstance<T>();
			NetManager.PacketTypeStorage<T>.Id = this._moduleCount;
			NetManager.PacketTypeStorage<T>.Module = t;
			this._modules[this._moduleCount] = t;
			this._moduleCount += 1;
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x0055D012 File Offset: 0x0055B212
		public NetModule GetModule<T>() where T : NetModule
		{
			return NetManager.PacketTypeStorage<T>.Module;
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x0055D01E File Offset: 0x0055B21E
		public ushort GetId<T>() where T : NetModule
		{
			return NetManager.PacketTypeStorage<T>.Id;
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x0055D025 File Offset: 0x0055B225
		public void Read(BinaryReader reader, int userId, int readLength)
		{
			this.Read(reader, userId, readLength, true);
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x0055D034 File Offset: 0x0055B234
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

		// Token: 0x060028B9 RID: 10425 RVA: 0x0055D07C File Offset: 0x0055B27C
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

		// Token: 0x060028BA RID: 10426 RVA: 0x0055D0D4 File Offset: 0x0055B2D4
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

		// Token: 0x060028BB RID: 10427 RVA: 0x0055D135 File Offset: 0x0055B335
		private void SendToSelf(NetPacket packet)
		{
			packet.Reader.BaseStream.Position = 3L;
			this.Read(packet.Reader, Main.myPlayer, packet.Length, false);
			packet.Recycle();
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x0055D16B File Offset: 0x0055B36B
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

		// Token: 0x060028BD RID: 10429 RVA: 0x0055D194 File Offset: 0x0055B394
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

		// Token: 0x060028BE RID: 10430 RVA: 0x0055D1BC File Offset: 0x0055B3BC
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

		// Token: 0x060028BF RID: 10431 RVA: 0x0055D1E6 File Offset: 0x0055B3E6
		public void SendToServer(NetPacket packet)
		{
			Invariant.Assert(!Main.dedServ, "Packets can only be sent to the server from a client.");
			this.SendData(Netplay.Connection.Socket, packet);
			packet.Recycle();
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x0055D212 File Offset: 0x0055B412
		public void SendToClient(NetPacket packet, int playerId)
		{
			Invariant.Assert(Main.dedServ, "Packets can only be sent to a client from a server.");
			if (Netplay.Clients[playerId].IsConnected())
			{
				this.SendData(Netplay.Clients[playerId].Socket, packet);
			}
			packet.Recycle();
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x0055D24B File Offset: 0x0055B44B
		public void SendToClientOrLoopback(NetPacket packet, int playerId)
		{
			if (Main.netMode == 0 && playerId == Main.myPlayer)
			{
				this.SendToSelf(packet);
				return;
			}
			this.SendToClient(packet, playerId);
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0055D26C File Offset: 0x0055B46C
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

		// Token: 0x060028C3 RID: 10435 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void EmptyCallback(object state)
		{
		}

		// Token: 0x04002055 RID: 8277
		public static readonly NetManager Instance = new NetManager();

		// Token: 0x04002056 RID: 8278
		private Dictionary<ushort, NetModule> _modules = new Dictionary<ushort, NetModule>();

		// Token: 0x04002057 RID: 8279
		private ushort _moduleCount;

		// Token: 0x02000383 RID: 899
		private class PacketTypeStorage<T> where T : NetModule
		{
			// Token: 0x04002058 RID: 8280
			public static ushort Id;

			// Token: 0x04002059 RID: 8281
			public static T Module;
		}

		// Token: 0x02000384 RID: 900
		// (Invoke) Token: 0x060028C7 RID: 10439
		public delegate bool BroadcastCondition(int clientIndex);
	}
}
