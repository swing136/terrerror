using System;
using System.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000ADA RID: 2778
	public class CachedBuffer
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06005032 RID: 20530 RVA: 0x006D83BC File Offset: 0x006D65BC
		public int Length
		{
			get
			{
				return this.Data.Length;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06005033 RID: 20531 RVA: 0x006D83C6 File Offset: 0x006D65C6
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x06005034 RID: 20532 RVA: 0x006D83D0 File Offset: 0x006D65D0
		public CachedBuffer(byte[] data)
		{
			this.Data = data;
			this._memoryStream = new MemoryStream(data);
			this.Writer = new BinaryWriter(this._memoryStream);
			this.Reader = new BinaryReader(this._memoryStream);
		}

		// Token: 0x06005035 RID: 20533 RVA: 0x006D841F File Offset: 0x006D661F
		internal CachedBuffer Activate()
		{
			this._isActive = true;
			this._memoryStream.Position = 0L;
			return this;
		}

		// Token: 0x06005036 RID: 20534 RVA: 0x006D8436 File Offset: 0x006D6636
		public void Recycle()
		{
			if (this._isActive)
			{
				this._isActive = false;
				BufferPool.Recycle(this);
			}
		}

		// Token: 0x04007774 RID: 30580
		public readonly byte[] Data;

		// Token: 0x04007775 RID: 30581
		public readonly BinaryWriter Writer;

		// Token: 0x04007776 RID: 30582
		public readonly BinaryReader Reader;

		// Token: 0x04007777 RID: 30583
		private readonly MemoryStream _memoryStream;

		// Token: 0x04007778 RID: 30584
		private bool _isActive = true;
	}
}
