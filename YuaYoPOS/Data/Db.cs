using System.Configuration;

namespace YuaYoPOS.Data
{
    internal static class Db
    {
        public static YongcoDataContext Create()
        {
            var db = new YongcoDataContext(ConfigurationManager.ConnectionStrings["Yongco"].ConnectionString);
            db.DeferredLoadingEnabled = false;
            return db;
        }
    }
}
