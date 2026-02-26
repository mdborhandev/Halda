using Halda.Core.DTO.Performance;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PerformanceBoxSetupRepository : BaseRepository<PerformanceBoxSetup, string>, IPerformanceBoxSetupRepository
    {
        public PerformanceBoxSetupRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<PerformanceBoxSetupDto>> GetPerformanceBoxSetupListAsync(
            string searchTerm,
            string companyId,
            CancellationToken token,
            int page = 1,
            int size = 6)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var boxCountTypes = new[] { BoxCountType.Three, BoxCountType.Six, BoxCountType.Nine, BoxCountType.Twelve, BoxCountType.Sixteen };

            foreach (var type in boxCountTypes)
            {
                var exists = await _dbContext.performanceBoxSetups
                    .AnyAsync(x => x.CompanyId == companyId && x.IsDefault && x.BoxCount == type && x.AppraisalCycleId == null && !x.IsDelete, token);

                if (!exists)
                {
                    var setup = new PerformanceBoxSetup
                    {
                        CompanyId = companyId,
                        BoxCount = type,
                        IsDefault = true,
                        AppraisalCycleId = null
                    };

                    int count = (int)type;

                    var names = GetBoxNames(type);
                    var descriptions = GetBoxDescriptions(type);
                    var colors = GetBoxColors(type)?.ToList() ?? GenerateColors(count);

                    setup.Boxes = new List<PerformanceBoxConfig>();

                    double gap = 0.01;
                    // Calculate total range available for boxes after accounting for gaps
                    double totalRangeExcludingGaps = 10.0 - (count > 1 ? (count - 1) * gap : 0);
                    // Calculate the size of each box, distributing the available range evenly
                    double boxSize = count > 0 ? totalRangeExcludingGaps / count : 0;
                    double currentStart = 0.0;

                    for (int i = 0; i < count; i++)
                    {
                        // The last box must end exactly at 10.0 to avoid floating-point inaccuracies
                        double endValue = (i == count - 1) ? 10.0 : currentStart + boxSize;

                        var config = new PerformanceBoxConfig
                        {
                            BoxName = names?[i] ?? $"Box {i + 1}",
                            BoxDescription = descriptions?[i] ?? string.Empty,
                            BoxColorCode = colors[i],
                            StartValue = Math.Round(currentStart, 2),
                            EndValue = Math.Round(endValue, 2),
                            SetupId = setup.Id
                        };
                        setup.Boxes.Add(config);

                        // Set the starting point for the next box, incorporating the gap
                        currentStart = endValue + gap;
                    }

                    _dbContext.performanceBoxSetups.Add(setup);
                }
            }
            await _dbContext.SaveChangesAsync(token);

            var query = _dbContext.performanceBoxSetups
                .AsNoTracking()
                .Include(x => x.Boxes)
                .Where(x => x.CompanyId == companyId && x.IsDefault && !x.IsDelete);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.BoxCount.HasValue && x.BoxCount.Value.ToString().ToLower().Contains(searchTerm));
            }

            var performanceBoxSetupDtos = await query
                .OrderBy(x => x.BoxCount.Value)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new PerformanceBoxSetupDto
                {
                    Id = x.Id,
                    BoxCount = x.BoxCount.Value,
                    Boxes = x.Boxes
                        .OrderBy(b => b.StartValue)
                        .ThenBy(b => b.EndValue)
                        .Select(b => new PerformanceBoxConfigDto
                        {
                            BoxName = b.BoxName,
                            BoxDescription = b.BoxDescription,
                            BoxColorCode = b.BoxColorCode,
                            StartValue = b.StartValue,
                            EndValue = b.EndValue
                        }).ToList()
                })
                .ToListAsync(token);

            return performanceBoxSetupDtos;
        }

        public async Task<int> GetTotalRecordCountAsync(
            string searchTerm,
            string companyId,
            CancellationToken token)
        {
            if (string.IsNullOrEmpty(companyId))
                throw new ArgumentException("Company ID cannot be null or empty.", nameof(companyId));

            var query = _dbContext.performanceBoxSetups
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && x.IsDefault && !x.IsDelete);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.BoxCount.ToString().ToLower().Contains(searchTerm));
            }

            return await query.CountAsync(token);
        }

        private string[]? GetBoxNames(BoxCountType type)
        {
            switch (type)
            {
                case BoxCountType.Three:
                    return new[]
                    {
                        "Needs Improvement",
                        "Meets Expectations",
                        "Exceeds Expectations"
                    };
                case BoxCountType.Six:
                    return new[]
                    {
                        "Time to Act?",
                        "Can Progress be Made?",
                        "Capped Potential?",
                        "Developing Talent",
                        "One to Watch",
                        "Consistent Superstar"
                    };
                case BoxCountType.Nine:
                    return new[]
                    {
                        "Time to Act?",
                        "Can Progress be Made in Future?",
                        "Capped Out?",
                        "Can Improvement be Made Quickly?",
                        "Biding Time?",
                        "Exceeds all Expectations",
                        "Lack of Skill or Lack of Will?",
                        "One to Watch",
                        "Consistent Superstar"
                    };
                case BoxCountType.Twelve:
                    return new[]
                    {
                        "Time to Act?",
                        "Poor Fit Potential",
                        "Can Progress be Initiated?",
                        "Limited Growth",
                        "Needs Quick Improvement",
                        "Developing Slowly",
                        "Moderate Contributor",
                        "Emerging Talent",
                        "High Potential",
                        "Exceeding Standards",
                        "Future Leader",
                        "Consistent Superstar"
                    };
                case BoxCountType.Sixteen:
                    return new[]
                    {
                        "Time to Act?",
                        "Poor Fit Risk",
                        "Low Potential Start",
                        "Needs Major Improvement",
                        "Slow Progress",
                        "Developing Base",
                        "Moderate Effort",
                        "Cap on Growth",
                        "Emerging Skills",
                        "Solid Performer",
                        "Rising Star",
                        "High Potential",
                        "Exceeding Expectations",
                        "Leadership Ready",
                        "Elite Performer",
                        "Consistent Superstar"
                    };
                default:
                    return null;
            }
        }

        private string[]? GetBoxDescriptions(BoxCountType type)
        {
            switch (type)
            {
                case BoxCountType.Three:
                    return new[]
                    {
                        "Performance below standards. Requires immediate improvement.",
                        "Meets job requirements consistently.",
                        "Consistently exceeds job requirements."
                    };
                case BoxCountType.Six:
                    return new[]
                    {
                        "Bad hire or poor fit. Consider replacement.",
                        "Performs below standards. Needs development.",
                        "High performer, limited future growth.",
                        "Shows potential, requires guidance.",
                        "Exhibits strong potential and performance.",
                        "Limitations unknown; a 'keeper' to build bench strength."
                    };
                case BoxCountType.Nine:
                    return new[]
                    {
                        "Bad hire or poor fit. Consider replacement.",
                        "Performs to standards. Not showing potential.",
                        "High performer, no more room to grow.",
                        "Unable to perform as needed in current role.",
                        "Performs to standards, contributes moderately.",
                        "Top performer who may be ready for more.",
                        "Improve in current role or re-assign.",
                        "Exhibits high potential and strong performance.",
                        "Limitations unknown; a 'keeper' to build bench strength."
                    };
                case BoxCountType.Twelve:
                    return new[]
                    {
                        "Bad hire or poor fit. Consider replacement.",
                        "Poor fit with low potential.",
                        "Possible progress with intervention.",
                        "Limited growth potential observed.",
                        "Needs quick improvement in role.",
                        "Developing slowly, needs support.",
                        "Meets standards with moderate contribution.",
                        "Emerging talent with potential.",
                        "Shows high potential for growth.",
                        "Consistently exceeds basic expectations.",
                        "Ready for leadership responsibilities.",
                        "Limitations unknown; a 'keeper' to build bench strength."
                    };
                case BoxCountType.Sixteen:
                    return new[]
                    {
                        "Bad hire or poor fit. Consider replacement.",
                        "High risk of poor fit.",
                        "Very low potential for growth.",
                        "Requires major improvement.",
                        "Slow progress in current role.",
                        "Basic development observed.",
                        "Moderate effort, meets minimum.",
                        "Capped growth potential.",
                        "Emerging skills with effort.",
                        "Solid performance, steady contribution.",
                        "Rising star with potential.",
                        "High potential for future roles.",
                        "Exceeds expectations regularly.",
                        "Ready for early leadership.",
                        "Elite performer with strong output.",
                        "Limitations unknown; a 'keeper' to build bench strength."
                    };
                default:
                    return null;
            }
        }

        private string[]? GetBoxColors(BoxCountType type)
        {
            switch (type)
            {
                case BoxCountType.Three:
                    return new[] { "#f87171", "#60a5fa", "#34d399" };
                case BoxCountType.Six:
                    return new[] { "#f87171", "#fb923c", "#facc15", "#a3e635", "#34d399", "#10b981" };
                case BoxCountType.Nine:
                    return new[]
                    {
                        "#f87171", "#fb923c", "#facc15",
                        "#ef4444", "#f4b400", "#a3e635",
                        "#dc2626", "#34d399", "#10b981"
                    };
                case BoxCountType.Twelve:
                    return new[]
                    {
                        "#f87171", "#fb923c", "#facc15", "#a3e635",
                        "#ef4444", "#f4b400", "#84cc16", "#34d399",
                        "#dc2626", "#eab308", "#22c55e", "#10b981"
                    };
                case BoxCountType.Sixteen:
                    return new[]
                    {
                        "#f87171", "#fb923c", "#facc15", "#a3e635",
                        "#ef4444", "#f4b400", "#84cc16", "#34d399",
                        "#dc2626", "#eab308", "#22c55e", "#10b981",
                        "#b91c1c", "#d97706", "#16a34a", "#059669"
                    };
                default:
                    return null;
            }
        }

        private List<string> GenerateColors(int count)
        {
            var colors = new List<string>();
            for (int i = 0; i < count; i++)
            {
                int hue = (int)(360.0 * i / count);
                colors.Add(HslToHex(hue, 70, 60));
            }
            return colors;
        }

        private string HslToHex(int h, int s, int l)
        {
            double hh = h / 360.0;
            double ss = s / 100.0;
            double ll = l / 100.0;
            double r, g, b;
            if (ss == 0)
            {
                r = g = b = ll;
            }
            else
            {
                double t2 = ll < 0.5 ? ll * (1 + ss) : ll + ss - ll * ss;
                double t1 = 2 * ll - t2;
                r = HueToRgb(t1, t2, hh + 1 / 3.0);
                g = HueToRgb(t1, t2, hh);
                b = HueToRgb(t1, t2, hh - 1 / 3.0);
            }
            return $"#{((int)(r * 255)).ToString("X2")}{((int)(g * 255)).ToString("X2")}{((int)(b * 255)).ToString("X2")}";
        }

        private double HueToRgb(double t1, double t2, double h)
        {
            if (h < 0) h += 1;
            if (h > 1) h -= 1;
            if (6 * h < 1) return t1 + (t2 - t1) * 6 * h;
            if (2 * h < 1) return t2;
            if (3 * h < 2) return t1 + (t2 - t1) * (2 / 3.0 - h) * 6;
            return t1;
        }

        public async Task<PerformanceBoxSetupDto> GetPerformanceBoxSetupByIdAsync(string id, CancellationToken token)
        {
            var template = await _dbContext.performanceBoxSetups
                .AsNoTracking()
                .Include(p => p.Boxes)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, token);

            if (template == null)
            {
                return null;
            }

            // Validate BoxCount
            if (!template.BoxCount.HasValue || !Enum.IsDefined(typeof(BoxCountType), template.BoxCount.Value))
            {
                throw new InvalidOperationException("Template has an invalid or null BoxCount.");
            }

            var dto = new PerformanceBoxSetupDto
            {
                Id = template.Id,
                BoxCount = template.BoxCount.Value,
                Boxes = template.Boxes
                    .OrderBy(b => b.StartValue)
                    .ThenBy(b => b.EndValue)
                    .Select(b => new PerformanceBoxConfigDto
                    {
                        Id = b.Id,
                        BoxName = b.BoxName ?? string.Empty,
                        BoxDescription = b.BoxDescription ?? string.Empty,
                        BoxColorCode = b.BoxColorCode ?? string.Empty,
                        StartValue = b.StartValue,
                        EndValue = b.EndValue
                    }).ToList()
            };

            return dto;
        }


        public async Task<PerformanceBoxSetupDto> GetDefaultBoxSetupAsync(string companyId, BoxCountType boxCount, CancellationToken token)
        {
            var template = await _dbContext.performanceBoxSetups
                .AsNoTracking()
                .Include(x => x.Boxes)
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.IsDefault && x.BoxCount == boxCount && !x.IsDelete, token);

            if (template == null)
            {
                return null;
            }

            var dto = new PerformanceBoxSetupDto
            {
                Id = template.Id,
                BoxCount = template.BoxCount.Value,
                Boxes = template.Boxes
                    .OrderBy(b => b.StartValue)
                    .ThenBy(b => b.EndValue)
                    .Select(b => new PerformanceBoxConfigDto
                    {
                        Id = b.Id,
                        BoxName = b.BoxName ?? string.Empty,
                        BoxDescription = b.BoxDescription ?? string.Empty,
                        BoxColorCode = b.BoxColorCode ?? string.Empty,
                        StartValue = b.StartValue,
                        EndValue = b.EndValue
                    }).ToList()
            };

            return dto;
        }

    }
}