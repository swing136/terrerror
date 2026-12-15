using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x02000905 RID: 2309
	public struct ParticleOrchestraSettings
	{
		// Token: 0x06004750 RID: 18256 RVA: 0x00684165 File Offset: 0x00682365
		public void Serialize(BinaryWriter writer)
		{
			writer.WriteVector2(this.PositionInWorld);
			writer.WriteVector2(this.MovementVector);
			writer.Write(this.UniqueInfoPiece);
			writer.Write(this.IndexOfPlayerWhoInvokedThis);
		}

		// Token: 0x06004751 RID: 18257 RVA: 0x00684197 File Offset: 0x00682397
		public void DeserializeFrom(BinaryReader reader)
		{
			this.PositionInWorld = reader.ReadVector2();
			this.MovementVector = reader.ReadVector2();
			this.UniqueInfoPiece = reader.ReadInt32();
			this.IndexOfPlayerWhoInvokedThis = reader.ReadByte();
		}

		// Token: 0x040071BC RID: 29116
		public Vector2 PositionInWorld;

		// Token: 0x040071BD RID: 29117
		public Vector2 MovementVector;

		// Token: 0x040071BE RID: 29118
		public int UniqueInfoPiece;

		// Token: 0x040071BF RID: 29119
		public byte IndexOfPlayerWhoInvokedThis;
	}
}
