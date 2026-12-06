using Gaia.Services;

namespace Sprava.Android.Models;

public sealed record AndroidAlarmSchedulerSettings
    : ObjectStorageValue<AndroidAlarmSchedulerSettings>,
        IStaticFactory<AndroidAlarmSchedulerSettings>
{
    public int[] RequestCodes { get; set; } = [];

    public static AndroidAlarmSchedulerSettings Create()
    {
        return new();
    }
}
