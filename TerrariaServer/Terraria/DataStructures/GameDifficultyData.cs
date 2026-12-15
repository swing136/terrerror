using System;
using Terraria.Testing;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7A RID: 2682
	public static class GameDifficultyData
	{
		// Token: 0x04007671 RID: 30321
		public static readonly GameDifficultyData.LinearCurve EnemyMaxLifeMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 4f)
		});

		// Token: 0x04007672 RID: 30322
		public static readonly GameDifficultyData.LinearCurve EnemyDamageMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 3f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 5.3333335f)
		});

		// Token: 0x04007673 RID: 30323
		public static readonly GameDifficultyData.LinearCurve HostileProjectileDamageMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 3f)
		});

		// Token: 0x04007674 RID: 30324
		public static readonly GameDifficultyData.LinearCurve KnockbackToEnemiesMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 0.8f)
		});

		// Token: 0x04007675 RID: 30325
		public static readonly GameDifficultyData.LinearCurve EnemyMoneyDropMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, 2.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 2.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 3.5f)
		});

		// Token: 0x04007676 RID: 30326
		public static readonly GameDifficultyData.LinearCurve TownNPCDamageMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 2f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, 1.5f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 2f)
		});

		// Token: 0x04007677 RID: 30327
		public static readonly GameDifficultyData.LinearCurve DebuffTimeMultiplier = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Expert, 2f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 2.5f)
		});

		// Token: 0x04007678 RID: 30328
		public static readonly GameDifficultyData.LinearCurve LightningPlayerDamageScaling = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 0.04f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Classic, 0.08f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 0.24f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Legendary, 0.4f)
		});

		// Token: 0x04007679 RID: 30329
		public static readonly GameDifficultyData.LinearCurve NoDifficultyPlayerDamageScaling = new GameDifficultyData.LinearCurve(new GameDifficultyData.LinearCurve.Key[]
		{
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Journey, 1f),
			new GameDifficultyData.LinearCurve.Key(GameDifficultyLevel.Master, 1f)
		});

		// Token: 0x02000A7B RID: 2683
		public struct LinearCurve
		{
			// Token: 0x06004F05 RID: 20229 RVA: 0x006D310C File Offset: 0x006D130C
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

			// Token: 0x06004F06 RID: 20230 RVA: 0x006D315C File Offset: 0x006D135C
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

			// Token: 0x06004F07 RID: 20231 RVA: 0x006D31E6 File Offset: 0x006D13E6
			public override string ToString()
			{
				return string.Join<GameDifficultyData.LinearCurve.Key>(", ", this.keys);
			}

			// Token: 0x0400767A RID: 30330
			public readonly GameDifficultyData.LinearCurve.Key[] keys;

			// Token: 0x02000A7C RID: 2684
			public struct Key
			{
				// Token: 0x06004F08 RID: 20232 RVA: 0x006D31F8 File Offset: 0x006D13F8
				public Key(float input, float output)
				{
					this.input = input;
					this.output = output;
				}

				// Token: 0x06004F09 RID: 20233 RVA: 0x006D3208 File Offset: 0x006D1408
				public override string ToString()
				{
					return this.input + " -> " + this.output;
				}

				// Token: 0x0400767B RID: 30331
				public readonly float input;

				// Token: 0x0400767C RID: 30332
				public readonly float output;
			}
		}
	}
}
