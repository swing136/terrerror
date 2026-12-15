using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x0200045E RID: 1118
	public class VertexStrip
	{
		// Token: 0x06002B9B RID: 11163 RVA: 0x00596899 File Offset: 0x00594A99
		public void Reset(int expectedVertexCount = 0)
		{
			this._vertexAmountCurrentlyMaintained = 0;
			this._indicesAmountCurrentlyMaintained = 0;
			if (this._vertices.Length < expectedVertexCount)
			{
				Array.Resize<VertexStrip.CustomVertexInfo>(ref this._vertices, expectedVertexCount);
			}
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x005968C0 File Offset: 0x00594AC0
		public void PrepareStrip(Vector2[] positions, float[] rotations, VertexStrip.StripColorFunction colorFunction, VertexStrip.StripHalfWidthFunction widthFunction, Vector2 offsetForAllPositions = default(Vector2), int? expectedVertexPairsAmount = null, bool includeBacksides = false)
		{
			int num = positions.Length;
			this.Reset(num * 2);
			int num2 = num;
			if (expectedVertexPairsAmount != null)
			{
				num2 = expectedVertexPairsAmount.Value;
			}
			int num3 = 0;
			while (num3 < num && !(positions[num3] == Vector2.Zero))
			{
				Vector2 pos = positions[num3] + offsetForAllPositions;
				float rot = MathHelper.WrapAngle(rotations[num3]);
				float progressOnStrip = (float)num3 / (float)(num2 - 1);
				this.AddVertexPair(colorFunction, widthFunction, pos, rot, progressOnStrip);
				num3++;
			}
			this.PrepareIndices(includeBacksides);
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x00596944 File Offset: 0x00594B44
		public void PrepareStripWithProceduralPadding(Vector2[] positions, float[] rotations, VertexStrip.StripColorFunction colorFunction, VertexStrip.StripHalfWidthFunction widthFunction, Vector2 offsetForAllPositions = default(Vector2), bool includeBacksides = false, bool tryStoppingOddBug = true)
		{
			this._temporaryPositionsCache.Clear();
			this._temporaryRotationsCache.Clear();
			int num = 0;
			while (num < positions.Length && !(positions[num] == Vector2.Zero))
			{
				Vector2 vector = positions[num];
				float num2 = MathHelper.WrapAngle(rotations[num]);
				this._temporaryPositionsCache.Add(vector);
				this._temporaryRotationsCache.Add(num2);
				if (num + 1 < positions.Length && positions[num + 1] != Vector2.Zero)
				{
					Vector2 vector2 = positions[num + 1];
					float num3 = MathHelper.WrapAngle(rotations[num + 1]);
					int num4 = (int)(Math.Abs(MathHelper.WrapAngle(num3 - num2)) / 0.2617994f);
					if (num4 != 0)
					{
						float num5 = vector.Distance(vector2);
						Vector2 value = vector + num2.ToRotationVector2() * num5;
						Vector2 value2 = vector2 + num3.ToRotationVector2() * -num5;
						int num6 = num4 + 2;
						float num7 = 1f / (float)num6;
						Vector2 target = vector;
						for (float num8 = num7; num8 < 1f; num8 += num7)
						{
							Vector2 vector3 = Vector2.CatmullRom(value, vector, vector2, value2, num8);
							float num9 = MathHelper.WrapAngle(vector3.DirectionTo(target).ToRotation());
							if (float.IsNaN(num9))
							{
								num9 = this._temporaryRotationsCache.Last<float>();
							}
							this._temporaryPositionsCache.Add(vector3);
							this._temporaryRotationsCache.Add(num9);
							target = vector3;
						}
					}
				}
				num++;
			}
			this.Reset(this._temporaryPositionsCache.Count * 2);
			int count = this._temporaryPositionsCache.Count;
			Vector2 zero = Vector2.Zero;
			int num10 = 0;
			while (num10 < count && (!tryStoppingOddBug || !(this._temporaryPositionsCache[num10] == zero)))
			{
				Vector2 pos = this._temporaryPositionsCache[num10] + offsetForAllPositions;
				float rot = this._temporaryRotationsCache[num10];
				float progressOnStrip = (float)num10 / (float)(count - 1);
				this.AddVertexPair(colorFunction, widthFunction, pos, rot, progressOnStrip);
				num10++;
			}
			this.PrepareIndices(includeBacksides);
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x00596B64 File Offset: 0x00594D64
		public void PrepareIndices(bool includeBacksides)
		{
			int num = this._vertexAmountCurrentlyMaintained / 2 - 1;
			int num2 = 6 + includeBacksides.ToInt() * 6;
			int num3 = num * num2;
			this._indicesAmountCurrentlyMaintained = num3;
			if (this._indices.Length < num3)
			{
				Array.Resize<short>(ref this._indices, num3);
			}
			short num4 = 0;
			while ((int)num4 < num)
			{
				short num5 = (short)((int)num4 * num2);
				int num6 = (int)(num4 * 2);
				this._indices[(int)num5] = (short)num6;
				this._indices[(int)(num5 + 1)] = (short)(num6 + 1);
				this._indices[(int)(num5 + 2)] = (short)(num6 + 2);
				this._indices[(int)(num5 + 3)] = (short)(num6 + 2);
				this._indices[(int)(num5 + 4)] = (short)(num6 + 1);
				this._indices[(int)(num5 + 5)] = (short)(num6 + 3);
				if (includeBacksides)
				{
					this._indices[(int)(num5 + 6)] = (short)(num6 + 2);
					this._indices[(int)(num5 + 7)] = (short)(num6 + 1);
					this._indices[(int)(num5 + 8)] = (short)num6;
					this._indices[(int)(num5 + 9)] = (short)(num6 + 2);
					this._indices[(int)(num5 + 10)] = (short)(num6 + 3);
					this._indices[(int)(num5 + 11)] = (short)(num6 + 1);
				}
				num4 += 1;
			}
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x00596C88 File Offset: 0x00594E88
		public void AddVertexPair(VertexStrip.StripColorFunction colorFunction, VertexStrip.StripHalfWidthFunction widthFunction, Vector2 pos, float rot, float progressOnStrip)
		{
			Color vertexColor = colorFunction(progressOnStrip);
			float scaleFactor = widthFunction(progressOnStrip);
			Vector2 value = MathHelper.WrapAngle(rot - 1.5707964f).ToRotationVector2() * scaleFactor;
			this.AddVertexPair(pos + value, pos - value, progressOnStrip, vertexColor);
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x00596CD8 File Offset: 0x00594ED8
		public void AddVertexPair(Vector2 a, Vector2 b, Vector3 uvA, Vector3 uvB, Color vertexColor)
		{
			while (this._vertexAmountCurrentlyMaintained + 1 >= this._vertices.Length)
			{
				Array.Resize<VertexStrip.CustomVertexInfo>(ref this._vertices, this._vertices.Length * 2);
			}
			Vector2.Distance(a, b);
			this._vertices[this._vertexAmountCurrentlyMaintained].Position = a;
			this._vertices[this._vertexAmountCurrentlyMaintained + 1].Position = b;
			this._vertices[this._vertexAmountCurrentlyMaintained].TexCoord = uvA;
			this._vertices[this._vertexAmountCurrentlyMaintained + 1].TexCoord = uvB;
			this._vertices[this._vertexAmountCurrentlyMaintained].Color = vertexColor;
			this._vertices[this._vertexAmountCurrentlyMaintained + 1].Color = vertexColor;
			this._vertexAmountCurrentlyMaintained += 2;
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x00596DB8 File Offset: 0x00594FB8
		public void AddVertexPair(Vector2 a, Vector2 b, float uv_x, Color vertexColor)
		{
			while (this._vertexAmountCurrentlyMaintained + 1 >= this._vertices.Length)
			{
				Array.Resize<VertexStrip.CustomVertexInfo>(ref this._vertices, this._vertices.Length * 2);
			}
			float num = Vector2.Distance(a, b);
			this._vertices[this._vertexAmountCurrentlyMaintained].Position = a;
			this._vertices[this._vertexAmountCurrentlyMaintained + 1].Position = b;
			this._vertices[this._vertexAmountCurrentlyMaintained].TexCoord = new Vector3(uv_x, num, num);
			this._vertices[this._vertexAmountCurrentlyMaintained + 1].TexCoord = new Vector3(uv_x, 0f, num);
			this._vertices[this._vertexAmountCurrentlyMaintained].Color = vertexColor;
			this._vertices[this._vertexAmountCurrentlyMaintained + 1].Color = vertexColor;
			this._vertexAmountCurrentlyMaintained += 2;
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x00596EA8 File Offset: 0x005950A8
		public void AddVertexPair(Vector2 v1, Vector2 v2, float uv_x, Color color1, Color color2)
		{
			while (this._vertexAmountCurrentlyMaintained + 1 >= this._vertices.Length)
			{
				Array.Resize<VertexStrip.CustomVertexInfo>(ref this._vertices, this._vertices.Length * 2);
			}
			float num = Vector2.Distance(v1, v2);
			VertexStrip.CustomVertexInfo[] vertices = this._vertices;
			int vertexAmountCurrentlyMaintained = this._vertexAmountCurrentlyMaintained;
			this._vertexAmountCurrentlyMaintained = vertexAmountCurrentlyMaintained + 1;
			vertices[vertexAmountCurrentlyMaintained] = new VertexStrip.CustomVertexInfo(v1, color1, new Vector3(uv_x, num, num));
			VertexStrip.CustomVertexInfo[] vertices2 = this._vertices;
			vertexAmountCurrentlyMaintained = this._vertexAmountCurrentlyMaintained;
			this._vertexAmountCurrentlyMaintained = vertexAmountCurrentlyMaintained + 1;
			vertices2[vertexAmountCurrentlyMaintained] = new VertexStrip.CustomVertexInfo(v2, color2, new Vector3(uv_x, 0f, num));
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x00596F44 File Offset: 0x00595144
		public void DrawTrail()
		{
			if (this._vertexAmountCurrentlyMaintained < 3)
			{
				return;
			}
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			VertexBufferBinding[] vertexBuffers = graphicsDevice.GetVertexBuffers();
			IndexBuffer indices = graphicsDevice.Indices;
			graphicsDevice.DrawUserIndexedPrimitives<VertexStrip.CustomVertexInfo>(PrimitiveType.TriangleList, this._vertices, 0, this._vertexAmountCurrentlyMaintained, this._indices, 0, this._indicesAmountCurrentlyMaintained / 3);
			graphicsDevice.SetVertexBuffers(vertexBuffers);
			graphicsDevice.Indices = indices;
		}

		// Token: 0x04005C4A RID: 23626
		private VertexStrip.CustomVertexInfo[] _vertices = new VertexStrip.CustomVertexInfo[1];

		// Token: 0x04005C4B RID: 23627
		private int _vertexAmountCurrentlyMaintained;

		// Token: 0x04005C4C RID: 23628
		private short[] _indices = new short[1];

		// Token: 0x04005C4D RID: 23629
		private int _indicesAmountCurrentlyMaintained;

		// Token: 0x04005C4E RID: 23630
		private List<Vector2> _temporaryPositionsCache = new List<Vector2>();

		// Token: 0x04005C4F RID: 23631
		private List<float> _temporaryRotationsCache = new List<float>();

		// Token: 0x0200045F RID: 1119
		// (Invoke) Token: 0x06002BA6 RID: 11174
		public delegate Color StripColorFunction(float progressOnStrip);

		// Token: 0x02000460 RID: 1120
		// (Invoke) Token: 0x06002BAA RID: 11178
		public delegate float StripHalfWidthFunction(float progressOnStrip);

		// Token: 0x02000461 RID: 1121
		private struct CustomVertexInfo : IVertexType
		{
			// Token: 0x06002BAD RID: 11181 RVA: 0x00596FD9 File Offset: 0x005951D9
			public CustomVertexInfo(Vector2 position, Color color, Vector3 texCoord)
			{
				this.Position = position;
				this.Color = color;
				this.TexCoord = texCoord;
			}

			// Token: 0x170003A5 RID: 933
			// (get) Token: 0x06002BAE RID: 11182 RVA: 0x00596FF0 File Offset: 0x005951F0
			public VertexDeclaration VertexDeclaration
			{
				get
				{
					return VertexStrip.CustomVertexInfo._vertexDeclaration;
				}
			}

			// Token: 0x04005C50 RID: 23632
			public Vector2 Position;

			// Token: 0x04005C51 RID: 23633
			public Color Color;

			// Token: 0x04005C52 RID: 23634
			public Vector3 TexCoord;

			// Token: 0x04005C53 RID: 23635
			private static VertexDeclaration _vertexDeclaration = new VertexDeclaration(new VertexElement[]
			{
				new VertexElement(0, VertexElementFormat.Vector2, VertexElementUsage.Position, 0),
				new VertexElement(8, VertexElementFormat.Color, VertexElementUsage.Color, 0),
				new VertexElement(12, VertexElementFormat.Vector3, VertexElementUsage.TextureCoordinate, 0)
			});
		}
	}
}
