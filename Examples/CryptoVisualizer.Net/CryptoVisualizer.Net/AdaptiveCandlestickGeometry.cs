using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;

namespace CryptoVisualizer.Net;

internal sealed class AdaptiveCandlestickGeometry : CandlestickGeometry
{
    public override void Draw(SkiaSharpDrawingContext context)
    {
        if (Width <= 0)
            return;

        var paint = context.ActiveSkiaPaint;
        var originalStroke = paint.StrokeWidth;
        var maxStroke = Width * 0.2f;
        if (!paint.IsStroke || originalStroke <= maxStroke)
        {
            base.Draw(context);
            return;
        }

        // Keep the outline inside the gap reserved between candle bodies.
        paint.StrokeWidth = maxStroke;
        try
        {
            base.Draw(context);
        }
        finally
        {
            paint.StrokeWidth = originalStroke;
        }
    }
}
