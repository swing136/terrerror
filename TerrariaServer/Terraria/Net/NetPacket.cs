using System;
using System.IO;
using Terraria.DataStructures;

namespace Terraria.Net
{
	// Token: 0x02000360 RID: 864
	public struct NetPacket
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060026BE RID: 9918 RVA: 0x00540D93 File Offset: 0x0053EF93
		// (set) Token: 0x060026BF RID: 9919 RVA: 0x00540D9B File Offset: 0x0053EF9B
		public int Length { get; private set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x00540DA4 File Offset: 0x0053EFA4
		public BinaryWriter Writer
		{
			get
			{
				return this.Buffer.Writer;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x00540DB1 File Offset: 0x0053EFB1
		public BinaryReader Reader
		{
			get
			{
				return this.Buffer.Reader;
			}
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x00540DC0 File Offset: 0x0053EFC0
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

		// Token: 0x060026C3 RID: 9923 RVA: 0x00540E47 File Offset: 0x0053F047
		public void Recycle()
		{
			this.Buffer.Recycle();
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x00540E54 File Offset: 0x0053F054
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

		// Token: 0x04001EF2 RID: 7922
		public const int HEADER_SIZE = 5;

		// Token: 0x04001EF3 RID: 7923
		public readonly ushort Id;

		// Token: 0x04001EF5 RID: 7925
		public readonly CachedBuffer Buffer;
	}
}
