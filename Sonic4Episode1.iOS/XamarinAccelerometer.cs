using System;
using CoreMotion;
using Foundation;
using Sonic4Episode1.Abstraction;

namespace Sonic4Episode1.iOS
{
    public class XamarinAccelerometer : IAccelerometer
    {
        private readonly CMMotionManager _motionManager = new CMMotionManager();

        public event EventHandler<AccelerometerChangeEventArgs> ReadingChanged;

        public bool IsSupported()
        {
            return _motionManager.AccelerometerAvailable;
        }

        public bool Initialize()
        {
            if (_motionManager.AccelerometerAvailable && !_motionManager.AccelerometerActive)
            {
                _motionManager.AccelerometerUpdateInterval = 1.0 / 60.0;
                _motionManager.StartAccelerometerUpdates(NSOperationQueue.CurrentQueue ?? NSOperationQueue.MainQueue, (data, error) =>
                {
                    if (data != null)
                    {
                        ReadingChanged?.Invoke(this, new AccelerometerChangeEventArgs()
                        {
                            X = (float)data.Acceleration.Y,
                            Y = (float)(-data.Acceleration.X),
                            Z = (float)data.Acceleration.Z
                        });

                    }
                });
            }
            return true;
        }
    }
}
