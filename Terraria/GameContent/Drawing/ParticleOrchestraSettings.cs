using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008DB RID: 2267
	public struct ParticleOrchestraSettings
	{
		// Token: 0x06004664 RID: 18020 RVA: 0x00665AD5 File Offset: 0x00663CD5
		public void Serialize(BinaryWriter writer)
		{
			writer.WriteVector2(this.PositionInWorld);
			writer.WriteVector2(this.MovementVector);
			writer.Write(this.UniqueInfoPiece);
			writer.Write(this.IndexOfPlayerWhoInvokedThis);
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x00665B07 File Offset: 0x00663D07
		public void DeserializeFrom(BinaryReader reader)
		{
			this.PositionInWorld = reader.ReadVector2();
			this.MovementVector = reader.ReadVector2();
			this.UniqueInfoPiece = reader.ReadInt32();
			this.IndexOfPlayerWhoInvokedThis = reader.ReadByte();
		}

		// Token: 0x04007079 RID: 28793
		public Vector2 PositionInWorld;

		// Token: 0x0400707A RID: 28794
		public Vector2 MovementVector;

		// Token: 0x0400707B RID: 28795
		public int UniqueInfoPiece;

		// Token: 0x0400707C RID: 28796
		public byte IndexOfPlayerWhoInvokedThis;
	}
}
