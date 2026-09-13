using Jab;
using Nestor.Db.LiteDb.Services;
using Nestor.Db.Services;
using UltraLiteDB;

namespace Sprava.PhysicalPlatforms.Services;

[ServiceProviderModule]
[Singleton(typeof(IDatabaseFactory<UltraLiteDatabase>), typeof(UiDatabaseFactory))]
public interface ISpravaPhysicalPlatformsServiceProvider;
