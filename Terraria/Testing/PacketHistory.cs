using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace Terraria.Testing
{
	// Token: 0x020002D6 RID: 726
	public class PacketHistory
	{
		// Token: 0x06002467 RID: 9319 RVA: 0x00003B7A File Offset: 0x00001D7A
		public PacketHistory(int historySize = 100, int bufferSize = 65535)
		{
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x005504BC File Offset: 0x0054E6BC
		[Conditional("DEBUG")]
		public void Record(byte[] buffer, int offset, int length)
		{
			length = Math.Max(0, length);
			PacketHistory.PacketView packetView = this.AppendPacket(length);
			Buffer.BlockCopy(buffer, offset, this._buffer, packetView.Offset, length);
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x005504F0 File Offset: 0x0054E6F0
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

		// Token: 0x0600246A RID: 9322 RVA: 0x00550554 File Offset: 0x0054E754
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

		// Token: 0x0600246B RID: 9323 RVA: 0x00550720 File Offset: 0x0054E920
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

		// Token: 0x0600246C RID: 9324 RVA: 0x0055078F File Offset: 0x0054E98F
		[Conditional("DEBUG")]
		private void InitializeBuffer(int historySize, int bufferSize)
		{
			this._packets = new PacketHistory.PacketView[historySize];
			this._buffer = new byte[bufferSize];
		}

		// Token: 0x04001E58 RID: 7768
		private byte[] _buffer;

		// Token: 0x04001E59 RID: 7769
		private PacketHistory.PacketView[] _packets;

		// Token: 0x04001E5A RID: 7770
		private int _bufferPosition;

		// Token: 0x04001E5B RID: 7771
		private int _historyPosition;

		// Token: 0x020002D7 RID: 727
		private struct PacketView
		{
			// Token: 0x0600246D RID: 9325 RVA: 0x005507A9 File Offset: 0x0054E9A9
			public PacketView(int offset, int length, DateTime time)
			{
				this.Offset = offset;
				this.Length = length;
				this.Time = time;
			}

			// Token: 0x04001E5C RID: 7772
			public static readonly PacketHistory.PacketView Empty = new PacketHistory.PacketView(0, 0, DateTime.Now);

			// Token: 0x04001E5D RID: 7773
			public readonly int Offset;

			// Token: 0x04001E5E RID: 7774
			public readonly int Length;

			// Token: 0x04001E5F RID: 7775
			public readonly DateTime Time;
		}
	}
}
