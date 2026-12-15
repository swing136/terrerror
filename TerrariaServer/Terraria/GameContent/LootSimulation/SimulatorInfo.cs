using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x0200078D RID: 1933
	public class SimulatorInfo
	{
		// Token: 0x06003F96 RID: 16278 RVA: 0x006359D0 File Offset: 0x00633BD0
		public SimulatorInfo()
		{
			this.player = new Player();
			this._originalDayTimeCounter = Main.time;
			this._originalDayTimeFlag = Main.dayTime;
			this._originalPlayerPosition = this.player.position;
			this.runningExpertMode = false;
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x00635A1C File Offset: 0x00633C1C
		public void ReturnToOriginalDaytime()
		{
			Main.dayTime = this._originalDayTimeFlag;
			Main.time = this._originalDayTimeCounter;
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x00635A34 File Offset: 0x00633C34
		public void AddItem(int itemId, int amount)
		{
			this.itemCounter.AddItem(itemId, amount, this.runningExpertMode);
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x00635A49 File Offset: 0x00633C49
		public void ReturnToOriginalPlayerPosition()
		{
			this.player.position = this._originalPlayerPosition;
		}

		// Token: 0x04006CFA RID: 27898
		public Player player;

		// Token: 0x04006CFB RID: 27899
		private double _originalDayTimeCounter;

		// Token: 0x04006CFC RID: 27900
		private bool _originalDayTimeFlag;

		// Token: 0x04006CFD RID: 27901
		private Vector2 _originalPlayerPosition;

		// Token: 0x04006CFE RID: 27902
		public bool runningExpertMode;

		// Token: 0x04006CFF RID: 27903
		public LootSimulationItemCounter itemCounter;

		// Token: 0x04006D00 RID: 27904
		public NPC npcVictim;
	}
}
