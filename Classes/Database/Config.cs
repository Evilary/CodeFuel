using Microsoft.EntityFrameworkCore;

namespace CodeFuelApi.Classes.Database
{
    public class Config
    {
        public static readonly string connection = "server=127.0.0.1;uid=root;pwd=;database=CodeFuel;";

        public static readonly MySqlServerVersion version = new MySqlServerVersion(new Version(8, 0, 11));
    }
}
