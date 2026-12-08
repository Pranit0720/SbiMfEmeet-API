using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Exceptions
{
    public class RepositoryException : System.Exception
    {
        public RepositoryException(string message) : base(message) { }
        public RepositoryException(string message, System.Exception innerException) : base(message, innerException) { }
    }

}
