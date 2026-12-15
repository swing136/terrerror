using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000237 RID: 567
	[DebuggerDisplay("Snap Point - {Name} {Id}")]
	public class SnapPoint
	{
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0051ED9D File Offset: 0x0051CF9D
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x0051EDA5 File Offset: 0x0051CFA5
		public int Id { get; private set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0051EDAE File Offset: 0x0051CFAE
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x0051EDB6 File Offset: 0x0051CFB6
		public Vector2 Position { get; private set; }

		// Token: 0x06001E22 RID: 7714 RVA: 0x0051EDBF File Offset: 0x0051CFBF
		public SnapPoint(string name, int id, Vector2 anchor, Vector2 offset)
		{
			this.Name = name;
			this.Id = id;
			this._anchor = anchor;
			this._offset = offset;
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x0051EDE4 File Offset: 0x0051CFE4
		public void Calculate(UIElement element)
		{
			CalculatedStyle dimensions = element.GetDimensions();
			this.Position = dimensions.Position() + this._offset + this._anchor * new Vector2(dimensions.Width, dimensions.Height);
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x0051EE31 File Offset: 0x0051D031
		public void ThisIsAHackThatChangesTheSnapPointsInfo(Vector2 anchor, Vector2 offset, int id)
		{
			this._anchor = anchor;
			this._offset = offset;
			this.Id = id;
		}

		// Token: 0x04001887 RID: 6279
		public string Name;

		// Token: 0x0400188A RID: 6282
		private Vector2 _anchor;

		// Token: 0x0400188B RID: 6283
		private Vector2 _offset;
	}
}
