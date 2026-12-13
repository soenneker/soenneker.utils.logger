
namespace Soenneker.Utils.Logger.Tests;

public class LoggerUtilTests 
{
    [Test]
    public void Initialization_preserves_the_switch_and_cached_logger()
    {
        var level = LoggerUtil.GetSwitch();
        var logger = LoggerUtil.BuildLogger<LoggerUtilTests>();
        LoggerUtil.Init();
        if (!ReferenceEquals(level, LoggerUtil.GetSwitch()) || !ReferenceEquals(logger, LoggerUtil.BuildLogger<LoggerUtilTests>()))
            throw new System.InvalidOperationException("Logging state was replaced.");
    }
}
