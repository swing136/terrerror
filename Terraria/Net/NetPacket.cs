using System;
using System.IO;
using Terraria.DataStructures;

namespace Terraria.Net
{
	// Token: 0x02000385 RID: 901
	public struct NetPacket
	{
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060028CA RID: 10442 RVA: 0x0055D2E8 File Offset: 0x0055B4E8
		// (set) Token: 0x060028CB RID: 10443 RVA: 0x0055D2F0 File Offset: 0x0055B4F0
		public int Length { get; private set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x0055D2F9 File Offset: 0x0055B4F9
		public BinaryWriter Writer
		{
			get
			{
				return this.Buffer.Writer;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x0055D306 File Offset: 0x0055B506
		public BinaryReader Reader
		{
			get
			{
				return this.Buffer.Reader;
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x0055D314 File Offset: 0x0055B514
		public NetPacket(ushort id, int size)
		{
			this = default(NetPacket);
			this.Id = id;
			this.Length = size + 5;
			if (this.Length > 65535)
			{
				throw new ArgumentOutOfRangeException("Tried to create a packet with length > " + ushort.MaxValue);
			}
			this.Buffer = BufferPool.Request(this.Length);
			this.Writer.Write((ushort)this.Length);
			this.Writer.Write(82);
			this.Writer.Write(id);
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x0055D39B File Offset: 0x0055B59B
		public void Recycle()
		{
			this.Buffer.Recycle();
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x0055D3A8 File Offset: 0x0055B5A8
		public void ShrinkToFit()
		{
			if (this.Length == (int)this.Writer.BaseStream.Position)
			{
				return;
			}
			if (this.Writer.BaseStream.Position > (long)this.Length)
			{
				throw new IndexOutOfRangeException("Overwrite on supplied Length. Consider letting Length default to max packet size if you don't know how long it will be");
			}
			this.Length = (int)this.Writer.BaseStream.Position;
			this.Writer.Seek(0, SeekOrigin.Begin);
			this.Writer.Write((ushort)this.Length);
			this.Writer.Seek(this.Length, SeekOrigin.Begin);
		}

		// Token: 0x0400205A RID: 8282
		public const int HEADER_SIZE = 5;

		// Token: 0x0400205B RID: 8283
		public readonly ushort Id;

		// Token: 0x0400205D RID: 8285
		public readonly CachedBuffer Buffer;
	}
}
