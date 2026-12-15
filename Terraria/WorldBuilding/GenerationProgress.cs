using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001A1 RID: 417
	public class GenerationProgress
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x00527718 File Offset: 0x00525918
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x00527730 File Offset: 0x00525930
		public string Message
		{
			get
			{
				return string.Format(this._message, this.Value);
			}
			set
			{
				this._message = value.Replace("%", "{0:0.0%}");
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x00527748 File Offset: 0x00525948
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x00527750 File Offset: 0x00525950
		public string MessageNoFormatting
		{
			get
			{
				return this._message;
			}
			set
			{
				this._message = value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x00527779 File Offset: 0x00525979
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x00527759 File Offset: 0x00525959
		public double Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = Utils.Clamp<double>(value, 0.0, 1.0);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x00527781 File Offset: 0x00525981
		public double TotalWeightedProgress
		{
			set
			{
				this._totalWeightedProgress = value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x0052778A File Offset: 0x0052598A
		public double TotalProgress
		{
			get
			{
				if (this.TotalWeight == 0.0)
				{
					return 0.0;
				}
				return (this.Value * this.CurrentPassWeight + this._totalWeightedProgress) / this.TotalWeight;
			}
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x005277C2 File Offset: 0x005259C2
		public void Set(double value)
		{
			this.Value = value;
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x005277CB File Offset: 0x005259CB
		public void Set(double value, double min, double max)
		{
			this.Value = min + value * (max - min);
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x005277DA File Offset: 0x005259DA
		public void Start(double weight)
		{
			this.CurrentPassWeight = weight;
			this._value = 0.0;
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x005277F2 File Offset: 0x005259F2
		public void End()
		{
			this._totalWeightedProgress += this.CurrentPassWeight;
			this._value = 0.0;
		}

		// Token: 0x040017B6 RID: 6070
		private string _message = "";

		// Token: 0x040017B7 RID: 6071
		private double _value;

		// Token: 0x040017B8 RID: 6072
		private double _totalWeightedProgress;

		// Token: 0x040017B9 RID: 6073
		public double TotalWeight;

		// Token: 0x040017BA RID: 6074
		public double CurrentPassWeight = 1.0;
	}
}
