using System;
using System.IO;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x02000730 RID: 1840
	public class BestiaryUnlocksTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x060039EE RID: 14830 RVA: 0x005FAAD9 File Offset: 0x005F8CD9
		public void Save(BinaryWriter writer)
		{
			this.Kills.Save(writer);
			this.Sights.Save(writer);
			this.Chats.Save(writer);
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x005FAAFF File Offset: 0x005F8CFF
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.Kills.Load(reader, gameVersionSaveWasMadeOn);
			this.Sights.Load(reader, gameVersionSaveWasMadeOn);
			this.Chats.Load(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x005FAB28 File Offset: 0x005F8D28
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.Kills.ValidateWorld(reader, gameVersionSaveWasMadeOn);
			this.Sights.ValidateWorld(reader, gameVersionSaveWasMadeOn);
			this.Chats.ValidateWorld(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x005FAB51 File Offset: 0x005F8D51
		public void Reset()
		{
			this.Kills.Reset();
			this.Sights.Reset();
			this.Chats.Reset();
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x005FAB74 File Offset: 0x005F8D74
		public void OnPlayerJoining(int playerIndex)
		{
			this.Kills.OnPlayerJoining(playerIndex);
			this.Sights.OnPlayerJoining(playerIndex);
			this.Chats.OnPlayerJoining(playerIndex);
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void FillBasedOnVersionBefore210()
		{
		}

		// Token: 0x040066E2 RID: 26338
		public NPCKillsTracker Kills = new NPCKillsTracker();

		// Token: 0x040066E3 RID: 26339
		public NPCWasNearPlayerTracker Sights = new NPCWasNearPlayerTracker();

		// Token: 0x040066E4 RID: 26340
		public NPCWasChatWithTracker Chats = new NPCWasChatWithTracker();
	}
}
