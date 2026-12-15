using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Terraria.Achievements;

namespace Terraria.GameContent.Achievements
{
	// Token: 0x020005A7 RID: 1447
	public class CustomFloatCondition : AchievementCondition
	{
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06003300 RID: 13056 RVA: 0x005D2814 File Offset: 0x005D0A14
		// (set) Token: 0x06003301 RID: 13057 RVA: 0x005D281C File Offset: 0x005D0A1C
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

		// Token: 0x06003302 RID: 13058 RVA: 0x005D2870 File Offset: 0x005D0A70
		private CustomFloatCondition(string name, float maxValue) : base(name)
		{
			this._maxValue = maxValue;
			this._value = 0f;
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x005D288B File Offset: 0x005D0A8B
		public override void Clear()
		{
			this._value = 0f;
			base.Clear();
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x005D289E File Offset: 0x005D0A9E
		public override void Load(JObject state)
		{
			base.Load(state);
			this._value = (float)state["Value"];
			if (this._tracker != null)
			{
				((ConditionFloatTracker)this._tracker).SetValue(this._value, false);
			}
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x005D28DD File Offset: 0x005D0ADD
		protected override IAchievementTracker CreateAchievementTracker()
		{
			return new ConditionFloatTracker(this._maxValue);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x005D28EA File Offset: 0x005D0AEA
		public static AchievementCondition Create(string name, float maxValue)
		{
			return new CustomFloatCondition(name, maxValue);
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x005D28F3 File Offset: 0x005D0AF3
		public override void Complete()
		{
			if (this._tracker != null)
			{
				((ConditionFloatTracker)this._tracker).SetValue(this._maxValue, true);
			}
			this._value = this._maxValue;
			base.Complete();
		}

		// Token: 0x0400631F RID: 25375
		[JsonProperty("Value")]
		private float _value;

		// Token: 0x04006320 RID: 25376
		private float _maxValue;
	}
}
