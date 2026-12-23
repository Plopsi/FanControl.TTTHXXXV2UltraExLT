using FanControl.Plugins;

namespace FanControl.TTTHXXXV2UltraExLT
{
    public class TTTHXXXV2UltraExLT : IPlugin
    {
        private readonly IPluginLogger _logger;
        private LiquidTempReader _reader;

        public TTTHXXXV2UltraExLT(IPluginLogger logger)
        {
            _logger = logger;
        }

        public string Name => "Thermaltake THXXX V2 Ultra EX ARGB";

        public void Initialize()
        {
            Close();
            _reader = new LiquidTempReader(_logger);
            _reader.Start();
        }

        public void Load(IPluginSensorsContainer _container)
        {
            _container.TempSensors.Add(new TempSensor(_reader));
        }

        public void Close()
        {
            _reader?.Stop();
            _reader = null;
        }
    }
}
