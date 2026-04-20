using System.Collections.Concurrent;
using System.Data.SqlClient;
using Dapper;

namespace TMSWebAPI.Helper
{
    public class TenantInfo
    {
        public string ConnectionString { get; set; }
        public string InternalCode { get; set; }
    }

    public class TenantResolutionService
    {
        private readonly string _masterDbConnectionString;
        
        // High-speed RAM cache. Key: CompanyCode, Value: TenantInfo
        private static readonly ConcurrentDictionary<string, TenantInfo> _connectionCache = new ConcurrentDictionary<string, TenantInfo>();

        public TenantResolutionService(IConfiguration configuration)
        {
            // You should add "MasterDbConnection" to your appsettings.json
            _masterDbConnectionString = configuration.GetConnectionString("MasterDbConnection");
        }

        public async Task<TenantInfo> GetTenantInfoAsync(string companyCode)
        {
            if (string.IsNullOrWhiteSpace(companyCode)) 
            {
                Console.WriteLine("[TenantService] ERROR: CompanyCode is null or empty.");
                return null;
            }

            string key = companyCode.Trim().ToUpper();
            Console.WriteLine($"[TenantService] Resolving connection for Code: {key}");

            // 1. Check RAM cache first
            if (_connectionCache.TryGetValue(key, out var info))
            {
                Console.WriteLine($"[TenantService] CACHE HIT for {key}");
                return info;
            }

            // 2. Not in RAM? Fetch from MasterDB
            if (string.IsNullOrEmpty(_masterDbConnectionString))
            {
                Console.WriteLine("[TenantService] ERROR: MasterDbConnection string is MISSING in appsettings.json.");
                return null;
            }

            try
            {
                Console.WriteLine($"[TenantService] CACHE MISS. Querying MasterDB for {key}...");
                using (var connection = new SqlConnection(_masterDbConnectionString))
                {
                    var query = "SELECT ConnectionString, InternalCompanyCode as InternalCode FROM Companies WHERE CompanyCode = @CompanyCode AND IsActive = 1";
                    var result = await connection.QuerySingleOrDefaultAsync<TenantInfo>(query, new { CompanyCode = companyCode });

                    if (result != null)
                    {
                        Console.WriteLine($"[TenantService] SUCCESS: Found info for {key}");
                        _connectionCache.TryAdd(key, result);
                        return result;
                    }
                    else
                    {
                        Console.WriteLine($"[TenantService] WARNING: No active record found in MasterDB for Code: {key}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TenantService] CRITICAL ERROR: Failed to connect to MasterDB. Error: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Clears the entire tenant cache. Call this after bulk updates in MasterDB.
        /// </summary>
        public void RefreshCache()
        {
            _connectionCache.Clear();
        }

        /// <summary>
        /// Clears a specific company from cache.
        /// </summary>
        public void RefreshCompany(string companyCode)
        {
            if (!string.IsNullOrWhiteSpace(companyCode))
            {
                _connectionCache.TryRemove(companyCode.Trim().ToUpper(), out _);
            }
        }
    }
}
