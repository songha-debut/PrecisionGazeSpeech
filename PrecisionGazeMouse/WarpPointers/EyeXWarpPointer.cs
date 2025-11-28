using System;
using System.Diagnostics;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;
//using Tobii.Interaction;
using Tobii.Research;


namespace PrecisionGazeMouse.WarpPointers
{
    class EyeXWarpPointer : WarpPointer
    {
        // 修改为 Tobii Pro Fusion SDK 的流对象
        IEyeTracker eyeTracker;
        Point warpPoint;
        Point[] samples;
        int sampleIndex;
        int sampleCount;
        bool setNewWarp;

        public int Sensitivity { get; set; }

        public EyeXWarpPointer(int sensitivity)
        {
            samples = new Point[5];
            Sensitivity = sensitivity;

            // 初始化 Tobii Pro Fusion SDK 的流对象
            var eyeTrackers = EyeTrackingOperations.FindAllEyeTrackers();
            if (eyeTrackers.Count > 0)
            {
                var eyeTracker = eyeTrackers[0];
                if (eyeTrackers.Count > 0)
                {
                    eyeTracker = eyeTrackers[0];
                    eyeTracker.GazeDataReceived += UpdateGazePosition;
                }
            }
        }

        public bool IsStarted()
        {

            return true;
        }

        public bool IsWarpReady()
        {
            return sampleCount > samples.Length;
        }

        // 修改事件处理方法的参数类型
        protected void UpdateGazePosition(object s, GazeDataEventArgs e)
        {
            // 增加样本计数和索引
            sampleCount++;
            sampleIndex++;
            if (sampleIndex >= samples.Length)
                sampleIndex = 0;

            // 检查左眼注视点数据是否有效
            if (e.LeftEye.GazePoint.Validity == Validity.Valid)
            {
                try
                {
                    // 获取主屏幕的宽度和高度
                    int screenWidth = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;
                    int screenHeight = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;

                    // 获取归一化的 X 和 Y 坐标
                    float normalizedX = e.LeftEye.GazePoint.PositionOnDisplayArea.X;
                    float normalizedY = e.LeftEye.GazePoint.PositionOnDisplayArea.Y;

                    // 将归一化坐标转换为屏幕上的实际坐标
                    int x = (int)(normalizedX * screenWidth);
                    int y = (int)(normalizedY * screenHeight);

                    // 将转换后的坐标存储到样本数组中
                    samples[sampleIndex] = new Point(x, y);

                   
                }
                catch (Exception ex)
                {
                    // 处理可能出现的异常，例如屏幕信息获取失败
                    Console.WriteLine($"Error updating gaze position: {ex.Message}");
                }
            }
        }

        public Point calculateSmoothedPoint()
        {
            return calculateTrimmedMean();
        }

        private Point calculateMean()
        {
            Point p = new Point(0, 0);
            for (int i = 0; i < samples.Length; i++)
            {
                p.X += samples[i].X;
                p.Y += samples[i].Y;
            }
            p.X /= samples.Length;
            p.Y /= samples.Length;

            return p;
        }

        private Point calculateTrimmedMean()
        {
            Point p = calculateMean();

            // Find the furthest point from the mean
            double maxDist = 0;
            int maxIndex = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                double dist = Math.Pow(samples[i].X - p.X, 2) + Math.Pow(samples[i].Y - p.Y, 2);
                if (dist > maxDist)
                {
                    maxDist = dist;
                    maxIndex = i;
                }
            }

            // Calculate a new mean without the furthest point
            p = new Point(0, 0);
            for (int i = 0; i < samples.Length; i++)
            {
                if (i != maxIndex)
                {
                    p.X += samples[i].X;
                    p.Y += samples[i].Y;
                }
            }
            p.X /= (samples.Length - 1);
            p.Y /= (samples.Length - 1);

            return p;
        }

        private double calculateStdDev()
        {
            Point u = calculateMean();

            double o = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                Point delta = Point.Subtract(samples[i], new System.Drawing.Size(u));
                o += Math.Pow(delta.X, 2) + Math.Pow(delta.Y, 2);
            }
            return Math.Sqrt(o / samples.Length);
        }

        public override String ToString()
        {
            return String.Format("({0:0}, {1:0})", samples[sampleIndex].X, samples[sampleIndex].Y);
        }

        public Point GetGazePoint()
        {
            return samples[sampleIndex];
        }

        public int GetSampleCount()
        {
            return sampleCount;
        }

        public Point GetWarpPoint()
        {
            return warpPoint;
        }

        public Point GetNextPoint(Point currentPoint)
        {
            Point smoothedPoint = calculateSmoothedPoint();
            Point delta = Point.Subtract(smoothedPoint, new System.Drawing.Size(warpPoint)); // whenever there is a big change from the past
            double distance = Math.Sqrt(Math.Pow(delta.X, 2) + Math.Pow(delta.Y, 2));
            if (!setNewWarp && distance > Sensitivity)
            {
                sampleCount = 0;
                setNewWarp = true;
            }

            if (setNewWarp && IsWarpReady())
            {
                warpPoint = smoothedPoint;
                setNewWarp = false;
            }

            return warpPoint;
        }

        public void Dispose()
        {
            // 取消订阅事件
            if (eyeTracker != null)
            {
                eyeTracker.GazeDataReceived -= UpdateGazePosition;
            }
        }

        public void RefreshTracking()
        {
            sampleCount = 0;
            setNewWarp = true;
        }
    }
}