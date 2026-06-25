using AptusEdiParser.Models.F834;
using AutoMapper;
using AutoMapper.Configuration.Annotations;

namespace _834FileParserConsole.Models
{
    [AutoMap(typeof(Loop2300))]
    public class _Loop2300 : HealthCoverage
    {
        public HealthCoverage HealthCoverage
        {
            get
            {
                return new HealthCoverage
                {
                    CoverageLevelCode = CoverageLevelCode,
                    InsuranceLineCode = InsuranceLineCode,
                    MaintenanceTypeCode = MaintenanceTypeCode,
                    PlanCoverageDescription = PlanCoverageDescription,
                    //File834Id = File834Id,
                };
            }
        }

        [SourceMember(nameof(Loop2300.DTP))]
        public List<HealthCoverageDate> HealthCoverageDates { get; set; }

        public List<_Loop2310> Loop2310s { get; set; }
        public List<_Loop2320> Loop2320s { get; set; }

        public _Loop2300 CloneBase()
        {
            return new _Loop2300
            {
                CoverageLevelCode = this.CoverageLevelCode,
                InsuranceLineCode = this.InsuranceLineCode,
                MaintenanceTypeCode = this.MaintenanceTypeCode,
                PlanCoverageDescription = this.PlanCoverageDescription,

                HealthCoverageDates = this.HealthCoverageDates,
                Loop2310s = this.Loop2310s,
                Loop2320s = this.Loop2320s
            };
        }
    }
}