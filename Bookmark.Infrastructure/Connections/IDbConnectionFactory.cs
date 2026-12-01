using System.Data;

namespace Bookmark.Infrastructure.Connections
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}