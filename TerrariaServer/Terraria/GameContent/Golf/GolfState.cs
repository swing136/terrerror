using System;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Terraria.GameContent.Golf
{
	// Token: 0x02000852 RID: 2130
	public class GolfState
	{
		// Token: 0x06004364 RID: 17252 RVA: 0x0064713F File Offset: 0x0064533F
		private void UpdateScoreTime()
		{
			if (this.golfScoreTime < this.golfScoreTimeMax)
			{
				this.golfScoreTime++;
			}
		}

		// Token: 0x06004365 RID: 17253 RVA: 0x0064715D File Offset: 0x0064535D
		public void ResetScoreTime()
		{
			this.golfScoreTime = 0;
		}

		// Token: 0x06004366 RID: 17254 RVA: 0x00647166 File Offset: 0x00645366
		public void SetScoreTime()
		{
			this.golfScoreTime = this.golfScoreTimeMax;
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06004367 RID: 17255 RVA: 0x00647174 File Offset: 0x00645374
		public float ScoreAdjustment
		{
			get
			{
				return (float)this.golfScoreTime / (float)this.golfScoreTimeMax;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06004368 RID: 17256 RVA: 0x00647185 File Offset: 0x00645385
		public bool ShouldScoreHole
		{
			get
			{
				return this.golfScoreTime >= this.golfScoreDelay;
			}
		}

		// Token: 0x06004369 RID: 17257 RVA: 0x00647198 File Offset: 0x00645398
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

		// Token: 0x0600436A RID: 17258 RVA: 0x00647214 File Offset: 0x00645414
		public void WorldClear()
		{
			this._lastHitGolfBall = null;
			this._lastRecordedBallLocation = null;
			this._lastRecordedBallTime = 0.0;
			this._lastRecordedSwingCount = 0;
			this._waitingForBallToSettle = false;
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x00647246 File Offset: 0x00645446
		public void CancelBallTracking()
		{
			this._waitingForBallToSettle = false;
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x00647250 File Offset: 0x00645450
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

		// Token: 0x0600436D RID: 17261 RVA: 0x006472C1 File Offset: 0x006454C1
		private int GetGolfBallId(Projectile golfBall)
		{
			return golfBall.whoAmI;
		}

		// Token: 0x0600436E RID: 17262 RVA: 0x006472CC File Offset: 0x006454CC
		public Projectile GetLastHitBall()
		{
			if (this._lastHitGolfBall == null || !this._lastHitGolfBall.active || !ProjectileID.Sets.IsAGolfBall[this._lastHitGolfBall.type] || this._lastHitGolfBall.owner != Main.myPlayer || this._lastRecordedSwingCount != (int)this._lastHitGolfBall.ai[1])
			{
				return null;
			}
			return this._lastHitGolfBall;
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x00647334 File Offset: 0x00645534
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

		// Token: 0x06004370 RID: 17264 RVA: 0x006473AC File Offset: 0x006455AC
		public void RecordBallInfo(Projectile golfBall)
		{
			if (this.GetLastHitBall() != golfBall || !this._waitingForBallToSettle)
			{
				return;
			}
			this._lastRecordedBallLocation = new Vector2?(golfBall.Center);
			this._lastRecordedBallTime = Main.gameTimeCache.TotalGameTime.TotalSeconds;
		}

		// Token: 0x06004371 RID: 17265 RVA: 0x006473F4 File Offset: 0x006455F4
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

		// Token: 0x06004372 RID: 17266 RVA: 0x00647424 File Offset: 0x00645624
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

		// Token: 0x06004373 RID: 17267 RVA: 0x00647458 File Offset: 0x00645658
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

		// Token: 0x04006E8C RID: 28300
		private const int BALL_RETURN_PENALTY = 1;

		// Token: 0x04006E8D RID: 28301
		private int golfScoreTime;

		// Token: 0x04006E8E RID: 28302
		private int golfScoreTimeMax = 3600;

		// Token: 0x04006E8F RID: 28303
		private int golfScoreDelay = 90;

		// Token: 0x04006E90 RID: 28304
		private double _lastRecordedBallTime;

		// Token: 0x04006E91 RID: 28305
		private Vector2? _lastRecordedBallLocation;

		// Token: 0x04006E92 RID: 28306
		private bool _waitingForBallToSettle;

		// Token: 0x04006E93 RID: 28307
		private Vector2 _lastSwingPosition;

		// Token: 0x04006E94 RID: 28308
		private Projectile _lastHitGolfBall;

		// Token: 0x04006E95 RID: 28309
		private int _lastRecordedSwingCount;

		// Token: 0x04006E96 RID: 28310
		private GolfBallTrackRecord[] _hitRecords = new GolfBallTrackRecord[1000];
	}
}
