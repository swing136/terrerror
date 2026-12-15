using System;
using System.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000A71 RID: 2673
	public struct BinaryWriterHelper
	{
		// Token: 0x06004EE8 RID: 20200 RVA: 0x006D2981 File Offset: 0x006D0B81
		public void ReservePointToFillLengthLaterByFilling6Bytes(BinaryWriter writer)
		{
			this._placeInWriter = writer.BaseStream.Position;
			writer.Write(0U);
			writer.Write(0);
		}

		// Token: 0x06004EE9 RID: 20201 RVA: 0x006D29A4 File Offset: 0x006D0BA4
		public void FillReservedPoint(BinaryWriter writer, ushort dataId)
		{
			long position = writer.BaseStream.Position;
			writer.BaseStream.Position = this._placeInWriter;
			long num = position - this._placeInWriter - 4L;
			writer.Write((int)num);
			writer.Write(dataId);
			writer.BaseStream.Position = position;
		}

		// Token: 0x06004EEA RID: 20202 RVA: 0x006D29F8 File Offset: 0x006D0BF8
		public void FillOnlyIfThereIsLengthOrRevertToSavedPosition(BinaryWriter writer, ushort dataId, out bool wroteSomething)
		{
			wroteSomething = false;
			long position = writer.BaseStream.Position;
			writer.BaseStream.Position = this._placeInWriter;
			long num = position - this._placeInWriter - 4L;
			if (num == 0L)
			{
				return;
			}
			writer.Write((int)num);
			writer.Write(dataId);
			writer.BaseStream.Position = position;
			wroteSomething = true;
		}

		// Token: 0x0400765D RID: 30301
		private long _placeInWriter;
	}
}
