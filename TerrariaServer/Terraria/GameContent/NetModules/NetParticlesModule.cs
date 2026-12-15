using System;
using System.IO;
using Terraria.GameContent.Drawing;
using Terraria.Net;

namespace Terraria.GameContent.NetModules
{
	// Token: 0x02000783 RID: 1923
	public class NetParticlesModule : NetModule
	{
		// Token: 0x06003F67 RID: 16231 RVA: 0x00634D20 File Offset: 0x00632F20
		public static NetPacket Serialize(ParticleOrchestraType particleType, ParticleOrchestraSettings settings)
		{
			NetPacket result = NetModule.CreatePacket<NetParticlesModule>(22);
			result.Writer.Write((byte)particleType);
			settings.Serialize(result.Writer);
			return result;
		}

		// Token: 0x06003F68 RID: 16232 RVA: 0x00634D54 File Offset: 0x00632F54
		public override bool Deserialize(BinaryReader reader, int userId)
		{
			ParticleOrchestraType particleOrchestraType = (ParticleOrchestraType)reader.ReadByte();
			ParticleOrchestraSettings settings = default(ParticleOrchestraSettings);
			settings.DeserializeFrom(reader);
			if (Main.netMode == 2)
			{
				NetManager.Instance.Broadcast(NetParticlesModule.Serialize(particleOrchestraType, settings), userId);
			}
			else
			{
				ParticleOrchestrator.SpawnParticlesDirect(particleOrchestraType, settings);
			}
			return true;
		}
	}
}
