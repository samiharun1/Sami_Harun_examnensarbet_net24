using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Sami_Harun_examnensarbet_net24.Data;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Dapper;

namespace Sami_Harun_examnensarbet_net24.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BenchmarkController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public BenchmarkController(AppDbContext context, string connectionString)
        {
            _context = context;
            _connectionString = connectionString;
        }

        
        [HttpGet]
        public async Task<IActionResult> RunBenchmark()
        {
            var efTimer = Stopwatch.StartNew();
            var efProducts = await _context.Products.ToListAsync();
            efTimer.Stop();

            var dapperTimer = Stopwatch.StartNew();
            using var conn = new SqlConnection(_connectionString);
            var dapperProducts = await conn.QueryAsync<object>("SELECT * FROM Products");
            dapperTimer.Stop();

            return Ok(new
            {
                EFCore = new
                {
                    Milliseconds = efTimer.ElapsedMilliseconds,
                    ProductCount = efProducts.Count
                },
                Dapper = new
                {
                    Milliseconds = dapperTimer.ElapsedMilliseconds,
                    ProductCount = dapperProducts.Count()
                }
            });
        }
    }
}