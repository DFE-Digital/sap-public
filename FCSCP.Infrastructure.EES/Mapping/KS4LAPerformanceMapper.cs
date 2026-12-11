using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.Infrastructure.EES.Mapping
{
    public class KS4LAPerformanceMapper
    {
        public static LAPerformance Map(
            CodedLightweightParser _lightweightParser,
            KS4LAPerformanceDTO performanceDTO)
        {
            var returnModel = new LAPerformance
            {
                AnyQual_Tot_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.AnyQual_Tot_LA_Current_Pct_Coded),
                Attainment8_Dis_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_LA_Current_Num_Coded),
                Attainment8_Dis_LA_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_LA_Previous2_Num_Coded),
                Attainment8_Dis_LA_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_LA_Previous_Num_Coded),
                Attainment8_NDi_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_NDi_LA_Current_Num_Coded),
                Attainment8_Tot_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_LA_Current_Num_Coded),
                Attainment8_Tot_LA_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_LA_Previous2_Num_Coded),
                Attainment8_Tot_LA_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_LA_Previous_Num_Coded),
                EngMaths49_Boy_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Boy_LA_Current_Pct_Coded),
                EngMaths49_Dis_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Dis_LA_Current_Pct_Coded),
                EngMaths49_Grl_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Grl_LA_Current_Pct_Coded),
                EngMaths49_NDi_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_NDi_LA_Current_Pct_Coded),
                EngMaths49_Tot_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_LA_Current_Pct_Coded),
                EngMaths49_Tot_LA_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_LA_Previous2_Pct_Coded),
                EngMaths49_Tot_LA_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_LA_Previous_Pct_Coded),
                EngMaths59_Boy_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Boy_LA_Current_Pct_Coded),
                EngMaths59_Dis_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Dis_LA_Current_Pct_Coded),
                EngMaths59_Grl_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Grl_LA_Current_Pct_Coded),
                EngMaths59_NDi_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_NDi_LA_Current_Pct_Coded),
                EngMaths59_Tot_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_LA_Current_Pct_Coded),
                EngMaths59_Tot_LA_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_LA_Previous2_Pct_Coded),
                EngMaths59_Tot_LA_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_LA_Previous_Pct_Coded),
                EngMaths79_Boy_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Boy_LA_Current_Pct_Coded),
                EngMaths79_Dis_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Dis_LA_Current_Pct_Coded),
                EngMaths79_Grl_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Grl_LA_Current_Pct_Coded),
                EngMaths79_NDi_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_NDi_LA_Current_Pct_Coded),
                EngMaths79_Tot_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_LA_Current_Pct_Coded),
                EngMaths79_Tot_LA_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_LA_Previous2_Pct_Coded),
                EngMaths79_Tot_LA_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_LA_Previous_Pct_Coded),
                ExamEntriesGSCE_Dis_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_Dis_LA_Current_Num_Coded),
                ExamEntriesGSCE_NDi_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_NDi_LA_Current_Num_Coded),
                ExamEntriesGSCE_Tot_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_Tot_LA_Current_Num_Coded),
                ExamEntriesKS4_Dis_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_Dis_LA_Current_Num_Coded),
                ExamEntriesKS4_NDi_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_NDi_LA_Current_Num_Coded),
                ExamEntriesKS4_Tot_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_Tot_LA_Current_Num_Coded),
                More1FL_Tot_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.More1FL_Tot_LA_Current_Pct_Coded),
                Prog8_Avg_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_Avg_LA_Current_Num_Coded),
                Prog8_Avg_LA_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_Avg_LA_Previous2_Num_Coded),
                Prog8_Avg_LA_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_Avg_LA_Previous_Num_Coded),
                Pup_Dis_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Dis_LA_Current_Num_Coded),
                Pup_NDi_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_NDi_LA_Current_Num_Coded),
                Pup_Tot_LA_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Tot_LA_Current_Num_Coded),
                TripSci_Tot_LA_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.TripSci_Tot_LA_Current_Pct_Coded)
            };

            returnModel.Attainment8_Tot_LA_Current_Num = returnModel.Attainment8_Tot_LA_Current_Num_Coded.Value;
            returnModel.Attainment8_Tot_LA_Previous2_Num = returnModel.Attainment8_Tot_LA_Previous2_Num_Coded.Value;
            returnModel.Attainment8_Tot_LA_Previous_Num = returnModel.Attainment8_Tot_LA_Previous_Num_Coded.Value;
            returnModel.EngMaths49_Boy_LA_Current_Pct = returnModel.EngMaths49_Boy_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Grl_LA_Current_Pct = returnModel.EngMaths49_Grl_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_LA_Current_Pct = returnModel.EngMaths49_Tot_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_LA_Previous2_Pct = returnModel.EngMaths49_Tot_LA_Previous2_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_LA_Previous_Pct = returnModel.EngMaths49_Tot_LA_Previous_Pct_Coded.Value;
            returnModel.EngMaths59_Boy_LA_Current_Pct = returnModel.EngMaths59_Boy_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Grl_LA_Current_Pct = returnModel.EngMaths59_Grl_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_LA_Current_Pct = returnModel.EngMaths59_Tot_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_LA_Previous2_Pct = returnModel.EngMaths59_Tot_LA_Previous2_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_LA_Previous_Pct = returnModel.EngMaths59_Tot_LA_Previous_Pct_Coded.Value;
            returnModel.EngMaths79_Boy_LA_Current_Pct = returnModel.EngMaths79_Boy_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Grl_LA_Current_Pct = returnModel.EngMaths79_Grl_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_LA_Current_Pct = returnModel.EngMaths79_Tot_LA_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_LA_Previous2_Pct = returnModel.EngMaths79_Tot_LA_Previous2_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_LA_Previous_Pct = returnModel.EngMaths79_Tot_LA_Previous_Pct_Coded.Value;
            returnModel.Prog8_Avg_LA_Previous2_Num = returnModel.Prog8_Avg_LA_Previous2_Num_Coded.Value;
            returnModel.Prog8_Avg_LA_Previous_Num = returnModel.Prog8_Avg_LA_Previous_Num_Coded.Value;

            returnModel.Attainment8_Tot_LA_Current_Num_Reason = returnModel.Attainment8_Tot_LA_Current_Num_Coded.Reason;
            returnModel.Attainment8_Tot_LA_Previous2_Num_Reason = returnModel.Attainment8_Tot_LA_Previous2_Num_Coded.Reason;
            returnModel.Attainment8_Tot_LA_Previous_Num_Reason = returnModel.Attainment8_Tot_LA_Previous_Num_Coded.Reason;
            returnModel.EngMaths49_Boy_LA_Current_Pct_Reason = returnModel.EngMaths49_Boy_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Grl_LA_Current_Pct_Reason = returnModel.EngMaths49_Grl_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_LA_Current_Pct_Reason = returnModel.EngMaths49_Tot_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_LA_Previous2_Pct_Reason = returnModel.EngMaths49_Tot_LA_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_LA_Previous_Pct_Reason = returnModel.EngMaths49_Tot_LA_Previous_Pct_Coded.Reason;
            returnModel.EngMaths59_Boy_LA_Current_Pct_Reason = returnModel.EngMaths59_Boy_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Grl_LA_Current_Pct_Reason = returnModel.EngMaths59_Grl_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_LA_Current_Pct_Reason = returnModel.EngMaths59_Tot_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_LA_Previous2_Pct_Reason = returnModel.EngMaths59_Tot_LA_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_LA_Previous_Pct_Reason = returnModel.EngMaths59_Tot_LA_Previous_Pct_Coded.Reason;
            returnModel.EngMaths79_Boy_LA_Current_Pct_Reason = returnModel.EngMaths79_Boy_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Grl_LA_Current_Pct_Reason = returnModel.EngMaths79_Grl_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_LA_Current_Pct_Reason = returnModel.EngMaths79_Tot_LA_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_LA_Previous2_Pct_Reason = returnModel.EngMaths79_Tot_LA_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_LA_Previous_Pct_Reason = returnModel.EngMaths79_Tot_LA_Previous_Pct_Coded.Reason;
            returnModel.Prog8_Avg_LA_Previous2_Num_Reason = returnModel.Prog8_Avg_LA_Previous2_Num_Coded.Reason;
            returnModel.Prog8_Avg_LA_Previous_Num_Reason = returnModel.Prog8_Avg_LA_Previous_Num_Coded.Reason;


            return returnModel;
        }
    }
}
