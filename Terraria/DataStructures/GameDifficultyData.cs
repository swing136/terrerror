using System;
using Terraria.Testing;

namespace Terraria.DataStructures
{
	// Token: 0x02000A88 RID: 2696
	public static class GameDifficultyData
	{
		// Token: 0x040076A7 RID: 30375
		public static readonly GameDifficultyData.LinearCurve EnemyMaxLifeMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 4f)
		});

		// Token: 0x040076A8 RID: 30376
		public static readonly GameDifficultyData.LinearCurve EnemyDamageMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 3f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 5.3333335f)
		});

		// Token: 0x040076A9 RID: 30377
		public static readonly GameDifficultyData.LinearCurve HostileProjectileDamageMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 3f)
		});

		// Token: 0x040076AA RID: 30378
		public static readonly GameDifficultyData.LinearCurve KnockbackToEnemiesMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 0.8f)
		});

		// Token: 0x040076AB RID: 30379
		public static readonly GameDifficultyData.LinearCurve EnemyMoneyDropMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, 2.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 2.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 3.5f)
		});

		// Token: 0x040076AC RID: 30380
		public static readonly GameDifficultyData.LinearCurve TownNPCDamageMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 2f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, 1.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 2f)
		});

		// Token: 0x040076AD RID: 30381
		public static readonly GameDifficultyData.LinearCurve DebuffTimeMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, 2f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 2.5f)
		});

		// Token: 0x040076AE RID: 30382
		public static readonly GameDifficultyData.LinearCurve LightningPlayerDamageScaling = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.04f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 0.08f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 0.24f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 0.4f)
		});

		// Token: 0x040076AF RID: 30383
		public static readonly GameDifficultyData.LinearCurve NoDifficultyPlayerDamageScaling = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 1f)
		});

		// Token: 0x02000A89 RID: 2697
		public struct LinearCurve
		{
			// Token: 0x06004F66 RID: 20326 RVA: 0x006D60A0 File Offset: 0x006D42A0
			public LinearCurve(params GameDifficultyData.LinearCurve.Key[] keys)
			{
				this.keys = keys;
				float num = keys[0].input;
				for (int i = 1; i < keys.Length; i++)
				{
					float input = keys[i].input;
					Invariant.Assert(input >= num, "LinearCurve.keys must have ascending order inputs");
					num = input;
				}
			}

			// Token: 0x06004F67 RID: 20327 RVA: 0x006D60F0 File Offset: 0x006D42F0
			public float Sample(float value)
			{
				GameDifficultyData.LinearCurve.Key key = this.keys[0];
				GameDifficultyData.LinearCurve.Key key2 = key;
				for (int i = 0; i < this.keys.Length; i++)
				{
					key2 = this.keys[i];
					if (value <= key2.input)
					{
						break;
					}
					key = key2;
				}
				float num = key2.input - key.input;
				float num2 = key2.output - key.output;
				if (num == 0f)
				{
					return key.output;
				}
				return (value - key.input) * num2 / num + key.output;
			}

			// Token: 0x06004F68 RID: 20328 RVA: 0x006D617A File Offset: 0x006D437A
			public override string ToString()
			{
				return string.Join<GameDifficultyData.LinearCurve.Key>(", ", this.keys);
			}

			// Token: 0x040076B0 RID: 30384
			public readonly GameDifficultyData.LinearCurve.Key[] keys;

			// Token: 0x02000A8A RID: 2698
			public struct Key
			{
				// Token: 0x06004F69 RID: 20329 RVA: 0x006D618C File Offset: 0x006D438C
				public Key(float input, float output)
				{
					this.input = input;
					this.output = output;
				}

				// Token: 0x06004F6A RID: 20330 RVA: 0x006D619C File Offset: 0x006D439C
				public override string ToString()
				{
					return this.input + " -> " + this.output;
				}

				// Token: 0x040076B1 RID: 30385
				public readonly float input;

				// Token: 0x040076B2 RID: 30386
				public readonly float output;
			}
		}
	}
}
