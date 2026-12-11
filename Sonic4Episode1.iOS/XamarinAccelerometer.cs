using System;
using CoreMotion;
using Foundation;
using Microsoft.Devices.Sensors;
using Microsoft.Xna.Framework;

namespace Sonic4Episode1.iOS
{
    public class XamarinAccelerometer : IAccelerometer
    {
        private readonly CMMotionManager _motionManager = new CMMotionManager();
        public event EventHandler<AccelerometerReadingEventArgs> CurrentValueChanged;

        public void Start()
        {
            if (_motionManager.AccelerometerAvailable && !_motionManager.AccelerometerActive)
            {
                _motionManager.AccelerometerUpdateInterval = 1.0 / 60.0;
                _motionManager.StartAccelerometerUpdates(NSOperationQueue.CurrentQueue ?? NSOperationQueue.MainQueue, (data, error) =>
                {
                    if (data != null)
                    {
                        CurrentValueChanged?.Invoke(this, new AccelerometerReadingEventArgs
                        {
                            SensorReading = new AccelerometerReading
                            {
                                Acceleration = new Vector3(
                                    (float)data.Acceleration.X,
                                    (float)data.Acceleration.Y,
                                    (float)data.Acceleration.Z)
                            }
                        });
                    }
                });
            }
        }

        public void Stop()
        {
            if (_motionManager.AccelerometerActive)
            {
                _motionManager.StopAccelerometerUpdates();
            }
        }
    }
}
