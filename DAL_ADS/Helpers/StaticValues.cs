/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      20-May-2023              		    Initial - To maintain Token in Static List and Constants Value

Padmanaban R                        21-MAY-2023              		    To maintain PII keys against Token in Static List.

Dinesh Kumar M                      13-Feb-2025              		    Added TokenCache to handle Refresh Token Asynchronous call.
                 
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_ADS.Helpers
{
    public static class StaticValues
    {
        public static IDictionary<string, string> tokenList = new Dictionary<string, string>();
        public static IDictionary<string, string> browserPublicKey = new Dictionary<string, string>();
        public static IDictionary<string, string> apiPrivateKey = new Dictionary<string, string>();
        public static readonly object TokenLock = new object();
        public static readonly Dictionary<string, (DateTime, string)> TokenCache = new Dictionary<string, (DateTime, string)>();
    }

    public static class BusinessConstants
    {
        public const string applicationName = "API_ADS";
    }
}
