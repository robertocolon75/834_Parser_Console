namespace Qnxt834Parser
{
    public static class SqlQueries
    {
        public const string changeSql = @"

     Select * from (
                    SELECT DISTINCT   x=''
                    	  ,CarrierMemId				=	enk.carriermemid
                    	  ,FullName					=	elo.fullname
                    	  ,UnivId					=	trim(elo.secondaryid)
                    	  ,PolicyNum				=	trim(org.policynum)
                    	  ,EnrollEffectiveDate		=   FORMAT(CONVERT(DATE,enk.effdate)  ,'yyyyMMdd','es-US')
                    	  ,EnrollTerminationDate	=	 FORMAT(CONVERT(DATE,enk.termdate)  ,'yyyyMMdd','es-US')
                    	  ,MemberStatus				=	mem.status
                    	  ,BenefitPlan				=	bpl.description
                    	  ,RateCode					=	trim(enc.ratecode)
                    	  ,rownum					=	ROW_NUMBER() OVER( ORDER BY enk.effdate desc,enk.termdate desc )
                    		FROM        [dbo].[member]          mem
                    		INNER JOIN  [dbo].[enrollkeys]		enk		ON	mem.memid			=	enk.memid
                    		INNER JOIN	[dbo].[enrollcoverage]	enc		ON  enc.enrollid		=	enk.enrollid
                    		INNER JOIN  [dbo].[eligibilityorg]	elo		ON  elo.eligibleorgid	=	enk.eligibleorgid
                    		INNER JOIN  [dbo].[orgpolicy]		org	    ON	org.orgpolicyid		=	enk.orgpolicyid
                    		INNER JOIN  [dbo].[benefitplan]		bpl     ON	bpl.planid			=	enk.planid
                    										and bpl.programid		=	enk.programid
                      WHERE       1=1
                      and enk.carriermemid =@mpi
                      and enk.termdate  >= getDate()
                      and mem.memid != ''
                      and enk.memid != ''
                      and enk.programid='QMXHPQ0838'
		)A
		where rownum=1

";

        public const string cancelSql = @"
        Select * from (
                        SELECT DISTINCT  x=''
	                            ,CarrierMemId				=	enk.carriermemid
	                            ,FullName					=	elo.fullname
	                            ,UnivId					=	trim(elo.secondaryid)
	                            ,PolicyNum				=	trim(org.policynum)
	                            ,EnrollEffectiveDate		=   FORMAT(CONVERT(DATE,enk.effdate)  ,'yyyyMMdd','es-US')
	                            ,EnrollTerminationDate	=	 FORMAT(CONVERT(DATE,enk.termdate)  ,'yyyyMMdd','es-US')
	                            ,MemberStatus				=	mem.status
	                            ,BenefitPlan				=	bpl.description
	                            ,RateCode					=	trim(enc.ratecode)
	                            ,Npi						=	trim(prv.npi)
	                            ,rownum					=	ROW_NUMBER() OVER( ORDER BY enk.effdate desc,enk.termdate desc )
		                        FROM        [dbo].[member]          mem
		                        INNER JOIN  [dbo].[enrollkeys]		enk		ON	mem.memid			=	enk.memid
		                        left join	[dbo].[memberpcp]		mcp		ON	mcp.enrollid		=	enk.enrollid
		                        LEFT JOIN	[dbo].[affiliation]		aff		ON	aff.affiliationid	=	mcp.affiliationid
		                        LEFT JOIN	[dbo].[provider]		prv		ON	prv.provid			=	aff.provid
		                        left JOIN	[dbo].[enrollcoverage]	enc		ON  enc.enrollid		=	enk.enrollid
		                        left JOIN	[dbo].[eligibilityorg]	elo		ON  elo.eligibleorgid	=	enk.eligibleorgid
		                        left JOIN	[dbo].[orgpolicy]		org	    ON	org.orgpolicyid		=	enk.orgpolicyid
		                        left JOIN	[dbo].[benefitplan]		bpl     ON	bpl.planid			=	enk.planid
													                        and bpl.programid		=	enk.programid
                            WHERE       1=1
                            and enk.carriermemid =@mpi
                            and mem.status='Active'
                            and trim(prv.npi)=@npi
		                    and mem.memid != ''
		                    and enk.memid != ''
		                    and enk.programid='QMXHPQ0838'
		                )A
		                where rownum=1";

        public const string alternateCancelSql = @"
                        Select * from (
                  SELECT DISTINCT  x=''
                          ,CarrierMemId				=	enk.carriermemid
                          ,FullName					=	elo.fullname
                          ,UnivId					=	trim(elo.secondaryid)
                          ,PolicyNum				=	trim(org.policynum)
                          ,EnrollEffectiveDate		=   FORMAT(CONVERT(DATE,enk.effdate)  ,'yyyyMMdd','es-US')
                          ,EnrollTerminationDate	=	 FORMAT(CONVERT(DATE,enk.termdate)  ,'yyyyMMdd','es-US')
                          ,MemberStatus				=	mem.status
                          ,BenefitPlan				=	bpl.description
                          ,RateCode					=	trim(enc.ratecode)
                          ,Npi						=	trim(prv.npi)
						  ,SegmentType				=	enk.segtype
                          ,rownum					=	ROW_NUMBER() OVER( ORDER BY enk.effdate desc,enk.termdate desc )
						FROM        [dbo].[member]          mem
						INNER JOIN  [dbo].[enrollkeys]		enk		ON	mem.memid			=	enk.memid
						left join	[dbo].[memberpcp]		mcp		ON	mcp.enrollid		=	enk.enrollid
						LEFT JOIN	[dbo].[affiliation]		aff		ON	aff.affiliationid	=	mcp.affiliationid
						LEFT JOIN	[dbo].[provider]		prv		ON	prv.provid			=	aff.provid
						left JOIN	[dbo].[enrollcoverage]	enc		ON  enc.enrollid		=	enk.enrollid
						left JOIN	[dbo].[eligibilityorg]	elo		ON  elo.eligibleorgid	=	enk.eligibleorgid
						left JOIN	[dbo].[orgpolicy]		org	    ON	org.orgpolicyid		=	enk.orgpolicyid
						left JOIN	[dbo].[benefitplan]		bpl     ON	bpl.planid			=	enk.planid
																	and bpl.programid		=	enk.programid
						WHERE       1=1
						and enk.carriermemid =@mpi
						and mem.status='Active'
					--  and trim(prv.npi)=@npi
						and mem.memid != ''
						and enk.memid != ''
						and enk.programid='QMXHPQ0838'
						and enk.segtype='int'
               )A
               where rownum=1";
    }
}