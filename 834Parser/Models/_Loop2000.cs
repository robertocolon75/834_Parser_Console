using AptusEdiParser.Models.F834;
using AutoMapper;

namespace _834FileParserConsole.Models
{
    [AutoMap(typeof(INS))]
    public class _Loop2000 : Member
    {
        public List<InsDate> DTP { get; set; }

        public Member INS
        {
            get
            {
                return new Member
                {
                    BenefitStatusCode = BenefitStatusCode,
                    EmploymentStatusCode = EmploymentStatusCode,
                    IndividualRelationshipCode = IndividualRelationshipCode,
                    MaintenanceReasonCode = MaintenanceReasonCode,
                    MaintenanceTypeCode = MaintenanceTypeCode,
                    MedicarePlanCode = MedicarePlanCode,
                    MemberIndividualDeathDate = MemberIndividualDeathDate,
                    MemberIndicator = MemberIndicator,
                    PeriodFormatQualifier = PeriodFormatQualifier,
                    Ref = Ref
                    //ReferenceIdentificationQualifier = ReferenceIdentificationQualifier,
                    //Mpi = Mpi,
                    //File834Id = File834Id,
                };
            }
        }

        //[SourceMember(nameof(Loop2000.Loop2100s))]
        public List<_Loop2100> Loop2100s { get; set; }

        public List<_Loop2300> Loop2300s { get; set; }
        public List<_Loop2700> loop2700s { get; set; }
        //public InsRefs REF { get; set; }

        //  public InsRefs REF { get; set; }
        public List<InsRefs> SupplementalREF { get; set; }

        //public List<_Loop2310> Loop2310s { get; set; }
        //public List<_Loop2320> Loop2320s { get; set; }
        //public List<_Loop2330> Loop2330s { get; set; }
        public _Loop2000 CloneBase()
        {
            return new _Loop2000
            {
                DTP = this.DTP,
                Loop2100s = this.Loop2100s,
                Loop2300s = this.Loop2300s,
                loop2700s = this.loop2700s,
                SupplementalREF = this.SupplementalREF,

                BenefitStatusCode = this.BenefitStatusCode,
                EmploymentStatusCode = this.EmploymentStatusCode,
                IndividualRelationshipCode = this.IndividualRelationshipCode,
                MaintenanceReasonCode = this.MaintenanceReasonCode,
                MaintenanceTypeCode = this.MaintenanceTypeCode,
                MedicarePlanCode = this.MedicarePlanCode,
                MemberIndividualDeathDate = this.MemberIndividualDeathDate,
                MemberIndicator = this.MemberIndicator,
                PeriodFormatQualifier = this.PeriodFormatQualifier,
                Ref = this.Ref
            };
        }
    }
}