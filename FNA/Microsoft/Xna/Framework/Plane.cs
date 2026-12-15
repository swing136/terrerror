using System;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Xna.Framework.Design;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200002D RID: 45
	[TypeConverter(typeof(PlaneConverter))]
	[DebuggerDisplay("{DebugDisplayString,nq}")]
	[Serializable]
	public struct Plane : IEquatable<Plane>
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x000188D3 File Offset: 0x00016AD3
		internal string DebugDisplayString
		{
			get
			{
				return this.Normal.DebugDisplayString + " " + this.D.ToString();
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000188F5 File Offset: 0x00016AF5
		public Plane(Vector4 value)
		{
			this = new Plane(new Vector3(value.X, value.Y, value.Z), value.W);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0001891A File Offset: 0x00016B1A
		public Plane(Vector3 normal, float d)
		{
			this.Normal = normal;
			this.D = d;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0001892C File Offset: 0x00016B2C
		public Plane(Vector3 a, Vector3 b, Vector3 c)
		{
			Vector3 vector = b - a;
			Vector3 vector2 = c - a;
			Vector3 vector3 = Vector3.Cross(vector, vector2);
			Vector3.Normalize(ref vector3, out this.Normal);
			this.D = -Vector3.Dot(this.Normal, a);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0001896F File Offset: 0x00016B6F
		public Plane(float a, float b, float c, float d)
		{
			this = new Plane(new Vector3(a, b, c), d);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00018984 File Offset: 0x00016B84
		public float Dot(Vector4 value)
		{
			return this.Normal.X * value.X + this.Normal.Y * value.Y + this.Normal.Z * value.Z + this.D * value.W;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x000189D8 File Offset: 0x00016BD8
		public void Dot(ref Vector4 value, out float result)
		{
			result = this.Normal.X * value.X + this.Normal.Y * value.Y + this.Normal.Z * value.Z + this.D * value.W;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00018A30 File Offset: 0x00016C30
		public float DotCoordinate(Vector3 value)
		{
			return this.Normal.X * value.X + this.Normal.Y * value.Y + this.Normal.Z * value.Z + this.D;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00018A7C File Offset: 0x00016C7C
		public void DotCoordinate(ref Vector3 value, out float result)
		{
			result = this.Normal.X * value.X + this.Normal.Y * value.Y + this.Normal.Z * value.Z + this.D;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00018ACA File Offset: 0x00016CCA
		public float DotNormal(Vector3 value)
		{
			return this.Normal.X * value.X + this.Normal.Y * value.Y + this.Normal.Z * value.Z;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00018B04 File Offset: 0x00016D04
		public void DotNormal(ref Vector3 value, out float result)
		{
			result = this.Normal.X * value.X + this.Normal.Y * value.Y + this.Normal.Z * value.Z;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00018B40 File Offset: 0x00016D40
		public void Normalize()
		{
			float num = this.Normal.Length();
			float num2 = 1f / num;
			Vector3.Multiply(ref this.Normal, num2, out this.Normal);
			this.D *= num2;
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00018B81 File Offset: 0x00016D81
		public PlaneIntersectionType Intersects(BoundingBox box)
		{
			return box.Intersects(this);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00018B90 File Offset: 0x00016D90
		public void Intersects(ref BoundingBox box, out PlaneIntersectionType result)
		{
			box.Intersects(ref this, out result);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00018B9A File Offset: 0x00016D9A
		public PlaneIntersectionType Intersects(BoundingSphere sphere)
		{
			return sphere.Intersects(this);
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00018BA9 File Offset: 0x00016DA9
		public void Intersects(ref BoundingSphere sphere, out PlaneIntersectionType result)
		{
			sphere.Intersects(ref this, out result);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00018BB3 File Offset: 0x00016DB3
		public PlaneIntersectionType Intersects(BoundingFrustum frustum)
		{
			return frustum.Intersects(this);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00018BC4 File Offset: 0x00016DC4
		internal PlaneIntersectionType Intersects(ref Vector3 point)
		{
			float num;
			this.DotCoordinate(ref point, out num);
			if (num > 0f)
			{
				return PlaneIntersectionType.Front;
			}
			if (num < 0f)
			{
				return PlaneIntersectionType.Back;
			}
			return PlaneIntersectionType.Intersecting;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00018BF0 File Offset: 0x00016DF0
		public static Plane Normalize(Plane value)
		{
			Plane result;
			Plane.Normalize(ref value, out result);
			return result;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00018C08 File Offset: 0x00016E08
		public static void Normalize(ref Plane value, out Plane result)
		{
			float num = value.Normal.Length();
			float num2 = 1f / num;
			Vector3.Multiply(ref value.Normal, num2, out result.Normal);
			result.D = value.D * num2;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00018C4C File Offset: 0x00016E4C
		public static Plane Transform(Plane plane, Matrix matrix)
		{
			Plane result;
			Plane.Transform(ref plane, ref matrix, out result);
			return result;
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00018C68 File Offset: 0x00016E68
		public static void Transform(ref Plane plane, ref Matrix matrix, out Plane result)
		{
			Matrix matrix2;
			Matrix.Invert(ref matrix, out matrix2);
			Matrix.Transpose(ref matrix2, out matrix2);
			Vector4 vector = new Vector4(plane.Normal, plane.D);
			Vector4 value;
			Vector4.Transform(ref vector, ref matrix2, out value);
			result = new Plane(value);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x00018CB0 File Offset: 0x00016EB0
		public static Plane Transform(Plane plane, Quaternion rotation)
		{
			Plane result;
			Plane.Transform(ref plane, ref rotation, out result);
			return result;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00018CC9 File Offset: 0x00016EC9
		public static void Transform(ref Plane plane, ref Quaternion rotation, out Plane result)
		{
			Vector3.Transform(ref plane.Normal, ref rotation, out result.Normal);
			result.D = plane.D;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00018CE9 File Offset: 0x00016EE9
		public static bool operator !=(Plane plane1, Plane plane2)
		{
			return !plane1.Equals(plane2);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00018CF6 File Offset: 0x00016EF6
		public static bool operator ==(Plane plane1, Plane plane2)
		{
			return plane1.Equals(plane2);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00018D00 File Offset: 0x00016F00
		public override bool Equals(object obj)
		{
			return obj is Plane && this.Equals((Plane)obj);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00018D18 File Offset: 0x00016F18
		public bool Equals(Plane other)
		{
			return this.Normal == other.Normal && this.D == other.D;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00018D3D File Offset: 0x00016F3D
		public override int GetHashCode()
		{
			return this.Normal.GetHashCode() ^ this.D.GetHashCode();
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00018D5C File Offset: 0x00016F5C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{Normal:",
				this.Normal.ToString(),
				" D:",
				this.D.ToString(),
				"}"
			});
		}

		// Token: 0x040005A4 RID: 1444
		public Vector3 Normal;

		// Token: 0x040005A5 RID: 1445
		public float D;
	}
}
