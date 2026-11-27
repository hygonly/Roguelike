using Sirenix.OdinInspector;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace HYG.Physics
{
    [Serializable]
    public struct Bounds
    {
        public Vector2 Position => mPosition;
        public Vector2 Center => mCenter;
        public Vector2 CenterOffset => mCenterOffset;
        public Vector2 Size => mSize;
        public float Radius => mRadius;
        public Defines.BoundsType BoundsType => mBoundsType;

        [SerializeField] private Defines.BoundsType mBoundsType;

        [SerializeField] private Vector2 mCenter;
        [SerializeField] private Vector2 mCenterOffset;
        [SerializeField] private Vector2 mSize;
        [SerializeField] private float mRadius;
        [ReadOnly] private Vector2 mPosition;

        public void SetCurrentPosition(Vector2 _position)
        {
            mPosition = _position;
        }
    }

    public static class PhysicsQuery
    {
        public static bool Overlap(this Bounds _a, Bounds _b)
        {
            if (_a.BoundsType == Defines.BoundsType.Box && _b.BoundsType == Defines.BoundsType.Box)
            {
                return OverlapBoxToBox(_a, _b);
            }
            else if (_a.BoundsType == Defines.BoundsType.Box && _b.BoundsType == Defines.BoundsType.Circle)
            {
                return OverlapBoxToCircle(_a, _b);
            }
            else if (_b.BoundsType == Defines.BoundsType.Circle && _a.BoundsType == Defines.BoundsType.Box)
            {
                return OverlapBoxToCircle(_b, _a);
            }
            else if (_a.BoundsType == Defines.BoundsType.Circle && _b.BoundsType == Defines.BoundsType.Circle)
            {
                return OverlapCircleToCircle(_a, _b);
            }

            return false;
        }

        public static bool OverlapBoxToBox(this Bounds _a, Bounds _b)
        {
            Vector2 aCenter = _a.Position + _a.CenterOffset;
            Vector2 bCenter = _b.Position + _b.CenterOffset;

            var delta = aCenter - bCenter;
            Vector2 halfSizeSum = (_a.Size + _b.Size) * 0.5f;

            return Mathf.Abs(delta.x) <= halfSizeSum.x && Mathf.Abs(delta.y) <= halfSizeSum.y;
        }

        public static bool OverlapCircleToCircle(this Bounds _a, Bounds _b)
        {
            Vector2 aCenter = _a.Position + _a.CenterOffset;
            Vector2 bCenter = _b.Position + _b.CenterOffset;
            float radiusSum = _a.Radius + _b.Radius;

            return (aCenter - bCenter).sqrMagnitude <= radiusSum * radiusSum;
        }

        public static bool OverlapBoxToCircle(this Bounds _box, Bounds _circle)
        {
            Vector2 boxCenter = _box.Position + _box.CenterOffset;
            Vector2 circleCenter = _circle.Position + _circle.CenterOffset;

            Vector2 halfSize = _box.Size * 0.5f;
            Vector2 min = boxCenter - halfSize;
            Vector2 max = boxCenter + halfSize;

            var circleCenterX = Mathf.Clamp(circleCenter.x, min.x, max.x);
            var circleCenterY = Mathf.Clamp(circleCenter.y, min.y, max.y);
            Vector2 closestPoint = new Vector2(circleCenterX, circleCenterY);

            float distanceSquared = (circleCenter - closestPoint).sqrMagnitude;
            return distanceSquared <= _circle.Radius * _circle.Radius;
        }
    }
}
