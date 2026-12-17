using System.Configuration;

namespace DVLD_DataAccessLayer
{
    public static class ClsDataAccessSettings
    {
        public static string ConnectionString =
            ConfigurationManager.ConnectionStrings["DVLDConnectionString"]?.ConnectionString
            ?? "Server=localhost;Database=DVLD;Integrated Security=True;";
    }
}
