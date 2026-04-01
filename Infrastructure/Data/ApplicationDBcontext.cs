using System.Data.Common;
using Npgsql;
namespace Infrastructure.Data;

public class ApplicationDBcontext
{
    private readonly string connectString="Host=localhost; Port=5432; Database=exam-4; Username=postgres; Password=M2004muhammad";

    public NpgsqlConnection Connect()=>new NpgsqlConnection(connectString);

}
