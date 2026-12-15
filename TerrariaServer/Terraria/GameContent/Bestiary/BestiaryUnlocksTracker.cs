using System;
using System.IO;

namespace Terraria.GameContent.Bestiary
{
	// Token: 0x020009B1 RID: 2481
	public class BestiaryUnlocksTracker : IPersistentPerWorldContent, IOnPlayerJoining
	{
		// Token: 0x06004B68 RID: 19304 RVA: 0x006BAB69 File Offset: 0x006B8D69
		public void Save(BinaryWriter writer)
		{
			this.Kills.Save(writer);
			this.Sights.Save(writer);
			this.Chats.Save(writer);
		}

		// Token: 0x06004B69 RID: 19305 RVA: 0x006BAB8F File Offset: 0x006B8D8F
		public void Load(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.Kills.Load(reader, gameVersionSaveWasMadeOn);
			this.Sights.Load(reader, gameVersionSaveWasMadeOn);
			this.Chats.Load(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x06004B6A RID: 19306 RVA: 0x006BABB8 File Offset: 0x006B8DB8
		public void ValidateWorld(BinaryReader reader, int gameVersionSaveWasMadeOn)
		{
			this.Kills.ValidateWorld(reader, gameVersionSaveWasMadeOn);
			this.Sights.ValidateWorld(reader, gameVersionSaveWasMadeOn);
			this.Chats.ValidateWorld(reader, gameVersionSaveWasMadeOn);
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x006BABE1 File Offset: 0x006B8DE1
		public void Reset()
		{
			this.Kills.Reset();
			this.Sights.Reset();
			this.Chats.Reset();
		}

		// Token: 0x06004B6C RID: 19308 RVA: 0x006BAC04 File Offset: 0x006B8E04
		public void OnPlayerJoining(int playerIndex)
		{
			this.Kills.OnPlayerJoining(playerIndex);
			this.Sights.OnPlayerJoining(playerIndex);
			this.Chats.OnPlayerJoining(playerIndex);
		}

		// Token: 0x06004B6D RID: 19309 RVA: 0x0001997E File Offset: 0x00017B7E
		public void FillBasedOnVersionBefore210()
		{
		}

		// Token: 0x040073E4 RID: 29668
		public NPCKillsTracker Kills = new NPCKillsTracker();

		// Token: 0x040073E5 RID: 29669
		public NPCWasNearPlayerTracker Sights = new NPCWasNearPlayerTracker();

		// Token: 0x040073E6 RID: 29670
		public NPCWasChatWithTracker Chats = new NPCWasChatWithTracker();
	}
}
