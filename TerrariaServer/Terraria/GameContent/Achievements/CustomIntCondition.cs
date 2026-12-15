using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005A8 RID: 1448
	public class CustomIntCondition : AchievementCondition
	{
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06003308 RID: 13064 RVA: 0x005D2926 File Offset: 0x005D0B26
		// (set) Token: 0x06003309 RID: 13065 RVA: 0x005D2930 File Offset: 0x005D0B30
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

		// Token: 0x0600330A RID: 13066 RVA: 0x005D2980 File Offset: 0x005D0B80
		private CustomIntCondition(string name, int maxValue) : base(name)
		{
			this._maxValue = maxValue;
			this._value = 0;
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x005D2997 File Offset: 0x005D0B97
		public override void Clear()
		{
			this._value = 0;
			base.Clear();
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x005D29A6 File Offset: 0x005D0BA6
		public override void Load(JObject state)
		{
			base.Load(state);
			this._value = (int)state["Value"];
			if (this._tracker != null)
			{
				((ConditionIntTracker)this._tracker).SetValue(this._value, false);
			}
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x005D29E4 File Offset: 0x005D0BE4
		protected override IAchievementTracker CreateAchievementTracker()
		{
			return new ConditionIntTracker(this._maxValue);
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x005D29F1 File Offset: 0x005D0BF1
		public static AchievementCondition Create(string name, int maxValue)
		{
			return new CustomIntCondition(name, maxValue);
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x005D29FA File Offset: 0x005D0BFA
		public override void Complete()
		{
			if (this._tracker != null)
			{
				((ConditionIntTracker)this._tracker).SetValue(this._maxValue, true);
			}
			this._value = this._maxValue;
			base.Complete();
		}

		// Token: 0x04006321 RID: 25377
		[JsonProperty("Value")]
		private int _value;

		// Token: 0x04006322 RID: 25378
		private int _maxValue;
	}
}
