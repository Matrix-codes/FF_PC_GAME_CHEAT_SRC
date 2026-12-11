using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace EazXPanel.Controls;

/// <summary>
/// Renders subtle 60fps crimson atmospheric glow and drifting ember particles
/// using pre-frozen brushes to keep frame pacing completely smooth.
/// </summary>
public class AmbientBackdrop : FrameworkElement
{
    private readonly struct Particle
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Vx;
        public readonly double Vy;
        public readonly double Radius;
        public readonly int BrushIndex;

        public Particle(double x, double y, double vx, double vy, double radius, int brushIndex)
        {
            X = x;
            Y = y;
            Vx = vx;
            Vy = vy;
            Radius = radius;
            BrushIndex = brushIndex;
        }
    }

    private readonly List<Particle> _particles = new();
    private readonly Random _rng = new(42);
    private readonly Brush[] _particleBrushes;
    private readonly RadialGradientBrush _glowBrush;
    private bool _initialized;

    public AmbientBackdrop()
    {
        IsHitTestVisible = false;

        _particleBrushes = new Brush[4];
        byte[] alphas = { 24, 36, 48, 62 };
        for (int i = 0; i < alphas.Length; i++)
        {
            var b = new SolidColorBrush(Color.FromArgb(alphas[i], 225, 48, 56));
            b.Freeze();
            _particleBrushes[i] = b;
        }

        _glowBrush = new RadialGradientBrush
        {
            Center = new Point(0.52, 0.62),
            GradientOrigin = new Point(0.52, 0.62),
            RadiusX = 0.65,
            RadiusY = 0.65
        };
        _glowBrush.GradientStops.Add(new GradientStop(Color.FromArgb(40, 175, 22, 30), 0.0));
        _glowBrush.GradientStops.Add(new GradientStop(Color.FromArgb(14, 130, 14, 22), 0.55));
        _glowBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 9, 9, 11), 1.0));
        _glowBrush.Freeze();
    }

    public void Tick(double dtSeconds)
    {
        double w = ActualWidth;
        double h = ActualHeight;
        if (w <= 0 || h <= 0) return;

        if (!_initialized)
        {
            _initialized = true;
            for (int i = 0; i < 24; i++)
            {
                _particles.Add(new Particle(
                    _rng.NextDouble() * w,
                    _rng.NextDouble() * h,
                    (_rng.NextDouble() - 0.5) * 14.0,
                    -6.0 - _rng.NextDouble() * 12.0,
                    1.0 + _rng.NextDouble() * 1.4,
                    _rng.Next(0, _particleBrushes.Length)));
            }
        }

        for (int i = 0; i < _particles.Count; i++)
        {
            var p = _particles[i];
            double nx = p.X + p.Vx * dtSeconds;
            double ny = p.Y + p.Vy * dtSeconds;

            if (nx < -8) nx = w + 8;
            if (nx > w + 8) nx = -8;
            if (ny < -8) ny = h + 8;

            _particles[i] = new Particle(nx, ny, p.Vx, p.Vy, p.Radius, p.BrushIndex);
        }

        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        double w = ActualWidth;
        double h = ActualHeight;
        if (w <= 0 || h <= 0) return;

        dc.DrawRectangle(_glowBrush, null, new Rect(0, 0, w, h));

        foreach (var p in _particles)
        {
            dc.DrawEllipse(_particleBrushes[p.BrushIndex], null, new Point(p.X, p.Y), p.Radius, p.Radius);
        }
    }
}
