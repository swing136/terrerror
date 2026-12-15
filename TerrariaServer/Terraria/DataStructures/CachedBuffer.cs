using System;
using System.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD9 RID: 2777
	public class CachedBuffer
	{
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06005029 RID: 20521 RVA: 0x006D6690 File Offset: 0x006D4890
		public int Length
		{
			get
			{
				return this.Data.Length;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x0600502A RID: 20522 RVA: 0x006D669A File Offset: 0x006D489A
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x0600502B RID: 20523 RVA: 0x006D66A4 File Offset: 0x006D48A4
		public CachedBuffer(byte[] data)
		{
			this.Data = data;
			this._memoryStream = new MemoryStream(data);
			this.Writer = new BinaryWriter(this._memoryStream);
			this.Reader = new BinaryReader(this._memoryStream);
		}

		// Token: 0x0600502C RID: 20524 RVA: 0x006D66F3 File Offset: 0x006D48F3
		internal CachedBuffer Activate()
		{
			this._isActive = true;
			this._memoryStream.Position = 0L;
			return this;
		}

		// Token: 0x0600502D RID: 20525 RVA: 0x006D670A File Offset: 0x006D490A
		public void Recycle()
		{
			if (this._isActive)
			{
				this._isActive = false;
				BufferPool.Recycle(this);
			}
		}

		// Token: 0x0400776D RID: 30573
		public readonly byte[] Data;

		// Token: 0x0400776E RID: 30574
		public readonly BinaryWriter Writer;

		// Token: 0x0400776F RID: 30575
		public readonly BinaryReader Reader;

		// Token: 0x04007770 RID: 30576
		private readonly MemoryStream _memoryStream;

		// Token: 0x04007771 RID: 30577
		private bool _isActive = true;
	}
}
