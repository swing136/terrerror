using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000C5 RID: 197
	public class MeshContent : NodeContent
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x00017704 File Offset: 0x00016B04
		public MeshContent()
		{
			this.geometry = new GeometryContentCollection(this);
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00017730 File Offset: 0x00016B30
		public PositionCollection Positions
		{
			get
			{
				return this.positions;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00017744 File Offset: 0x00016B44
		[ContentSerializer(Optional = true)]
		public GeometryContentCollection Geometry
		{
			get
			{
				return this.geometry;
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00017758 File Offset: 0x00016B58
		internal bool GeometryContainsChannel(string channel)
		{
			if (string.IsNullOrEmpty(channel))
			{
				throw new ArgumentNullException("channel");
			}
			foreach (GeometryContent geometryContent in this.Geometry)
			{
				if (geometryContent.Vertices.Channels.Contains(channel))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000276 RID: 630
		private PositionCollection positions = new PositionCollection();

		// Token: 0x04000277 RID: 631
		private GeometryContentCollection geometry;
	}
}
