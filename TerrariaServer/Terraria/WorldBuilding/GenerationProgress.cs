using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200013F RID: 319
	public class GenerationProgress
	{
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x004F2DBC File Offset: 0x004F0FBC
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x004F2DD4 File Offset: 0x004F0FD4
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

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x004F2DEC File Offset: 0x004F0FEC
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x004F2DF4 File Offset: 0x004F0FF4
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

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x004F2E1D File Offset: 0x004F101D
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x004F2DFD File Offset: 0x004F0FFD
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

		// Token: 0x1700020D RID: 525
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x004F2E25 File Offset: 0x004F1025
		public double TotalWeightedProgress
		{
			set
			{
				this._totalWeightedProgress = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x004F2E2E File Offset: 0x004F102E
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

		// Token: 0x060018C7 RID: 6343 RVA: 0x004F2E66 File Offset: 0x004F1066
		public void Set(double value)
		{
			this.Value = value;
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x004F2E6F File Offset: 0x004F106F
		public void Set(double value, double min, double max)
		{
			this.Value = min + value * (max - min);
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x004F2E7E File Offset: 0x004F107E
		public void Start(double weight)
		{
			this.CurrentPassWeight = weight;
			this._value = 0.0;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x004F2E96 File Offset: 0x004F1096
		public void End()
		{
			this._totalWeightedProgress += this.CurrentPassWeight;
			this._value = 0.0;
		}

		// Token: 0x040014D1 RID: 5329
		private string _message = "";

		// Token: 0x040014D2 RID: 5330
		private double _value;

		// Token: 0x040014D3 RID: 5331
		private double _totalWeightedProgress;

		// Token: 0x040014D4 RID: 5332
		public double TotalWeight;

		// Token: 0x040014D5 RID: 5333
		public double CurrentPassWeight = 1.0;
	}
}
