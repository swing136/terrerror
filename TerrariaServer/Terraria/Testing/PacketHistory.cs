using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace Terraria.Testing
{
	// Token: 0x02000272 RID: 626
	public class PacketHistory
	{
		// Token: 0x06001FD6 RID: 8150 RVA: 0x00003B7A File Offset: 0x00001D7A
		public PacketHistory(int historySize = 100, int bufferSize = 65535)
		{
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x005264B4 File Offset: 0x005246B4
		[Conditional("DEBUG")]
		public void Record(byte[] buffer, int offset, int length)
		{
			length = Math.Max(0, length);
			PacketHistory.PacketView packetView = this.AppendPacket(length);
			Buffer.BlockCopy(buffer, offset, this._buffer, packetView.Offset, length);
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x005264E8 File Offset: 0x005246E8
		private PacketHistory.PacketView AppendPacket(int size)
		{
			int num = this._bufferPosition;
			if (num + size > this._buffer.Length)
			{
				num = 0;
			}
			PacketHistory.PacketView packetView = new PacketHistory.PacketView(num, size, DateTime.Now);
			this._packets[this._historyPosition] = packetView;
			this._historyPosition = (this._historyPosition + 1) % this._packets.Length;
			this._bufferPosition = num + size;
			return packetView;
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x0052654C File Offset: 0x0052474C
		[Conditional("DEBUG")]
		public void Dump(string reason)
		{
			byte[] dst = new byte[this._buffer.Length];
			Buffer.BlockCopy(this._buffer, this._bufferPosition, dst, 0, this._buffer.Length - this._bufferPosition);
			Buffer.BlockCopy(this._buffer, 0, dst, this._buffer.Length - this._bufferPosition, this._bufferPosition);
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			for (int i = 0; i < this._packets.Length; i++)
			{
				PacketHistory.PacketView packetView = this._packets[(i + this._historyPosition) % this._packets.Length];
				if (packetView.Offset != 0 || packetView.Length != 0)
				{
					stringBuilder.Append(string.Format("Packet {0} [Assumed MessageID: {4}, Size: {2}, Buffer Position: {1}, Timestamp: {3:G}]\r\n", new object[]
					{
						num++,
						packetView.Offset,
						packetView.Length,
						packetView.Time,
						this._buffer[packetView.Offset]
					}));
					for (int j = 0; j < packetView.Length; j++)
					{
						stringBuilder.Append(this._buffer[packetView.Offset + j].ToString("X2") + " ");
						if (j % 16 == 15 && j != this._packets.Length - 1)
						{
							stringBuilder.Append("\r\n");
						}
					}
					stringBuilder.Append("\r\n\r\n");
				}
			}
			stringBuilder.Append(reason);
			Directory.CreateDirectory(Path.Combine(Main.SavePath, "NetDump"));
			File.WriteAllText(Path.Combine(Main.SavePath, "NetDump", this.CreateDumpFileName()), stringBuilder.ToString());
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x00526718 File Offset: 0x00524918
		private string CreateDumpFileName()
		{
			DateTime dateTime = DateTime.Now.ToLocalTime();
			return string.Format("Net_{0}_{1}_{2}_{3}.txt", new object[]
			{
				Main.dedServ ? "TerrariaServer" : "Terraria",
				Main.versionNumber,
				dateTime.ToString("MM-dd-yy_HH-mm-ss-ffff", CultureInfo.InvariantCulture),
				Thread.CurrentThread.ManagedThreadId
			});
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x00526787 File Offset: 0x00524987
		[Conditional("DEBUG")]
		private void InitializeBuffer(int historySize, int bufferSize)
		{
			this._packets = new PacketHistory.PacketView[historySize];
			this._buffer = new byte[bufferSize];
		}

		// Token: 0x04001B18 RID: 6936
		private byte[] _buffer;

		// Token: 0x04001B19 RID: 6937
		private PacketHistory.PacketView[] _packets;

		// Token: 0x04001B1A RID: 6938
		private int _bufferPosition;

		// Token: 0x04001B1B RID: 6939
		private int _historyPosition;

		// Token: 0x02000273 RID: 627
		private struct PacketView
		{
			// Token: 0x06001FDC RID: 8156 RVA: 0x005267A1 File Offset: 0x005249A1
			public PacketView(int offset, int length, DateTime time)
			{
				this.Offset = offset;
				this.Length = length;
				this.Time = time;
			}

			// Token: 0x04001B1C RID: 6940
			public static readonly PacketHistory.PacketView Empty = new PacketHistory.PacketView(0, 0, DateTime.Now);

			// Token: 0x04001B1D RID: 6941
			public readonly int Offset;

			// Token: 0x04001B1E RID: 6942
			public readonly int Length;

			// Token: 0x04001B1F RID: 6943
			public readonly DateTime Time;
		}
	}
}
