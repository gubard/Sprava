using Gaia.Services;

namespace Sprava.Android.Models;

public sealed record AndroidAlarmSchedulerSettings
    : ObjectStorageValue<AndroidAlarmSchedulerSettings>
{
    public int[] RequestCodes { get; set; } = [];
}
