import { Rectangle } from "./rectangle.js";
import { Vector2 } from "./vector2.js";

export class RectangleExtensions {

    public static GetIntersectionDepth(rectA: Rectangle, rectB: Rectangle): Vector2 {
        const halfWidthA: number = rectA.Width / 2.0;
        const halfHeightA: number = rectA.Height / 2.0;
        const halfWidthB: number = rectB.Width / 2.0;
        const halfHeightB: number = rectB.Height / 2.0;
        const centerA: Vector2 = new Vector2(rectA.Left + halfWidthA, rectA.Top + halfHeightA);
        const centerB: Vector2 = new Vector2(rectB.Left + halfWidthB, rectB.Top + halfHeightB);
        const distanceX: number = centerA.X - centerB.X;
        const distanceY: number = centerA.Y - centerB.Y;
        const minDistanceX: number = halfWidthA + halfWidthB;
        const minDistanceY: number = halfHeightA + halfHeightB;
        if (Math.abs(distanceX) >= minDistanceX || Math.abs(distanceY) >= minDistanceY)
            return Vector2.Zero;
        const depthX: number = distanceX > 0 ? minDistanceX - distanceX : -minDistanceX - distanceX;
        const depthY: number = distanceY > 0 ? minDistanceY - distanceY : -minDistanceY - distanceY;
        return new Vector2(depthX, depthY);
    }

    public static GetBottomCenter(rect: Rectangle): Vector2 {
        return new Vector2(rect.X + rect.Width / 2.0, rect.Bottom);
    }
}
