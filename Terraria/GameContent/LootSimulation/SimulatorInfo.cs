using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.LootSimulation
{
	// Token: 0x02000643 RID: 1603
	public class SimulatorInfo
	{
		// Token: 0x06003520 RID: 13600 RVA: 0x005E1548 File Offset: 0x005DF748
		public SimulatorInfo()
		{
			this.player = new Player();
			this._originalDayTimeCounter = Main.time;
			this._originalDayTimeFlag = Main.dayTime;
			this._originalPlayerPosition = this.player.position;
			this.runningExpertMode = false;
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x005E1594 File Offset: 0x005DF794
		public void ReturnToOriginalDaytime()
		{
			Main.dayTime = this._originalDayTimeFlag;
			Main.time = this._originalDayTimeCounter;
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x005E15AC File Offset: 0x005DF7AC
		public void AddItem(int itemId, int amount)
		{
			this.itemCounter.AddItem(itemId, amount, this.runningExpertMode);
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x005E15C1 File Offset: 0x005DF7C1
		public void ReturnToOriginalPlayerPosition()
		{
			this.player.position = this._originalPlayerPosition;
		}

		// Token: 0x04006514 RID: 25876
		public Player player;

		// Token: 0x04006515 RID: 25877
		private double _originalDayTimeCounter;

		// Token: 0x04006516 RID: 25878
		private bool _originalDayTimeFlag;

		// Token: 0x04006517 RID: 25879
		private Vector2 _originalPlayerPosition;

		// Token: 0x04006518 RID: 25880
		public bool runningExpertMode;

		// Token: 0x04006519 RID: 25881
		public LootSimulationItemCounter itemCounter;

		// Token: 0x0400651A RID: 25882
		public NPC npcVictim;
	}
}
