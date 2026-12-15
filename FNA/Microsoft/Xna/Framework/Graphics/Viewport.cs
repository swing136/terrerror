using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000E0 RID: 224
	[Serializable]
	public struct Viewport
	{
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x000357BF File Offset: 0x000339BF
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x000357CC File Offset: 0x000339CC
		public int Height
		{
			get
			{
				return this.viewport.h;
			}
			set
			{
				this.viewport.h = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x000357DA File Offset: 0x000339DA
		// (set) Token: 0x060015AB RID: 5547 RVA: 0x000357E7 File Offset: 0x000339E7
		public float MaxDepth
		{
			get
			{
				return this.viewport.maxDepth;
			}
			set
			{
				this.viewport.maxDepth = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x000357F5 File Offset: 0x000339F5
		// (set) Token: 0x060015AD RID: 5549 RVA: 0x00035802 File Offset: 0x00033A02
		public float MinDepth
		{
			get
			{
				return this.viewport.minDepth;
			}
			set
			{
				this.viewport.minDepth = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x00035810 File Offset: 0x00033A10
		// (set) Token: 0x060015AF RID: 5551 RVA: 0x0003581D File Offset: 0x00033A1D
		public int Width
		{
			get
			{
				return this.viewport.w;
			}
			set
			{
				this.viewport.w = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x0003582B File Offset: 0x00033A2B
		// (set) Token: 0x060015B1 RID: 5553 RVA: 0x00035838 File Offset: 0x00033A38
		public int Y
		{
			get
			{
				return this.viewport.y;
			}
			set
			{
				this.viewport.y = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00035846 File Offset: 0x00033A46
		// (set) Token: 0x060015B3 RID: 5555 RVA: 0x00035853 File Offset: 0x00033A53
		public int X
		{
			get
			{
				return this.viewport.x;
			}
			set
			{
				this.viewport.x = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00035861 File Offset: 0x00033A61
		public float AspectRatio
		{
			get
			{
				if (this.viewport.h != 0 && this.viewport.w != 0)
				{
					return (float)this.viewport.w / (float)this.viewport.h;
				}
				return 0f;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060015B5 RID: 5557 RVA: 0x0003589C File Offset: 0x00033A9C
		// (set) Token: 0x060015B6 RID: 5558 RVA: 0x000358D0 File Offset: 0x00033AD0
		public Rectangle Bounds
		{
			get
			{
				return new Rectangle(this.viewport.x, this.viewport.y, this.viewport.w, this.viewport.h);
			}
			set
			{
				this.viewport.x = value.X;
				this.viewport.y = value.Y;
				this.viewport.w = value.Width;
				this.viewport.h = value.Height;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x00035921 File Offset: 0x00033B21
		public Rectangle TitleSafeArea
		{
			get
			{
				return this.Bounds;
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x0003592C File Offset: 0x00033B2C
		public Viewport(int x, int y, int width, int height)
		{
			this.viewport.x = x;
			this.viewport.y = y;
			this.viewport.w = width;
			this.viewport.h = height;
			this.viewport.minDepth = 0f;
			this.viewport.maxDepth = 1f;
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x0003598C File Offset: 0x00033B8C
		public Viewport(Rectangle bounds)
		{
			this.viewport.x = bounds.X;
			this.viewport.y = bounds.Y;
			this.viewport.w = bounds.Width;
			this.viewport.h = bounds.Height;
			this.viewport.minDepth = 0f;
			this.viewport.maxDepth = 1f;
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x00035A00 File Offset: 0x00033C00
		public Vector3 Project(Vector3 source, Matrix projection, Matrix view, Matrix world)
		{
			Matrix matrix = Matrix.Multiply(Matrix.Multiply(world, view), projection);
			Vector3 vector = Vector3.Transform(source, matrix);
			float num = source.X * matrix.M14 + source.Y * matrix.M24 + source.Z * matrix.M34 + matrix.M44;
			if (!MathHelper.WithinEpsilon(num, 1f))
			{
				vector.X /= num;
				vector.Y /= num;
				vector.Z /= num;
			}
			vector.X = (vector.X + 1f) * 0.5f * (float)this.Width + (float)this.X;
			vector.Y = (-vector.Y + 1f) * 0.5f * (float)this.Height + (float)this.Y;
			vector.Z = vector.Z * (this.MaxDepth - this.MinDepth) + this.MinDepth;
			return vector;
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00035B08 File Offset: 0x00033D08
		public Vector3 Unproject(Vector3 source, Matrix projection, Matrix view, Matrix world)
		{
			Matrix matrix = Matrix.Invert(Matrix.Multiply(Matrix.Multiply(world, view), projection));
			source.X = (source.X - (float)this.X) / (float)this.Width * 2f - 1f;
			source.Y = -((source.Y - (float)this.Y) / (float)this.Height * 2f - 1f);
			source.Z = (source.Z - this.MinDepth) / (this.MaxDepth - this.MinDepth);
			Vector3 vector = Vector3.Transform(source, matrix);
			float num = source.X * matrix.M14 + source.Y * matrix.M24 + source.Z * matrix.M34 + matrix.M44;
			if (!MathHelper.WithinEpsilon(num, 1f))
			{
				vector.X /= num;
				vector.Y /= num;
				vector.Z /= num;
			}
			return vector;
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00035C14 File Offset: 0x00033E14
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{X:",
				this.viewport.x.ToString(),
				" Y:",
				this.viewport.y.ToString(),
				" Width:",
				this.viewport.w.ToString(),
				" Height:",
				this.viewport.h.ToString(),
				" MinDepth:",
				this.viewport.minDepth.ToString(),
				" MaxDepth:",
				this.viewport.maxDepth.ToString(),
				"}"
			});
		}

		// Token: 0x04000A8A RID: 2698
		internal FNA3D.FNA3D_Viewport viewport;
	}
}
