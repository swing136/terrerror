using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;

namespace Terraria.UI
{
	// Token: 0x02000278 RID: 632
	[DebuggerDisplay("Snap Point - {Name} {Id}")]
	public class SnapPoint
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060020FF RID: 8447 RVA: 0x005393B1 File Offset: 0x005375B1
		// (set) Token: 0x06002100 RID: 8448 RVA: 0x005393B9 File Offset: 0x005375B9
		public int Id { get; private set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06002101 RID: 8449 RVA: 0x005393C2 File Offset: 0x005375C2
		// (set) Token: 0x06002102 RID: 8450 RVA: 0x005393CA File Offset: 0x005375CA
		public Vector2 Position { get; private set; }

		// Token: 0x06002103 RID: 8451 RVA: 0x005393D3 File Offset: 0x005375D3
		public SnapPoint(string name, int id, Vector2 anchor, Vector2 offset)
		{
			this.Name = name;
			this.Id = id;
			this._anchor = anchor;
			this._offset = offset;
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x005393F8 File Offset: 0x005375F8
		public void Calculate(UIElement element)
		{
			CalculatedStyle dimensions = element.GetDimensions();
			this.Position = dimensions.Position() + this._offset + this._anchor * new Vector2(dimensions.Width, dimensions.Height);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x00539445 File Offset: 0x00537645
		public void ThisIsAHackThatChangesTheSnapPointsInfo(Vector2 anchor, Vector2 offset, int id)
		{
			this._anchor = anchor;
			this._offset = offset;
			this.Id = id;
		}

		// Token: 0x04001A73 RID: 6771
		public string Name;

		// Token: 0x04001A76 RID: 6774
		private Vector2 _anchor;

		// Token: 0x04001A77 RID: 6775
		private Vector2 _offset;
	}
}
