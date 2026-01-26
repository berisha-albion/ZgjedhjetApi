using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZgjedhjetApi.Data;
using ZgjedhjetApi.Enums;
using ZgjedhjetApi.Models.DTOs;
using ZgjedhjetApi.Models.Entities;

namespace ZgjedhjetApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZgjedhjetController : ControllerBase
    {
        // YOUR CODE HERE
        // IT IS UP TO YOU TO DECIDE IF YOU WILL USE DB CONTEXT HERE OR THROUGH SERVICES/REPOSITORIES
        private readonly LifeDbContext _context;
        private readonly ILogger<ZgjedhjetController> _logger;

        public ZgjedhjetController(LifeDbContext context, ILogger<ZgjedhjetController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// POST endpoint to import CSV file
        /// </summary>
        [HttpPost("import")]
        public async Task<ActionResult<CsvImportResponse>> MigrateData(IFormFile file)
        {
            // YOUR CODE HERE
            var response = new CsvImportResponse { Success = true, Errors = new List<string>() };

            if (file == null || file.Length == 0)
                return BadRequest(new CsvImportResponse { Success = false, Message = "File is empty" });
            
            try
            {
                var records = new List<Zgjedhjet>();
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    await reader.ReadLineAsync();

                    string? line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var v = line.Split(',');
                        try
                        {
                            var entry = new Zgjedhjet
                            {
                                Kategoria = Enum.Parse<Kategoria>(v[0]),
                                Komuna = Enum.Parse<Komuna>(v[1].Replace(" ", "_")),
                                Qendra_e_votimit = v[2],
                                Vendvotimi = v[3],
                                Partia111 = int.Parse(v[4]), Partia112 = int.Parse(v[5]), Partia113 = int.Parse(v[6]),
                                Partia114 = int.Parse(v[7]), Partia115 = int.Parse(v[8]), Partia116 = int.Parse(v[9]),
                                Partia117 = int.Parse(v[10]), Partia118 = int.Parse(v[11]), Partia119 = int.Parse(v[12]),
                                Partia120 = int.Parse(v[13]), Partia121 = int.Parse(v[14]), Partia122 = int.Parse(v[15]),
                                Partia123 = int.Parse(v[16]), Partia124 = int.Parse(v[17]), Partia125 = int.Parse(v[18]),
                                Partia126 = int.Parse(v[19]), Partia127 = int.Parse(v[20]), Partia128 = int.Parse(v[21]),
                                Partia129 = int.Parse(v[22]), Partia130 = int.Parse(v[23]), Partia131 = int.Parse(v[24]),
                                Partia132 = int.Parse(v[25]), Partia133 = int.Parse(v[26]), Partia134 = int.Parse(v[27]),
                                Partia135 = int.Parse(v[28]), Partia136 = int.Parse(v[29]), Partia137 = int.Parse(v[30]),
                                Partia138 = int.Parse(v[31])
                            };
                            records.Add(entry);
                        }
                        catch (Exception ex) {response.Errors.Add($"Line error: {ex.Message}"); }
                    }
                }

                _context.Zgjedhjet.AddRange(records);
                await _context.SaveChangesAsync();

                response.RecordsImported = records.Count;
                response.Message = $"Successfully imported {records.Count} records";
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CsvImportResponse { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// GET endpoint to retrieve and filter electoral data
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ZgjedhjetAggregatedResponse>> GetZgjedhjet(
            [FromQuery] Kategoria? kategoria = null,
            [FromQuery] Komuna? komuna = null,
            [FromQuery] string? qendra_e_votimit = null,
            [FromQuery] string? vendvotimi = null,
            [FromQuery] Partia? partia = null)
        {
            // YOUR CODE HERE
            var query = _context.Zgjedhjet.AsQueryable();

            if (kategoria.HasValue && kategoria.Value != Kategoria.TeGjitha)
                query = query.Where(x => x.Kategoria == kategoria.Value);

            if (komuna.HasValue && komuna.Value != Komuna.TeGjitha)
                query = query.Where(x => x.Komuna == komuna.Value);

            if (!string.IsNullOrEmpty(qendra_e_votimit))
            {
                if (!await query.AnyAsync(x => x.Qendra_e_votimit == qendra_e_votimit))
                    return NotFound($"Qendra '{qendra_e_votimit}' not found.");
                query = query.Where(x => x.Qendra_e_votimit == qendra_e_votimit);
            }

            if (!string.IsNullOrEmpty(vendvotimi))
            {
                if (!await query.AnyAsync(x => x.Vendvotimi == vendvotimi))
                    return NotFound($"Vendvotimi '{vendvotimi}' not found.");
                query = query.Where(x => x.Vendvotimi == vendvotimi);
            }

            var results = new List<PartiaVotesResponse>();

            if (partia.HasValue && partia.Value != Partia.TeGjitha)
            {
                int total = partia.Value switch
                {
                    Partia.Partia111 => await query.SumAsync(x => x.Partia111),
                    Partia.Partia112 => await query.SumAsync(x => x.Partia112),
                    Partia.Partia113 => await query.SumAsync(x => x.Partia113),
                    Partia.Partia114 => await query.SumAsync(x => x.Partia114),
                    Partia.Partia115 => await query.SumAsync(x => x.Partia115),
                    Partia.Partia116 => await query.SumAsync(x => x.Partia116),
                    Partia.Partia117 => await query.SumAsync(x => x.Partia117),
                    Partia.Partia118 => await query.SumAsync(x => x.Partia118),
                    Partia.Partia119 => await query.SumAsync(x => x.Partia119),
                    Partia.Partia120 => await query.SumAsync(x => x.Partia120),
                    Partia.Partia121 => await query.SumAsync(x => x.Partia121),
                    Partia.Partia122 => await query.SumAsync(x => x.Partia122),
                    Partia.Partia123 => await query.SumAsync(x => x.Partia123),
                    Partia.Partia124 => await query.SumAsync(x => x.Partia124),
                    Partia.Partia125 => await query.SumAsync(x => x.Partia125),
                    Partia.Partia126 => await query.SumAsync(x => x.Partia126),
                    Partia.Partia127 => await query.SumAsync(x => x.Partia127),
                    Partia.Partia128 => await query.SumAsync(x => x.Partia128),
                    Partia.Partia129 => await query.SumAsync(x => x.Partia129),
                    Partia.Partia130 => await query.SumAsync(x => x.Partia130),
                    Partia.Partia131 => await query.SumAsync(x => x.Partia131),
                    Partia.Partia132 => await query.SumAsync(x => x.Partia132),
                    Partia.Partia133 => await query.SumAsync(x => x.Partia133),
                    Partia.Partia134 => await query.SumAsync(x => x.Partia134),
                    Partia.Partia135 => await query.SumAsync(x => x.Partia135),
                    Partia.Partia136 => await query.SumAsync(x => x.Partia136),
                    Partia.Partia137 => await query.SumAsync(x => x.Partia137),
                    Partia.Partia138 => await query.SumAsync(x => x.Partia138),
                    _ => 0
                };
                results.Add(new PartiaVotesResponse { Partia = partia.Value.ToString(), TotalVota = total });
            }
            else
            {
                // If "TeGjitha" or no party selected, we sum every column one by one
                // This is the safest way for the compiler to handle it
                results.Add(new PartiaVotesResponse { Partia = "Partia111", TotalVota = await query.SumAsync(x => x.Partia111) });
                results.Add(new PartiaVotesResponse { Partia = "Partia112", TotalVota = await query.SumAsync(x => x.Partia112) });
                results.Add(new PartiaVotesResponse { Partia = "Partia113", TotalVota = await query.SumAsync(x => x.Partia113) });
                results.Add(new PartiaVotesResponse { Partia = "Partia114", TotalVota = await query.SumAsync(x => x.Partia114) });
                results.Add(new PartiaVotesResponse { Partia = "Partia115", TotalVota = await query.SumAsync(x => x.Partia115) });
                results.Add(new PartiaVotesResponse { Partia = "Partia116", TotalVota = await query.SumAsync(x => x.Partia116) });
                results.Add(new PartiaVotesResponse { Partia = "Partia117", TotalVota = await query.SumAsync(x => x.Partia117) });
                results.Add(new PartiaVotesResponse { Partia = "Partia118", TotalVota = await query.SumAsync(x => x.Partia118) });
                results.Add(new PartiaVotesResponse { Partia = "Partia119", TotalVota = await query.SumAsync(x => x.Partia119) });
                results.Add(new PartiaVotesResponse { Partia = "Partia120", TotalVota = await query.SumAsync(x => x.Partia120) });
                results.Add(new PartiaVotesResponse { Partia = "Partia121", TotalVota = await query.SumAsync(x => x.Partia121) });
                results.Add(new PartiaVotesResponse { Partia = "Partia122", TotalVota = await query.SumAsync(x => x.Partia122) });
                results.Add(new PartiaVotesResponse { Partia = "Partia123", TotalVota = await query.SumAsync(x => x.Partia123) });
                results.Add(new PartiaVotesResponse { Partia = "Partia124", TotalVota = await query.SumAsync(x => x.Partia124) });
                results.Add(new PartiaVotesResponse { Partia = "Partia125", TotalVota = await query.SumAsync(x => x.Partia125) });
                results.Add(new PartiaVotesResponse { Partia = "Partia126", TotalVota = await query.SumAsync(x => x.Partia126) });
                results.Add(new PartiaVotesResponse { Partia = "Partia127", TotalVota = await query.SumAsync(x => x.Partia127) });
                results.Add(new PartiaVotesResponse { Partia = "Partia128", TotalVota = await query.SumAsync(x => x.Partia128) });
                results.Add(new PartiaVotesResponse { Partia = "Partia129", TotalVota = await query.SumAsync(x => x.Partia129) });
                results.Add(new PartiaVotesResponse { Partia = "Partia130", TotalVota = await query.SumAsync(x => x.Partia130) });
                results.Add(new PartiaVotesResponse { Partia = "Partia131", TotalVota = await query.SumAsync(x => x.Partia131) });
                results.Add(new PartiaVotesResponse { Partia = "Partia132", TotalVota = await query.SumAsync(x => x.Partia132) });
                results.Add(new PartiaVotesResponse { Partia = "Partia133", TotalVota = await query.SumAsync(x => x.Partia133) });
                results.Add(new PartiaVotesResponse { Partia = "Partia134", TotalVota = await query.SumAsync(x => x.Partia134) });
                results.Add(new PartiaVotesResponse { Partia = "Partia135", TotalVota = await query.SumAsync(x => x.Partia135) });
                results.Add(new PartiaVotesResponse { Partia = "Partia136", TotalVota = await query.SumAsync(x => x.Partia136) });
                results.Add(new PartiaVotesResponse { Partia = "Partia137", TotalVota = await query.SumAsync(x => x.Partia137) });
                results.Add(new PartiaVotesResponse { Partia = "Partia138", TotalVota = await query.SumAsync(x => x.Partia138) });
            }

            return Ok(new ZgjedhjetAggregatedResponse { Results = results });
        }
    }
}
