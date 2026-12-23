using FanControl.Plugins;

namespace FanControl.TTTHXXXV2UltraExLT
{
    public class TempSensor : IPluginSensor
    {
        private readonly LiquidTempReader _reader;

        internal TempSensor(LiquidTempReader reader)
        {
            _reader = reader;
        }

        public string Id => "TTTHXXXV2ULTRAEXARGB_LiquidTempSensor";

        public string Name => "Liquid Temperature";

        public float? Value { get; private set; }

        // Never touches the device, so it cannot stall FanControl's update loop.
        public void Update()
        {
            Value = _reader.Latest;
        }
    }
}
