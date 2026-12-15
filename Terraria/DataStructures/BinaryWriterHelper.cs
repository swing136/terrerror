using System;
using System.IO;

namespace Terraria.DataStructures
{
	// Token: 0x02000A8B RID: 2699
	public struct BinaryWriterHelper
	{
		// Token: 0x06004F6B RID: 20331 RVA: 0x006D61BE File Offset: 0x006D43BE
		public void ReservePointToFillLengthLaterByFilling6Bytes(BinaryWriter writer)
		{
			this._placeInWriter = writer.BaseStream.Position;
			writer.Write(0U);
			writer.Write(0);
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x006D61E0 File Offset: 0x006D43E0
		public void FillReservedPoint(BinaryWriter writer, ushort dataId)
		{
			long position = writer.BaseStream.Position;
			writer.BaseStream.Position = this._placeInWriter;
			long num = position - this._placeInWriter - 4L;
			writer.Write((int)num);
			writer.Write(dataId);
			writer.BaseStream.Position = position;
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x006D6234 File Offset: 0x006D4434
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

		// Token: 0x040076B3 RID: 30387
		private long _placeInWriter;
	}
}
