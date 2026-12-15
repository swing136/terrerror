using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B5 RID: 1461
	public class CustomIntCondition : AchievementCondition
	{
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06003311 RID: 13073 RVA: 0x005D462A File Offset: 0x005D282A
		// (set) Token: 0x06003312 RID: 13074 RVA: 0x005D4634 File Offset: 0x005D2834
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				int num = Utils.Clamp<int>(value, 0, this._maxValue);
				if (this._tracker != null)
				{
					((ConditionIntTracker)this._tracker).SetValue(num, true);
				}
				this._value = num;
				if (this._value == this._maxValue)
				{
					this.Complete();
				}
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x005D4684 File Offset: 0x005D2884
		private CustomIntCondition(string name, int maxValue) : base(name)
		{
			this._maxValue = maxValue;
			this._value = 0;
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x005D469B File Offset: 0x005D289B
		public override void Clear()
		{
			this._value = 0;
			base.Clear();
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x005D46AA File Offset: 0x005D28AA
		public override void Load(JObject state)
		{
			base.Load(state);
			this._value = (int)state["Value"];
			if (this._tracker != null)
			{
				((ConditionIntTracker)this._tracker).SetValue(this._value, false);
			}
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x005D46E8 File Offset: 0x005D28E8
		protected override IAchievementTracker CreateAchievementTracker()
		{
			return new ConditionIntTracker(this._maxValue);
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x005D46F5 File Offset: 0x005D28F5
		public static AchievementCondition Create(string name, int maxValue)
		{
			return new CustomIntCondition(name, maxValue);
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x005D46FE File Offset: 0x005D28FE
		public override void Complete()
		{
			if (this._tracker != null)
			{
				((ConditionIntTracker)this._tracker).SetValue(this._maxValue, true);
			}
			this._value = this._maxValue;
			base.Complete();
		}

		// Token: 0x04006388 RID: 25480
		[JsonProperty("Value")]
		private int _value;

		// Token: 0x04006389 RID: 25481
		private int _maxValue;
	}
}
