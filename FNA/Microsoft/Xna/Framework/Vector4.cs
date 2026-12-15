using System;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Xna.Framework.Design;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200003B RID: 59
	[TypeConverter(typeof(Vector4Converter))]
	[DebuggerDisplay("{DebugDisplayString,nq}")]
	[Serializable]
	public struct Vector4 : IEquatable<Vector4>
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0001D754 File Offset: 0x0001B954
		public static Vector4 Zero
		{
			get
			{
				return Vector4.zero;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0001D75B File Offset: 0x0001B95B
		public static Vector4 One
		{
			get
			{
				return Vector4.unit;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0001D762 File Offset: 0x0001B962
		public static Vector4 UnitX
		{
			get
			{
				return Vector4.unitX;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0001D769 File Offset: 0x0001B969
		public static Vector4 UnitY
		{
			get
			{
				return Vector4.unitY;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0001D770 File Offset: 0x0001B970
		public static Vector4 UnitZ
		{
			get
			{
				return Vector4.unitZ;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0001D777 File Offset: 0x0001B977
		public static Vector4 UnitW
		{
			get
			{
				return Vector4.unitW;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x0001D780 File Offset: 0x0001B980
		internal string DebugDisplayString
		{
			get
			{
				return string.Concat(new string[]
				{
					this.X.ToString(),
					" ",
					this.Y.ToString(),
					" ",
					this.Z.ToString(),
					" ",
					this.W.ToString()
				});
			}
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0001D7E8 File Offset: 0x0001B9E8
		public Vector4(float x, float y, float z, float w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0001D807 File Offset: 0x0001BA07
		public Vector4(Vector2 value, float z, float w)
		{
			this.X = value.X;
			this.Y = value.Y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0001D82F File Offset: 0x0001BA2F
		public Vector4(Vector3 value, float w)
		{
			this.X = value.X;
			this.Y = value.Y;
			this.Z = value.Z;
			this.W = w;
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0001D85C File Offset: 0x0001BA5C
		public Vector4(float value)
		{
			this.X = value;
			this.Y = value;
			this.Z = value;
			this.W = value;
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0001D87A File Offset: 0x0001BA7A
		public override bool Equals(object obj)
		{
			return obj is Vector4 && this.Equals((Vector4)obj);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0001D892 File Offset: 0x0001BA92
		public bool Equals(Vector4 other)
		{
			return this.X == other.X && this.Y == other.Y && this.Z == other.Z && this.W == other.W;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0001D8CE File Offset: 0x0001BACE
		public override int GetHashCode()
		{
			return this.W.GetHashCode() + this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode();
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0001D8FF File Offset: 0x0001BAFF
		public float Length()
		{
			return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W));
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0001D93F File Offset: 0x0001BB3F
		public float LengthSquared()
		{
			return this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0001D978 File Offset: 0x0001BB78
		public void Normalize()
		{
			float num = 1f / (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W));
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0001DA04 File Offset: 0x0001BC04
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{X:",
				this.X.ToString(),
				" Y:",
				this.Y.ToString(),
				" Z:",
				this.Z.ToString(),
				" W:",
				this.W.ToString(),
				"}"
			});
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0001DA80 File Offset: 0x0001BC80
		[Conditional("DEBUG")]
		internal void CheckForNaNs()
		{
			if (float.IsNaN(this.X) || float.IsNaN(this.Y) || float.IsNaN(this.Z) || float.IsNaN(this.W))
			{
				throw new InvalidOperationException("Vector4 contains NaNs!");
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0001DACC File Offset: 0x0001BCCC
		public static Vector4 Add(Vector4 value1, Vector4 value2)
		{
			value1.W += value2.W;
			value1.X += value2.X;
			value1.Y += value2.Y;
			value1.Z += value2.Z;
			return value1;
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0001DB20 File Offset: 0x0001BD20
		public static void Add(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
		{
			result.W = value1.W + value2.W;
			result.X = value1.X + value2.X;
			result.Y = value1.Y + value2.Y;
			result.Z = value1.Z + value2.Z;
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0001DB7C File Offset: 0x0001BD7C
		public static Vector4 Barycentric(Vector4 value1, Vector4 value2, Vector4 value3, float amount1, float amount2)
		{
			return new Vector4(MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2), MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2), MathHelper.Barycentric(value1.Z, value2.Z, value3.Z, amount1, amount2), MathHelper.Barycentric(value1.W, value2.W, value3.W, amount1, amount2));
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
		public static void Barycentric(ref Vector4 value1, ref Vector4 value2, ref Vector4 value3, float amount1, float amount2, out Vector4 result)
		{
			result.X = MathHelper.Barycentric(value1.X, value2.X, value3.X, amount1, amount2);
			result.Y = MathHelper.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2);
			result.Z = MathHelper.Barycentric(value1.Z, value2.Z, value3.Z, amount1, amount2);
			result.W = MathHelper.Barycentric(value1.W, value2.W, value3.W, amount1, amount2);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0001DC8C File Offset: 0x0001BE8C
		public static Vector4 CatmullRom(Vector4 value1, Vector4 value2, Vector4 value3, Vector4 value4, float amount)
		{
			return new Vector4(MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount), MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount), MathHelper.CatmullRom(value1.Z, value2.Z, value3.Z, value4.Z, amount), MathHelper.CatmullRom(value1.W, value2.W, value3.W, value4.W, amount));
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0001DD1C File Offset: 0x0001BF1C
		public static void CatmullRom(ref Vector4 value1, ref Vector4 value2, ref Vector4 value3, ref Vector4 value4, float amount, out Vector4 result)
		{
			result.X = MathHelper.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount);
			result.Y = MathHelper.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount);
			result.Z = MathHelper.CatmullRom(value1.Z, value2.Z, value3.Z, value4.Z, amount);
			result.W = MathHelper.CatmullRom(value1.W, value2.W, value3.W, value4.W, amount);
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0001DDC4 File Offset: 0x0001BFC4
		public static Vector4 Clamp(Vector4 value1, Vector4 min, Vector4 max)
		{
			return new Vector4(MathHelper.Clamp(value1.X, min.X, max.X), MathHelper.Clamp(value1.Y, min.Y, max.Y), MathHelper.Clamp(value1.Z, min.Z, max.Z), MathHelper.Clamp(value1.W, min.W, max.W));
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0001DE34 File Offset: 0x0001C034
		public static void Clamp(ref Vector4 value1, ref Vector4 min, ref Vector4 max, out Vector4 result)
		{
			result.X = MathHelper.Clamp(value1.X, min.X, max.X);
			result.Y = MathHelper.Clamp(value1.Y, min.Y, max.Y);
			result.Z = MathHelper.Clamp(value1.Z, min.Z, max.Z);
			result.W = MathHelper.Clamp(value1.W, min.W, max.W);
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0001DEB5 File Offset: 0x0001C0B5
		public static float Distance(Vector4 value1, Vector4 value2)
		{
			return (float)Math.Sqrt((double)Vector4.DistanceSquared(value1, value2));
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0001DEC5 File Offset: 0x0001C0C5
		public static void Distance(ref Vector4 value1, ref Vector4 value2, out float result)
		{
			result = (float)Math.Sqrt((double)Vector4.DistanceSquared(value1, value2));
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0001DEE4 File Offset: 0x0001C0E4
		public static float DistanceSquared(Vector4 value1, Vector4 value2)
		{
			return (value1.W - value2.W) * (value1.W - value2.W) + (value1.X - value2.X) * (value1.X - value2.X) + (value1.Y - value2.Y) * (value1.Y - value2.Y) + (value1.Z - value2.Z) * (value1.Z - value2.Z);
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0001DF60 File Offset: 0x0001C160
		public static void DistanceSquared(ref Vector4 value1, ref Vector4 value2, out float result)
		{
			result = (value1.W - value2.W) * (value1.W - value2.W) + (value1.X - value2.X) * (value1.X - value2.X) + (value1.Y - value2.Y) * (value1.Y - value2.Y) + (value1.Z - value2.Z) * (value1.Z - value2.Z);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0001DFE0 File Offset: 0x0001C1E0
		public static Vector4 Divide(Vector4 value1, Vector4 value2)
		{
			value1.W /= value2.W;
			value1.X /= value2.X;
			value1.Y /= value2.Y;
			value1.Z /= value2.Z;
			return value1;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0001E032 File Offset: 0x0001C232
		public static Vector4 Divide(Vector4 value1, float divider)
		{
			value1.W /= divider;
			value1.X /= divider;
			value1.Y /= divider;
			value1.Z /= divider;
			return value1;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0001E065 File Offset: 0x0001C265
		public static void Divide(ref Vector4 value1, float divider, out Vector4 result)
		{
			result.W = value1.W / divider;
			result.X = value1.X / divider;
			result.Y = value1.Y / divider;
			result.Z = value1.Z / divider;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0001E0A0 File Offset: 0x0001C2A0
		public static void Divide(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
		{
			result.W = value1.W / value2.W;
			result.X = value1.X / value2.X;
			result.Y = value1.Y / value2.Y;
			result.Z = value1.Z / value2.Z;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0001E0F9 File Offset: 0x0001C2F9
		public static float Dot(Vector4 vector1, Vector4 vector2)
		{
			return vector1.X * vector2.X + vector1.Y * vector2.Y + vector1.Z * vector2.Z + vector1.W * vector2.W;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0001E132 File Offset: 0x0001C332
		public static void Dot(ref Vector4 vector1, ref Vector4 vector2, out float result)
		{
			result = vector1.X * vector2.X + vector1.Y * vector2.Y + vector1.Z * vector2.Z + vector1.W * vector2.W;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0001E170 File Offset: 0x0001C370
		public static Vector4 Hermite(Vector4 value1, Vector4 tangent1, Vector4 value2, Vector4 tangent2, float amount)
		{
			return new Vector4(MathHelper.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount), MathHelper.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount), MathHelper.Hermite(value1.Z, tangent1.Z, value2.Z, tangent2.Z, amount), MathHelper.Hermite(value1.W, tangent1.W, value2.W, tangent2.W, amount));
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0001E200 File Offset: 0x0001C400
		public static void Hermite(ref Vector4 value1, ref Vector4 tangent1, ref Vector4 value2, ref Vector4 tangent2, float amount, out Vector4 result)
		{
			result.W = MathHelper.Hermite(value1.W, tangent1.W, value2.W, tangent2.W, amount);
			result.X = MathHelper.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount);
			result.Y = MathHelper.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount);
			result.Z = MathHelper.Hermite(value1.Z, tangent1.Z, value2.Z, tangent2.Z, amount);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0001E2A8 File Offset: 0x0001C4A8
		public static Vector4 Lerp(Vector4 value1, Vector4 value2, float amount)
		{
			return new Vector4(MathHelper.Lerp(value1.X, value2.X, amount), MathHelper.Lerp(value1.Y, value2.Y, amount), MathHelper.Lerp(value1.Z, value2.Z, amount), MathHelper.Lerp(value1.W, value2.W, amount));
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0001E304 File Offset: 0x0001C504
		public static void Lerp(ref Vector4 value1, ref Vector4 value2, float amount, out Vector4 result)
		{
			result.X = MathHelper.Lerp(value1.X, value2.X, amount);
			result.Y = MathHelper.Lerp(value1.Y, value2.Y, amount);
			result.Z = MathHelper.Lerp(value1.Z, value2.Z, amount);
			result.W = MathHelper.Lerp(value1.W, value2.W, amount);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0001E374 File Offset: 0x0001C574
		public static Vector4 Max(Vector4 value1, Vector4 value2)
		{
			return new Vector4(MathHelper.Max(value1.X, value2.X), MathHelper.Max(value1.Y, value2.Y), MathHelper.Max(value1.Z, value2.Z), MathHelper.Max(value1.W, value2.W));
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0001E3CC File Offset: 0x0001C5CC
		public static void Max(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
		{
			result.X = MathHelper.Max(value1.X, value2.X);
			result.Y = MathHelper.Max(value1.Y, value2.Y);
			result.Z = MathHelper.Max(value1.Z, value2.Z);
			result.W = MathHelper.Max(value1.W, value2.W);
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0001E438 File Offset: 0x0001C638
		public static Vector4 Min(Vector4 value1, Vector4 value2)
		{
			return new Vector4(MathHelper.Min(value1.X, value2.X), MathHelper.Min(value1.Y, value2.Y), MathHelper.Min(value1.Z, value2.Z), MathHelper.Min(value1.W, value2.W));
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0001E490 File Offset: 0x0001C690
		public static void Min(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
		{
			result.X = MathHelper.Min(value1.X, value2.X);
			result.Y = MathHelper.Min(value1.Y, value2.Y);
			result.Z = MathHelper.Min(value1.Z, value2.Z);
			result.W = MathHelper.Min(value1.W, value2.W);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0001E4FC File Offset: 0x0001C6FC
		public static Vector4 Multiply(Vector4 value1, Vector4 value2)
		{
			value1.W *= value2.W;
			value1.X *= value2.X;
			value1.Y *= value2.Y;
			value1.Z *= value2.Z;
			return value1;
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0001E54E File Offset: 0x0001C74E
		public static Vector4 Multiply(Vector4 value1, float scaleFactor)
		{
			value1.W *= scaleFactor;
			value1.X *= scaleFactor;
			value1.Y *= scaleFactor;
			value1.Z *= scaleFactor;
			return value1;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0001E581 File Offset: 0x0001C781
		public static void Multiply(ref Vector4 value1, float scaleFactor, out Vector4 result)
		{
			result.W = value1.W * scaleFactor;
			result.X = value1.X * scaleFactor;
			result.Y = value1.Y * scaleFactor;
			result.Z = value1.Z * scaleFactor;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0001E5BC File Offset: 0x0001C7BC
		public static void Multiply(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
		{
			result.W = value1.W * value2.W;
			result.X = value1.X * value2.X;
			result.Y = value1.Y * value2.Y;
			result.Z = value1.Z * value2.Z;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0001E615 File Offset: 0x0001C815
		public static Vector4 Negate(Vector4 value)
		{
			value = new Vector4(-value.X, -value.Y, -value.Z, -value.W);
			return value;
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0001E63B File Offset: 0x0001C83B
		public static void Negate(ref Vector4 value, out Vector4 result)
		{
			result.X = -value.X;
			result.Y = -value.Y;
			result.Z = -value.Z;
			result.W = -value.W;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0001E674 File Offset: 0x0001C874
		public static Vector4 Normalize(Vector4 vector)
		{
			float num = 1f / (float)Math.Sqrt((double)(vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z + vector.W * vector.W));
			return new Vector4(vector.X * num, vector.Y * num, vector.Z * num, vector.W * num);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0001E6EC File Offset: 0x0001C8EC
		public static void Normalize(ref Vector4 vector, out Vector4 result)
		{
			float num = 1f / (float)Math.Sqrt((double)(vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z + vector.W * vector.W));
			result.X = vector.X * num;
			result.Y = vector.Y * num;
			result.Z = vector.Z * num;
			result.W = vector.W * num;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0001E778 File Offset: 0x0001C978
		public static Vector4 SmoothStep(Vector4 value1, Vector4 value2, float amount)
		{
			return new Vector4(MathHelper.SmoothStep(value1.X, value2.X, amount), MathHelper.SmoothStep(value1.Y, value2.Y, amount), MathHelper.SmoothStep(value1.Z, value2.Z, amount), MathHelper.SmoothStep(value1.W, value2.W, amount));
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0001E7D4 File Offset: 0x0001C9D4
		public static void SmoothStep(ref Vector4 value1, ref Vector4 value2, float amount, out Vector4 result)
		{
			result.X = MathHelper.SmoothStep(value1.X, value2.X, amount);
			result.Y = MathHelper.SmoothStep(value1.Y, value2.Y, amount);
			result.Z = MathHelper.SmoothStep(value1.Z, value2.Z, amount);
			result.W = MathHelper.SmoothStep(value1.W, value2.W, amount);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0001E844 File Offset: 0x0001CA44
		public static Vector4 Subtract(Vector4 value1, Vector4 value2)
		{
			value1.W -= value2.W;
			value1.X -= value2.X;
			value1.Y -= value2.Y;
			value1.Z -= value2.Z;
			return value1;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0001E898 File Offset: 0x0001CA98
		public static void Subtract(ref Vector4 value1, ref Vector4 value2, out Vector4 result)
		{
			result.W = value1.W - value2.W;
			result.X = value1.X - value2.X;
			result.Y = value1.Y - value2.Y;
			result.Z = value1.Z - value2.Z;
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0001E8F4 File Offset: 0x0001CAF4
		public static Vector4 Transform(Vector2 position, Matrix matrix)
		{
			Vector4 result;
			Vector4.Transform(ref position, ref matrix, out result);
			return result;
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0001E910 File Offset: 0x0001CB10
		public static Vector4 Transform(Vector3 position, Matrix matrix)
		{
			Vector4 result;
			Vector4.Transform(ref position, ref matrix, out result);
			return result;
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0001E929 File Offset: 0x0001CB29
		public static Vector4 Transform(Vector4 vector, Matrix matrix)
		{
			Vector4.Transform(ref vector, ref matrix, out vector);
			return vector;
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0001E938 File Offset: 0x0001CB38
		public static void Transform(ref Vector2 position, ref Matrix matrix, out Vector4 result)
		{
			result = new Vector4(position.X * matrix.M11 + position.Y * matrix.M21 + matrix.M41, position.X * matrix.M12 + position.Y * matrix.M22 + matrix.M42, position.X * matrix.M13 + position.Y * matrix.M23 + matrix.M43, position.X * matrix.M14 + position.Y * matrix.M24 + matrix.M44);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0001E9D8 File Offset: 0x0001CBD8
		public static void Transform(ref Vector3 position, ref Matrix matrix, out Vector4 result)
		{
			float x = position.X * matrix.M11 + position.Y * matrix.M21 + position.Z * matrix.M31 + matrix.M41;
			float y = position.X * matrix.M12 + position.Y * matrix.M22 + position.Z * matrix.M32 + matrix.M42;
			float z = position.X * matrix.M13 + position.Y * matrix.M23 + position.Z * matrix.M33 + matrix.M43;
			float w = position.X * matrix.M14 + position.Y * matrix.M24 + position.Z * matrix.M34 + matrix.M44;
			result.X = x;
			result.Y = y;
			result.Z = z;
			result.W = w;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0001EAC8 File Offset: 0x0001CCC8
		public static void Transform(ref Vector4 vector, ref Matrix matrix, out Vector4 result)
		{
			float x = vector.X * matrix.M11 + vector.Y * matrix.M21 + vector.Z * matrix.M31 + vector.W * matrix.M41;
			float y = vector.X * matrix.M12 + vector.Y * matrix.M22 + vector.Z * matrix.M32 + vector.W * matrix.M42;
			float z = vector.X * matrix.M13 + vector.Y * matrix.M23 + vector.Z * matrix.M33 + vector.W * matrix.M43;
			float w = vector.X * matrix.M14 + vector.Y * matrix.M24 + vector.Z * matrix.M34 + vector.W * matrix.M44;
			result.X = x;
			result.Y = y;
			result.Z = z;
			result.W = w;
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0001EBD4 File Offset: 0x0001CDD4
		public static void Transform(Vector4[] sourceArray, ref Matrix matrix, Vector4[] destinationArray)
		{
			if (sourceArray == null)
			{
				throw new ArgumentNullException("sourceArray");
			}
			if (destinationArray == null)
			{
				throw new ArgumentNullException("destinationArray");
			}
			if (destinationArray.Length < sourceArray.Length)
			{
				throw new ArgumentException("destinationArray is too small to contain the result.");
			}
			for (int i = 0; i < sourceArray.Length; i++)
			{
				Vector4.Transform(ref sourceArray[i], ref matrix, out destinationArray[i]);
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x0001EC34 File Offset: 0x0001CE34
		public static void Transform(Vector4[] sourceArray, int sourceIndex, ref Matrix matrix, Vector4[] destinationArray, int destinationIndex, int length)
		{
			if (sourceArray == null)
			{
				throw new ArgumentNullException("sourceArray");
			}
			if (destinationArray == null)
			{
				throw new ArgumentNullException("destinationArray");
			}
			if (destinationIndex + length > destinationArray.Length)
			{
				throw new ArgumentException("destinationArray is too small to contain the result.");
			}
			if (sourceIndex + length > sourceArray.Length)
			{
				throw new ArgumentException("The combination of sourceIndex and length was greater than sourceArray.Length.");
			}
			for (int i = 0; i < length; i++)
			{
				Vector4.Transform(ref sourceArray[i + sourceIndex], ref matrix, out destinationArray[i + destinationIndex]);
			}
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0001ECAC File Offset: 0x0001CEAC
		public static Vector4 Transform(Vector2 value, Quaternion rotation)
		{
			Vector4 result;
			Vector4.Transform(ref value, ref rotation, out result);
			return result;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0001ECC8 File Offset: 0x0001CEC8
		public static Vector4 Transform(Vector3 value, Quaternion rotation)
		{
			Vector4 result;
			Vector4.Transform(ref value, ref rotation, out result);
			return result;
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0001ECE4 File Offset: 0x0001CEE4
		public static Vector4 Transform(Vector4 value, Quaternion rotation)
		{
			Vector4 result;
			Vector4.Transform(ref value, ref rotation, out result);
			return result;
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x0001ED00 File Offset: 0x0001CF00
		public static void Transform(ref Vector2 value, ref Quaternion rotation, out Vector4 result)
		{
			double num = (double)(rotation.X + rotation.X);
			double num2 = (double)(rotation.Y + rotation.Y);
			double num3 = (double)(rotation.Z + rotation.Z);
			double num4 = (double)rotation.W * num;
			double num5 = (double)rotation.W * num2;
			double num6 = (double)rotation.W * num3;
			double num7 = (double)rotation.X * num;
			double num8 = (double)rotation.X * num2;
			double num9 = (double)rotation.X * num3;
			double num10 = (double)rotation.Y * num2;
			double num11 = (double)rotation.Y * num3;
			double num12 = (double)rotation.Z * num3;
			result.X = (float)((double)value.X * (1.0 - num10 - num12) + (double)value.Y * (num8 - num6));
			result.Y = (float)((double)value.X * (num8 + num6) + (double)value.Y * (1.0 - num7 - num12));
			result.Z = (float)((double)value.X * (num9 - num5) + (double)value.Y * (num11 + num4));
			result.W = 1f;
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0001EE20 File Offset: 0x0001D020
		public static void Transform(ref Vector3 value, ref Quaternion rotation, out Vector4 result)
		{
			double num = (double)(rotation.X + rotation.X);
			double num2 = (double)(rotation.Y + rotation.Y);
			double num3 = (double)(rotation.Z + rotation.Z);
			double num4 = (double)rotation.W * num;
			double num5 = (double)rotation.W * num2;
			double num6 = (double)rotation.W * num3;
			double num7 = (double)rotation.X * num;
			double num8 = (double)rotation.X * num2;
			double num9 = (double)rotation.X * num3;
			double num10 = (double)rotation.Y * num2;
			double num11 = (double)rotation.Y * num3;
			double num12 = (double)rotation.Z * num3;
			result.X = (float)((double)value.X * (1.0 - num10 - num12) + (double)value.Y * (num8 - num6) + (double)value.Z * (num9 + num5));
			result.Y = (float)((double)value.X * (num8 + num6) + (double)value.Y * (1.0 - num7 - num12) + (double)value.Z * (num11 - num4));
			result.Z = (float)((double)value.X * (num9 - num5) + (double)value.Y * (num11 + num4) + (double)value.Z * (1.0 - num7 - num10));
			result.W = 1f;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0001EF74 File Offset: 0x0001D174
		public static void Transform(ref Vector4 value, ref Quaternion rotation, out Vector4 result)
		{
			double num = (double)(rotation.X + rotation.X);
			double num2 = (double)(rotation.Y + rotation.Y);
			double num3 = (double)(rotation.Z + rotation.Z);
			double num4 = (double)rotation.W * num;
			double num5 = (double)rotation.W * num2;
			double num6 = (double)rotation.W * num3;
			double num7 = (double)rotation.X * num;
			double num8 = (double)rotation.X * num2;
			double num9 = (double)rotation.X * num3;
			double num10 = (double)rotation.Y * num2;
			double num11 = (double)rotation.Y * num3;
			double num12 = (double)rotation.Z * num3;
			result.X = (float)((double)value.X * (1.0 - num10 - num12) + (double)value.Y * (num8 - num6) + (double)value.Z * (num9 + num5));
			result.Y = (float)((double)value.X * (num8 + num6) + (double)value.Y * (1.0 - num7 - num12) + (double)value.Z * (num11 - num4));
			result.Z = (float)((double)value.X * (num9 - num5) + (double)value.Y * (num11 + num4) + (double)value.Z * (1.0 - num7 - num10));
			result.W = value.W;
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0001F0C8 File Offset: 0x0001D2C8
		public static void Transform(Vector4[] sourceArray, ref Quaternion rotation, Vector4[] destinationArray)
		{
			if (sourceArray == null)
			{
				throw new ArgumentException("sourceArray");
			}
			if (destinationArray == null)
			{
				throw new ArgumentException("destinationArray");
			}
			if (destinationArray.Length < sourceArray.Length)
			{
				throw new ArgumentException("destinationArray is too small to contain the result.");
			}
			for (int i = 0; i < sourceArray.Length; i++)
			{
				Vector4.Transform(ref sourceArray[i], ref rotation, out destinationArray[i]);
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0001F128 File Offset: 0x0001D328
		public static void Transform(Vector4[] sourceArray, int sourceIndex, ref Quaternion rotation, Vector4[] destinationArray, int destinationIndex, int length)
		{
			if (sourceArray == null)
			{
				throw new ArgumentException("sourceArray");
			}
			if (destinationArray == null)
			{
				throw new ArgumentException("destinationArray");
			}
			if (destinationIndex + length > destinationArray.Length)
			{
				throw new ArgumentException("destinationArray is too small to contain the result.");
			}
			if (sourceIndex + length > sourceArray.Length)
			{
				throw new ArgumentException("The combination of sourceIndex and length was greater than sourceArray.Length.");
			}
			for (int i = 0; i < length; i++)
			{
				Vector4.Transform(ref sourceArray[i + sourceIndex], ref rotation, out destinationArray[i + destinationIndex]);
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0001F1A0 File Offset: 0x0001D3A0
		public static Vector4 operator -(Vector4 value)
		{
			return new Vector4(-value.X, -value.Y, -value.Z, -value.W);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0001F1C3 File Offset: 0x0001D3C3
		public static bool operator ==(Vector4 value1, Vector4 value2)
		{
			return value1.X == value2.X && value1.Y == value2.Y && value1.Z == value2.Z && value1.W == value2.W;
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0001F1FF File Offset: 0x0001D3FF
		public static bool operator !=(Vector4 value1, Vector4 value2)
		{
			return !(value1 == value2);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0001F20C File Offset: 0x0001D40C
		public static Vector4 operator +(Vector4 value1, Vector4 value2)
		{
			value1.W += value2.W;
			value1.X += value2.X;
			value1.Y += value2.Y;
			value1.Z += value2.Z;
			return value1;
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0001F260 File Offset: 0x0001D460
		public static Vector4 operator -(Vector4 value1, Vector4 value2)
		{
			value1.W -= value2.W;
			value1.X -= value2.X;
			value1.Y -= value2.Y;
			value1.Z -= value2.Z;
			return value1;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0001F2B4 File Offset: 0x0001D4B4
		public static Vector4 operator *(Vector4 value1, Vector4 value2)
		{
			value1.W *= value2.W;
			value1.X *= value2.X;
			value1.Y *= value2.Y;
			value1.Z *= value2.Z;
			return value1;
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0001F306 File Offset: 0x0001D506
		public static Vector4 operator *(Vector4 value1, float scaleFactor)
		{
			value1.W *= scaleFactor;
			value1.X *= scaleFactor;
			value1.Y *= scaleFactor;
			value1.Z *= scaleFactor;
			return value1;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0001F339 File Offset: 0x0001D539
		public static Vector4 operator *(float scaleFactor, Vector4 value1)
		{
			value1.W *= scaleFactor;
			value1.X *= scaleFactor;
			value1.Y *= scaleFactor;
			value1.Z *= scaleFactor;
			return value1;
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0001F36C File Offset: 0x0001D56C
		public static Vector4 operator /(Vector4 value1, Vector4 value2)
		{
			value1.W /= value2.W;
			value1.X /= value2.X;
			value1.Y /= value2.Y;
			value1.Z /= value2.Z;
			return value1;
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0001F3BE File Offset: 0x0001D5BE
		public static Vector4 operator /(Vector4 value1, float divider)
		{
			value1.W /= divider;
			value1.X /= divider;
			value1.Y /= divider;
			value1.Z /= divider;
			return value1;
		}

		// Token: 0x040005D4 RID: 1492
		public float X;

		// Token: 0x040005D5 RID: 1493
		public float Y;

		// Token: 0x040005D6 RID: 1494
		public float Z;

		// Token: 0x040005D7 RID: 1495
		public float W;

		// Token: 0x040005D8 RID: 1496
		private static Vector4 zero = default(Vector4);

		// Token: 0x040005D9 RID: 1497
		private static Vector4 unit = new Vector4(1f, 1f, 1f, 1f);

		// Token: 0x040005DA RID: 1498
		private static Vector4 unitX = new Vector4(1f, 0f, 0f, 0f);

		// Token: 0x040005DB RID: 1499
		private static Vector4 unitY = new Vector4(0f, 1f, 0f, 0f);

		// Token: 0x040005DC RID: 1500
		private static Vector4 unitZ = new Vector4(0f, 0f, 1f, 0f);

		// Token: 0x040005DD RID: 1501
		private static Vector4 unitW = new Vector4(0f, 0f, 0f, 1f);
	}
}
