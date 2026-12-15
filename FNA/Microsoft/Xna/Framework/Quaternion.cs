using System;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Xna.Framework.Design;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000032 RID: 50
	[TypeConverter(typeof(QuaternionConverter))]
	[DebuggerDisplay("{DebugDisplayString,nq}")]
	[Serializable]
	public struct Quaternion : IEquatable<Quaternion>
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00018F39 File Offset: 0x00017139
		public static Quaternion Identity
		{
			get
			{
				return Quaternion.identity;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00018F40 File Offset: 0x00017140
		internal string DebugDisplayString
		{
			get
			{
				if (this == Quaternion.Identity)
				{
					return "Identity";
				}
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

		// Token: 0x06000CEC RID: 3308 RVA: 0x00018FC0 File Offset: 0x000171C0
		public Quaternion(float x, float y, float z, float w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00018FDF File Offset: 0x000171DF
		public Quaternion(Vector3 vectorPart, float scalarPart)
		{
			this.X = vectorPart.X;
			this.Y = vectorPart.Y;
			this.Z = vectorPart.Z;
			this.W = scalarPart;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0001900C File Offset: 0x0001720C
		public void Conjugate()
		{
			this.X = -this.X;
			this.Y = -this.Y;
			this.Z = -this.Z;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00019035 File Offset: 0x00017235
		public override bool Equals(object obj)
		{
			return obj is Quaternion && this.Equals((Quaternion)obj);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0001904D File Offset: 0x0001724D
		public bool Equals(Quaternion other)
		{
			return this.X == other.X && this.Y == other.Y && this.Z == other.Z && this.W == other.W;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00019089 File Offset: 0x00017289
		public override int GetHashCode()
		{
			return this.X.GetHashCode() + this.Y.GetHashCode() + this.Z.GetHashCode() + this.W.GetHashCode();
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x000190BA File Offset: 0x000172BA
		public float Length()
		{
			return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W));
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x000190FA File Offset: 0x000172FA
		public float LengthSquared()
		{
			return this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00019134 File Offset: 0x00017334
		public void Normalize()
		{
			float num = 1f / (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y + this.Z * this.Z + this.W * this.W));
			this.X *= num;
			this.Y *= num;
			this.Z *= num;
			this.W *= num;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x000191C0 File Offset: 0x000173C0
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

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0001923C File Offset: 0x0001743C
		[Conditional("DEBUG")]
		internal void CheckForNaNs()
		{
			if (float.IsNaN(this.X) || float.IsNaN(this.Y) || float.IsNaN(this.Z) || float.IsNaN(this.W))
			{
				throw new InvalidOperationException("Quaternion contains NaNs!");
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00019288 File Offset: 0x00017488
		public static Quaternion Add(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Add(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000192A4 File Offset: 0x000174A4
		public static void Add(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
		{
			result.X = quaternion1.X + quaternion2.X;
			result.Y = quaternion1.Y + quaternion2.Y;
			result.Z = quaternion1.Z + quaternion2.Z;
			result.W = quaternion1.W + quaternion2.W;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00019300 File Offset: 0x00017500
		public static Quaternion Concatenate(Quaternion value1, Quaternion value2)
		{
			Quaternion result;
			Quaternion.Concatenate(ref value1, ref value2, out result);
			return result;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0001931C File Offset: 0x0001751C
		public static void Concatenate(ref Quaternion value1, ref Quaternion value2, out Quaternion result)
		{
			float x = value1.X;
			float y = value1.Y;
			float z = value1.Z;
			float w = value1.W;
			float x2 = value2.X;
			float y2 = value2.Y;
			float z2 = value2.Z;
			float w2 = value2.W;
			result.X = x2 * w + x * w2 + (y2 * z - z2 * y);
			result.Y = y2 * w + y * w2 + (z2 * x - x2 * z);
			result.Z = z2 * w + z * w2 + (x2 * y - y2 * x);
			result.W = w2 * w - (x2 * x + y2 * y + z2 * z);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000193C9 File Offset: 0x000175C9
		public static Quaternion Conjugate(Quaternion value)
		{
			return new Quaternion(-value.X, -value.Y, -value.Z, value.W);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000193EB File Offset: 0x000175EB
		public static void Conjugate(ref Quaternion value, out Quaternion result)
		{
			result.X = -value.X;
			result.Y = -value.Y;
			result.Z = -value.Z;
			result.W = value.W;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00019420 File Offset: 0x00017620
		public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
		{
			Quaternion result;
			Quaternion.CreateFromAxisAngle(ref axis, angle, out result);
			return result;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00019438 File Offset: 0x00017638
		public static void CreateFromAxisAngle(ref Vector3 axis, float angle, out Quaternion result)
		{
			float num = angle * 0.5f;
			float num2 = (float)Math.Sin((double)num);
			float w = (float)Math.Cos((double)num);
			result.X = axis.X * num2;
			result.Y = axis.Y * num2;
			result.Z = axis.Z * num2;
			result.W = w;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00019490 File Offset: 0x00017690
		public static Quaternion CreateFromRotationMatrix(Matrix matrix)
		{
			Quaternion result;
			Quaternion.CreateFromRotationMatrix(ref matrix, out result);
			return result;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000194A8 File Offset: 0x000176A8
		public static void CreateFromRotationMatrix(ref Matrix matrix, out Quaternion result)
		{
			float num = matrix.M11 + matrix.M22 + matrix.M33;
			float num2;
			if (num > 0f)
			{
				num2 = (float)Math.Sqrt((double)(num + 1f));
				result.W = num2 * 0.5f;
				num2 = 0.5f / num2;
				result.X = (matrix.M23 - matrix.M32) * num2;
				result.Y = (matrix.M31 - matrix.M13) * num2;
				result.Z = (matrix.M12 - matrix.M21) * num2;
				return;
			}
			float num3;
			if (matrix.M11 >= matrix.M22 && matrix.M11 >= matrix.M33)
			{
				num2 = (float)Math.Sqrt((double)(1f + matrix.M11 - matrix.M22 - matrix.M33));
				num3 = 0.5f / num2;
				result.X = 0.5f * num2;
				result.Y = (matrix.M12 + matrix.M21) * num3;
				result.Z = (matrix.M13 + matrix.M31) * num3;
				result.W = (matrix.M23 - matrix.M32) * num3;
				return;
			}
			if (matrix.M22 > matrix.M33)
			{
				num2 = (float)Math.Sqrt((double)(1f + matrix.M22 - matrix.M11 - matrix.M33));
				num3 = 0.5f / num2;
				result.X = (matrix.M21 + matrix.M12) * num3;
				result.Y = 0.5f * num2;
				result.Z = (matrix.M32 + matrix.M23) * num3;
				result.W = (matrix.M31 - matrix.M13) * num3;
				return;
			}
			num2 = (float)Math.Sqrt((double)(1f + matrix.M33 - matrix.M11 - matrix.M22));
			num3 = 0.5f / num2;
			result.X = (matrix.M31 + matrix.M13) * num3;
			result.Y = (matrix.M32 + matrix.M23) * num3;
			result.Z = 0.5f * num2;
			result.W = (matrix.M12 - matrix.M21) * num3;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x000196C8 File Offset: 0x000178C8
		public static Quaternion CreateFromYawPitchRoll(float yaw, float pitch, float roll)
		{
			Quaternion result;
			Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll, out result);
			return result;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000196E0 File Offset: 0x000178E0
		public static void CreateFromYawPitchRoll(float yaw, float pitch, float roll, out Quaternion result)
		{
			float num = roll * 0.5f;
			float num2 = (float)Math.Sin((double)num);
			float num3 = (float)Math.Cos((double)num);
			float num4 = pitch * 0.5f;
			float num5 = (float)Math.Sin((double)num4);
			float num6 = (float)Math.Cos((double)num4);
			float num7 = yaw * 0.5f;
			float num8 = (float)Math.Sin((double)num7);
			float num9 = (float)Math.Cos((double)num7);
			result.X = num9 * num5 * num3 + num8 * num6 * num2;
			result.Y = num8 * num6 * num3 - num9 * num5 * num2;
			result.Z = num9 * num6 * num2 - num8 * num5 * num3;
			result.W = num9 * num6 * num3 + num8 * num5 * num2;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00019784 File Offset: 0x00017984
		public static Quaternion Divide(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Divide(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x000197A0 File Offset: 0x000179A0
		public static void Divide(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
		{
			float x = quaternion1.X;
			float y = quaternion1.Y;
			float z = quaternion1.Z;
			float w = quaternion1.W;
			float num = quaternion2.X * quaternion2.X + quaternion2.Y * quaternion2.Y + quaternion2.Z * quaternion2.Z + quaternion2.W * quaternion2.W;
			float num2 = 1f / num;
			float num3 = -quaternion2.X * num2;
			float num4 = -quaternion2.Y * num2;
			float num5 = -quaternion2.Z * num2;
			float num6 = quaternion2.W * num2;
			float num7 = y * num5 - z * num4;
			float num8 = z * num3 - x * num5;
			float num9 = x * num4 - y * num3;
			float num10 = x * num3 + y * num4 + z * num5;
			result.X = x * num6 + num3 * w + num7;
			result.Y = y * num6 + num4 * w + num8;
			result.Z = z * num6 + num5 * w + num9;
			result.W = w * num6 - num10;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x000198AF File Offset: 0x00017AAF
		public static float Dot(Quaternion quaternion1, Quaternion quaternion2)
		{
			return quaternion1.X * quaternion2.X + quaternion1.Y * quaternion2.Y + quaternion1.Z * quaternion2.Z + quaternion1.W * quaternion2.W;
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x000198E8 File Offset: 0x00017AE8
		public static void Dot(ref Quaternion quaternion1, ref Quaternion quaternion2, out float result)
		{
			result = quaternion1.X * quaternion2.X + quaternion1.Y * quaternion2.Y + quaternion1.Z * quaternion2.Z + quaternion1.W * quaternion2.W;
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00019924 File Offset: 0x00017B24
		public static Quaternion Inverse(Quaternion quaternion)
		{
			Quaternion result;
			Quaternion.Inverse(ref quaternion, out result);
			return result;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0001993C File Offset: 0x00017B3C
		public static void Inverse(ref Quaternion quaternion, out Quaternion result)
		{
			float num = quaternion.X * quaternion.X + quaternion.Y * quaternion.Y + quaternion.Z * quaternion.Z + quaternion.W * quaternion.W;
			float num2 = 1f / num;
			result.X = -quaternion.X * num2;
			result.Y = -quaternion.Y * num2;
			result.Z = -quaternion.Z * num2;
			result.W = quaternion.W * num2;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x000199C4 File Offset: 0x00017BC4
		public static Quaternion Lerp(Quaternion quaternion1, Quaternion quaternion2, float amount)
		{
			Quaternion result;
			Quaternion.Lerp(ref quaternion1, ref quaternion2, amount, out result);
			return result;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x000199E0 File Offset: 0x00017BE0
		public static void Lerp(ref Quaternion quaternion1, ref Quaternion quaternion2, float amount, out Quaternion result)
		{
			float num = 1f - amount;
			if (quaternion1.X * quaternion2.X + quaternion1.Y * quaternion2.Y + quaternion1.Z * quaternion2.Z + quaternion1.W * quaternion2.W >= 0f)
			{
				result.X = num * quaternion1.X + amount * quaternion2.X;
				result.Y = num * quaternion1.Y + amount * quaternion2.Y;
				result.Z = num * quaternion1.Z + amount * quaternion2.Z;
				result.W = num * quaternion1.W + amount * quaternion2.W;
			}
			else
			{
				result.X = num * quaternion1.X - amount * quaternion2.X;
				result.Y = num * quaternion1.Y - amount * quaternion2.Y;
				result.Z = num * quaternion1.Z - amount * quaternion2.Z;
				result.W = num * quaternion1.W - amount * quaternion2.W;
			}
			float num2 = result.X * result.X + result.Y * result.Y + result.Z * result.Z + result.W * result.W;
			float num3 = 1f / (float)Math.Sqrt((double)num2);
			result.X *= num3;
			result.Y *= num3;
			result.Z *= num3;
			result.W *= num3;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00019B64 File Offset: 0x00017D64
		public static Quaternion Slerp(Quaternion quaternion1, Quaternion quaternion2, float amount)
		{
			Quaternion result;
			Quaternion.Slerp(ref quaternion1, ref quaternion2, amount, out result);
			return result;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00019B80 File Offset: 0x00017D80
		public static void Slerp(ref Quaternion quaternion1, ref Quaternion quaternion2, float amount, out Quaternion result)
		{
			float num = quaternion1.X * quaternion2.X + quaternion1.Y * quaternion2.Y + quaternion1.Z * quaternion2.Z + quaternion1.W * quaternion2.W;
			float num2 = 1f;
			if (num < 0f)
			{
				num2 = -1f;
				num = -num;
			}
			float num3;
			float num4;
			if (num > 0.999999f)
			{
				num3 = 1f - amount;
				num4 = amount * num2;
			}
			else
			{
				float num5 = (float)Math.Acos((double)num);
				float num6 = (float)(1.0 / Math.Sin((double)num5));
				num3 = (float)Math.Sin((double)((1f - amount) * num5)) * num6;
				num4 = num2 * ((float)Math.Sin((double)(amount * num5)) * num6);
			}
			result.X = num3 * quaternion1.X + num4 * quaternion2.X;
			result.Y = num3 * quaternion1.Y + num4 * quaternion2.Y;
			result.Z = num3 * quaternion1.Z + num4 * quaternion2.Z;
			result.W = num3 * quaternion1.W + num4 * quaternion2.W;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00019C9C File Offset: 0x00017E9C
		public static Quaternion Subtract(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Subtract(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00019CB8 File Offset: 0x00017EB8
		public static void Subtract(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
		{
			result.X = quaternion1.X - quaternion2.X;
			result.Y = quaternion1.Y - quaternion2.Y;
			result.Z = quaternion1.Z - quaternion2.Z;
			result.W = quaternion1.W - quaternion2.W;
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00019D14 File Offset: 0x00017F14
		public static Quaternion Multiply(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Multiply(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00019D30 File Offset: 0x00017F30
		public static Quaternion Multiply(Quaternion quaternion1, float scaleFactor)
		{
			Quaternion result;
			Quaternion.Multiply(ref quaternion1, scaleFactor, out result);
			return result;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00019D48 File Offset: 0x00017F48
		public static void Multiply(ref Quaternion quaternion1, ref Quaternion quaternion2, out Quaternion result)
		{
			float x = quaternion1.X;
			float y = quaternion1.Y;
			float z = quaternion1.Z;
			float w = quaternion1.W;
			float x2 = quaternion2.X;
			float y2 = quaternion2.Y;
			float z2 = quaternion2.Z;
			float w2 = quaternion2.W;
			float num = y * z2 - z * y2;
			float num2 = z * x2 - x * z2;
			float num3 = x * y2 - y * x2;
			float num4 = x * x2 + y * y2 + z * z2;
			result.X = x * w2 + x2 * w + num;
			result.Y = y * w2 + y2 * w + num2;
			result.Z = z * w2 + z2 * w + num3;
			result.W = w * w2 - num4;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00019E05 File Offset: 0x00018005
		public static void Multiply(ref Quaternion quaternion1, float scaleFactor, out Quaternion result)
		{
			result.X = quaternion1.X * scaleFactor;
			result.Y = quaternion1.Y * scaleFactor;
			result.Z = quaternion1.Z * scaleFactor;
			result.W = quaternion1.W * scaleFactor;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00019E3F File Offset: 0x0001803F
		public static Quaternion Negate(Quaternion quaternion)
		{
			return new Quaternion(-quaternion.X, -quaternion.Y, -quaternion.Z, -quaternion.W);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00019E62 File Offset: 0x00018062
		public static void Negate(ref Quaternion quaternion, out Quaternion result)
		{
			result.X = -quaternion.X;
			result.Y = -quaternion.Y;
			result.Z = -quaternion.Z;
			result.W = -quaternion.W;
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00019E98 File Offset: 0x00018098
		public static Quaternion Normalize(Quaternion quaternion)
		{
			Quaternion result;
			Quaternion.Normalize(ref quaternion, out result);
			return result;
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00019EB0 File Offset: 0x000180B0
		public static void Normalize(ref Quaternion quaternion, out Quaternion result)
		{
			float num = 1f / (float)Math.Sqrt((double)(quaternion.X * quaternion.X + quaternion.Y * quaternion.Y + quaternion.Z * quaternion.Z + quaternion.W * quaternion.W));
			result.X = quaternion.X * num;
			result.Y = quaternion.Y * num;
			result.Z = quaternion.Z * num;
			result.W = quaternion.W * num;
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00019F3C File Offset: 0x0001813C
		public static Quaternion operator +(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Add(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00019F58 File Offset: 0x00018158
		public static Quaternion operator /(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Divide(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00019F71 File Offset: 0x00018171
		public static bool operator ==(Quaternion quaternion1, Quaternion quaternion2)
		{
			return quaternion1.Equals(quaternion2);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00019F7B File Offset: 0x0001817B
		public static bool operator !=(Quaternion quaternion1, Quaternion quaternion2)
		{
			return !quaternion1.Equals(quaternion2);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00019F88 File Offset: 0x00018188
		public static Quaternion operator *(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Multiply(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00019FA4 File Offset: 0x000181A4
		public static Quaternion operator *(Quaternion quaternion1, float scaleFactor)
		{
			Quaternion result;
			Quaternion.Multiply(ref quaternion1, scaleFactor, out result);
			return result;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00019FBC File Offset: 0x000181BC
		public static Quaternion operator -(Quaternion quaternion1, Quaternion quaternion2)
		{
			Quaternion result;
			Quaternion.Subtract(ref quaternion1, ref quaternion2, out result);
			return result;
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00019FD8 File Offset: 0x000181D8
		public static Quaternion operator -(Quaternion quaternion)
		{
			Quaternion result;
			Quaternion.Negate(ref quaternion, out result);
			return result;
		}

		// Token: 0x040005B3 RID: 1459
		public float X;

		// Token: 0x040005B4 RID: 1460
		public float Y;

		// Token: 0x040005B5 RID: 1461
		public float Z;

		// Token: 0x040005B6 RID: 1462
		public float W;

		// Token: 0x040005B7 RID: 1463
		private static Quaternion identity = new Quaternion(0f, 0f, 0f, 1f);
	}
}
