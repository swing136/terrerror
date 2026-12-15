using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005B4 RID: 1460
	public class CustomFloatCondition : AchievementCondition
	{
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x005D4518 File Offset: 0x005D2718
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x005D4520 File Offset: 0x005D2720
		public float Value
		{
			get
			{
				return this._value;
			}
			set
			{
				float num = Utils.Clamp<float>(value, 0f, this._maxValue);
				if (this._tracker != null)
				{
					((ConditionFloatTracker)this._tracker).SetValue(num, true);
				}
				this._value = num;
				if (this._value == this._maxValue)
				{
					this.Complete();
				}
			}
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x005D4574 File Offset: 0x005D2774
		private CustomFloatCondition(string name, float maxValue) : base(name)
		{
			this._maxValue = maxValue;
			this._value = 0f;
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x005D458F File Offset: 0x005D278F
		public override void Clear()
		{
			this._value = 0f;
			base.Clear();
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x005D45A2 File Offset: 0x005D27A2
		public override void Load(JObject state)
		{
			base.Load(state);
			this._value = (float)state["Value"];
			if (this._tracker != null)
			{
				((ConditionFloatTracker)this._tracker).SetValue(this._value, false);
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x005D45E1 File Offset: 0x005D27E1
		protected override IAchievementTracker CreateAchievementTracker()
		{
			return new ConditionFloatTracker(this._maxValue);
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x005D45EE File Offset: 0x005D27EE
		public static AchievementCondition Create(string name, float maxValue)
		{
			return new CustomFloatCondition(name, maxValue);
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x005D45F7 File Offset: 0x005D27F7
		public override void Complete()
		{
			if (this._tracker != null)
			{
				((ConditionFloatTracker)this._tracker).SetValue(this._maxValue, true);
			}
			this._value = this._maxValue;
			base.Complete();
		}

		// Token: 0x04006386 RID: 25478
		[JsonProperty("Value")]
		private float _value;

		// Token: 0x04006387 RID: 25479
		private float _maxValue;
	}
}
