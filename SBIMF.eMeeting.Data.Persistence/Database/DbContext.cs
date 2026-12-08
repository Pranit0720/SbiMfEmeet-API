using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.Infra.Helper;

namespace SBIMF.eMeeting.Data.Persistence;

public class DbContext
{
    private readonly IConfiguration _configuration;

    private readonly CommonComponent _commonComponent;

    public DbContext(IConfiguration configuration, CommonComponent commonComponent)
    {
        _configuration = configuration;
        _commonComponent = commonComponent;
    }

    public  IDbConnection CreateConnection()
    {
        var encryptedConnectionString = _configuration.GetConnectionString("DefaultConnection");
        var decryptedConnectionString =  _commonComponent.DecryptConnectionString(encryptedConnectionString);
        return new SqlConnection(decryptedConnectionString);
    }
}
