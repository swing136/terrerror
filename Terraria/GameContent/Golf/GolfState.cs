using System;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Terraria.GameContent.Golf
{
	// Token: 0x020006C7 RID: 1735
	public class GolfState
	{
		// Token: 0x06003792 RID: 14226 RVA: 0x005EC2EB File Offset: 0x005EA4EB
		private void UpdateScoreTime()
		{
			if (this.golfScoreTime < this.golfScoreTimeMax)
			{
				this.golfScoreTime++;
			}
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x005EC309 File Offset: 0x005EA509
		public void ResetScoreTime()
		{
			this.golfScoreTime = 0;
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x005EC312 File Offset: 0x005EA512
		public void SetScoreTime()
		{
			this.golfScoreTime = this.golfScoreTimeMax;
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06003795 RID: 14229 RVA: 0x005EC320 File Offset: 0x005EA520
		public float ScoreAdjustment
		{
			get
			{
				return (float)this.golfScoreTime / (float)this.golfScoreTimeMax;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06003796 RID: 14230 RVA: 0x005EC331 File Offset: 0x005EA531
		public bool ShouldScoreHole
		{
			get
			{
				return this.golfScoreTime >= this.golfScoreDelay;
			}
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x005EC344 File Offset: 0x005EA544
		public bool TryGetCameraTrackingPosition(out Vector2 cameraPosition)
		{
			Projectile lastHitBall = this.GetLastHitBall();
			if (lastHitBall != null && this._waitingForBallToSettle)
			{
				cameraPosition = lastHitBall.Center;
				return true;
			}
			if (this._lastRecordedBallTime + 2.0 >= Main.gameTimeCache.TotalGameTime.TotalSeconds && lastHitBall == null && this._lastRecordedBallLocation != null)
			{
				cameraPosition = this._lastRecordedBallLocation.Value;
				return true;
			}
			cameraPosition = default(Vector2);
			return false;
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x005EC3C0 File Offset: 0x005EA5C0
		public void WorldClear()
		{
			this._lastHitGolfBall = null;
			this._lastRecordedBallLocation = null;
			this._lastRecordedBallTime = 0.0;
			this._lastRecordedSwingCount = 0;
			this._waitingForBallToSettle = false;
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x005EC3F2 File Offset: 0x005EA5F2
		public void CancelBallTracking()
		{
			this._waitingForBallToSettle = false;
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x005EC3FC File Offset: 0x005EA5FC
		public void RecordSwing(Projectile golfBall)
		{
			this._lastSwingPosition = golfBall.position;
			this._lastHitGolfBall = golfBall;
			this._lastRecordedSwingCount = (int)golfBall.ai[1];
			this._waitingForBallToSettle = true;
			int golfBallId = this.GetGolfBallId(golfBall);
			if (this._hitRecords[golfBallId] == null || this._lastRecordedSwingCount == 1)
			{
				this._hitRecords[golfBallId] = new GolfBallTrackRecord();
			}
			this._hitRecords[golfBallId].RecordHit(golfBall.position);
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x005EC46D File Offset: 0x005EA66D
		private int GetGolfBallId(Projectile golfBall)
		{
			return golfBall.whoAmI;
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x005EC478 File Offset: 0x005EA678
		public Projectile GetLastHitBall()
		{
			if (this._lastHitGolfBall == null || !this._lastHitGolfBall.active || !ProjectileID.Sets.IsAGolfBall[this._lastHitGolfBall.type] || this._lastHitGolfBall.owner != Main.myPlayer || this._lastRecordedSwingCount != (int)this._lastHitGolfBall.ai[1])
			{
				return null;
			}
			return this._lastHitGolfBall;
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x005EC4E0 File Offset: 0x005EA6E0
		public void Update()
		{
			this.UpdateScoreTime();
			Projectile lastHitBall = this.GetLastHitBall();
			if (lastHitBall == null)
			{
				this._waitingForBallToSettle = false;
				return;
			}
			if (this._waitingForBallToSettle)
			{
				this._waitingForBallToSettle = ((int)lastHitBall.localAI[1] == 1);
			}
			bool flag = false;
			int type = Main.LocalPlayer.HeldItem.type;
			if (type == 3611)
			{
				flag = true;
			}
			if (!Item.IsAGolfingItem(Main.LocalPlayer.HeldItem) && !flag)
			{
				this._waitingForBallToSettle = false;
			}
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x005EC558 File Offset: 0x005EA758
		public void RecordBallInfo(Projectile golfBall)
		{
			if (this.GetLastHitBall() != golfBall || !this._waitingForBallToSettle)
			{
				return;
			}
			this._lastRecordedBallLocation = new Vector2?(golfBall.Center);
			this._lastRecordedBallTime = Main.gameTimeCache.TotalGameTime.TotalSeconds;
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x005EC5A0 File Offset: 0x005EA7A0
		public void LandBall(Projectile golfBall)
		{
			int golfBallId = this.GetGolfBallId(golfBall);
			GolfBallTrackRecord golfBallTrackRecord = this._hitRecords[golfBallId];
			if (golfBallTrackRecord == null)
			{
				return;
			}
			golfBallTrackRecord.RecordHit(golfBall.position);
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x005EC5D0 File Offset: 0x005EA7D0
		public int GetGolfBallScore(Projectile golfBall)
		{
			int golfBallId = this.GetGolfBallId(golfBall);
			GolfBallTrackRecord golfBallTrackRecord = this._hitRecords[golfBallId];
			if (golfBallTrackRecord == null)
			{
				return 0;
			}
			return (int)((float)golfBallTrackRecord.GetAccumulatedScore() * this.ScoreAdjustment);
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x005EC604 File Offset: 0x005EA804
		public void ResetGolfBall()
		{
			Projectile lastHitBall = this.GetLastHitBall();
			if (lastHitBall == null)
			{
				return;
			}
			if (Vector2.Distance(lastHitBall.position, this._lastSwingPosition) < 1f)
			{
				return;
			}
			lastHitBall.position = this._lastSwingPosition;
			lastHitBall.velocity = Vector2.Zero;
			lastHitBall.ai[1] += 1f;
			lastHitBall.netUpdate2 = true;
			this._lastRecordedSwingCount = (int)lastHitBall.ai[1];
		}

		// Token: 0x040065AC RID: 26028
		private const int BALL_RETURN_PENALTY = 1;

		// Token: 0x040065AD RID: 26029
		private int golfScoreTime;

		// Token: 0x040065AE RID: 26030
		private int golfScoreTimeMax = 3600;

		// Token: 0x040065AF RID: 26031
		private int golfScoreDelay = 90;

		// Token: 0x040065B0 RID: 26032
		private double _lastRecordedBallTime;

		// Token: 0x040065B1 RID: 26033
		private Vector2? _lastRecordedBallLocation;

		// Token: 0x040065B2 RID: 26034
		private bool _waitingForBallToSettle;

		// Token: 0x040065B3 RID: 26035
		private Vector2 _lastSwingPosition;

		// Token: 0x040065B4 RID: 26036
		private Projectile _lastHitGolfBall;

		// Token: 0x040065B5 RID: 26037
		private int _lastRecordedSwingCount;

		// Token: 0x040065B6 RID: 26038
		private GolfBallTrackRecord[] _hitRecords = new GolfBallTrackRecord[1000];
	}
}
