using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.Infrastructure.EES.Mapping
{
    public class KS4EstablishmentPerformanceMapper
    {
        public static EstablishmentPerformance Map(
            CodedLightweightParser _lightweightParser,
            string id,
            KS4EstablishmentPerformanceDTO performanceDTO,
            IEnumerable<KS4EstablishmentInformationDTO> informationDTOs,
            string laEstab)
        {
            // Mapping this way should be swapped to direct call from EES API. 
            var informationDTO_current = informationDTOs.Where(i => i.LAESTAB == laEstab).Where(x => x.TimePeriod == "202526").FirstOrDefault();
            var informationDTO_previous = informationDTOs.Where(i => i.LAESTAB == laEstab).Where(x => x.TimePeriod == "202425").FirstOrDefault();
            var informationDTO_previous2 = informationDTOs.Where(i => i.LAESTAB == laEstab).Where(x => x.TimePeriod == "202324").FirstOrDefault();


            var returnModel = new EstablishmentPerformance
            {
                Id = id,
                AnyQual_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.AnyQual_Tot_Est_Current_Pct_Coded),
                Attainment8_Boy_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Boy_Est_Current_Num_Coded),
                Attainment8_Dis_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_Est_Current_Num_Coded),
                Attainment8_Dis_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_Est_Previous2_Num_Coded),
                Attainment8_Dis_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_Est_Previous_Num_Coded),
                Attainment8_EAL_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_EAL_Est_Current_Num_Coded),
                Attainment8_Grl_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Grl_Est_Current_Num_Coded),
                Attainment8_NMo_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_NMo_Est_Current_Num_Coded),
                Attainment8_Tot_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_Est_Current_Num_Coded),
                Attainment8_Tot_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_Est_Previous2_Num_Coded),
                Attainment8_Tot_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_Est_Previous_Num_Coded),
                EngMaths49_Boy_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Boy_Est_Current_Pct_Coded),
                EngMaths49_Dis_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Dis_Est_Current_Pct_Coded),
                EngMaths49_EAL_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_EAL_Est_Current_Pct_Coded),
                EngMaths49_Grl_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Grl_Est_Current_Pct_Coded),
                EngMaths49_NMo_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_NMo_Est_Current_Pct_Coded),
                EngMaths49_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_Est_Current_Pct_Coded),
                EngMaths49_Tot_Est_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_Est_Previous2_Pct_Coded),
                EngMaths49_Tot_Est_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_Est_Previous_Pct_Coded),
                EngMaths59_Boy_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Boy_Est_Current_Pct_Coded),
                EngMaths59_Dis_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Dis_Est_Current_Pct_Coded),
                EngMaths59_EAL_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_EAL_Est_Current_Pct_Coded),
                EngMaths59_Grl_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Grl_Est_Current_Pct_Coded),
                EngMaths59_NMo_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_NMo_Est_Current_Pct_Coded),
                EngMaths59_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_Est_Current_Pct_Coded),
                EngMaths59_Tot_Est_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_Est_Previous2_Pct_Coded),
                EngMaths59_Tot_Est_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_Est_Previous_Pct_Coded),
                EngMaths79_Boy_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Boy_Est_Current_Pct_Coded),
                EngMaths79_Dis_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Dis_Est_Current_Pct_Coded),
                EngMaths79_EAL_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_EAL_Est_Current_Pct_Coded),
                EngMaths79_Grl_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Grl_Est_Current_Pct_Coded),
                EngMaths79_NMo_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_NMo_Est_Current_Pct_Coded),
                EngMaths79_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_Est_Current_Pct_Coded),
                EngMaths79_Tot_Est_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_Est_Previous2_Pct_Coded),
                EngMaths79_Tot_Est_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_Est_Previous_Pct_Coded),
                ExamEntriesGSCE_Dis_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_Dis_Est_Current_Num_Coded),
                ExamEntriesGSCE_Tot_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_Tot_Est_Current_Num_Coded),
                ExamEntriesKS4_Dis_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_Dis_Est_Current_Num_Coded),
                ExamEntriesKS4_Tot_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_Tot_Est_Current_Num_Coded),
                More1FL_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.More1FL_Tot_Est_Current_Pct_Coded),

                Prog8_CI_Lower_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_CI_Lower_Est_Current_Num_Coded),
                Prog8_CI_Lower_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_CI_Lower_Est_Previous2_Num_Coded),
                Prog8_CI_Lower_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_CI_Lower_Est_Previous_Num_Coded),
                Prog8_CI_Upper_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_CI_Upper_Est_Current_Num_Coded),
                Prog8_CI_Upper_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_CI_Upper_Est_Previous2_Num_Coded),
                Prog8_CI_Upper_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_CI_Upper_Est_Previous_Num_Coded),
                Prog8_TotPup_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_TotPup_Est_Current_Num_Coded),
                Prog8_TotPup_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_TotPup_Est_Previous2_Num_Coded),
                Prog8_TotPup_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_TotPup_Est_Previous_Num_Coded),
                Prog8_Tot_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_Tot_Est_Current_Num_Coded),
                Prog8_Tot_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_Tot_Est_Previous2_Num_Coded),
                Prog8_Tot_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Prog8_Tot_Est_Previous_Num_Coded),

                Pup_Boy_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Boy_Est_Current_Num_Coded),
                Pup_Dis_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Dis_Est_Current_Num_Coded),
                Pup_EAL_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_EAL_Est_Current_Num_Coded),
                Pup_Grl_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Grl_Est_Current_Num_Coded),
                Pup_NMo_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_NMo_Est_Current_Num_Coded),
                Pup_Tot_Est_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Tot_Est_Current_Num_Coded),
                Pup_Tot_Est_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Tot_Est_Previous2_Num_Coded),
                Pup_Tot_Est_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Tot_Est_Previous_Num_Coded),
                TripSci_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.TripSci_Tot_Est_Current_Pct_Coded),

                // All of these are "current" because the file is flat. In future they will be mapped correctly.
                Prog8_Banding_Est_Current = informationDTO_current?.Prog8_Banding_Est_Current,
                Prog8_Banding_Est_Previous = informationDTO_previous?.Prog8_Banding_Est_Current,
                Prog8_Banding_Est_Previous2 = informationDTO_previous2?.Prog8_Banding_Est_Current,

                PupEHCP_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_current?.PupEHCP_Tot_Est_Current_Pct_Coded),
                PupSEN_Tot_Est_Current_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_current?.PupSEN_Tot_Est_Current_Pct_Coded),
            };

            // ALL OF THESE SHOULD BE REPLACED WITH APPLICATION USING CODEDDOUBLE AND CODEDSTRING.
            // THIS IS A TEMPORARY FIX TO GET THE DATA OUT OF THE FILE AND INTO THE MODEL.
            returnModel.Attainment8_Tot_Est_Current_Num = returnModel.Attainment8_Tot_Est_Current_Num_Coded.Value;
            returnModel.Attainment8_Tot_Est_Current_Num_Reason = returnModel.Attainment8_Tot_Est_Current_Num_Coded.Reason;
            returnModel.Attainment8_Tot_Est_Previous_Num = returnModel.Attainment8_Tot_Est_Previous_Num_Coded.Value;
            returnModel.Attainment8_Tot_Est_Previous_Num_Reason = returnModel.Attainment8_Tot_Est_Previous_Num_Coded.Reason;
            returnModel.EngMaths49_Boy_Est_Current_Pct = returnModel.EngMaths49_Boy_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Boy_Est_Current_Pct_Reason = returnModel.EngMaths49_Boy_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Grl_Est_Current_Pct = returnModel.EngMaths49_Grl_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Grl_Est_Current_Pct_Reason = returnModel.EngMaths49_Grl_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_Est_Current_Pct = returnModel.EngMaths49_Tot_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_Est_Current_Pct_Reason = returnModel.EngMaths49_Tot_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_Est_Previous2_Pct = returnModel.EngMaths49_Tot_Est_Previous2_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_Est_Previous2_Pct_Reason = returnModel.EngMaths49_Tot_Est_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_Est_Previous_Pct = returnModel.EngMaths49_Tot_Est_Previous_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_Est_Previous_Pct_Reason = returnModel.EngMaths49_Tot_Est_Previous_Pct_Coded.Reason;
            returnModel.EngMaths59_Boy_Est_Current_Pct = returnModel.EngMaths59_Boy_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Boy_Est_Current_Pct_Reason = returnModel.EngMaths59_Boy_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Grl_Est_Current_Pct = returnModel.EngMaths59_Grl_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Grl_Est_Current_Pct_Reason = returnModel.EngMaths59_Grl_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_Est_Current_Pct = returnModel.EngMaths59_Tot_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_Est_Current_Pct_Reason = returnModel.EngMaths59_Tot_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_Est_Previous2_Pct = returnModel.EngMaths59_Tot_Est_Previous2_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_Est_Previous2_Pct_Reason = returnModel.EngMaths59_Tot_Est_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_Est_Previous_Pct = returnModel.EngMaths59_Tot_Est_Previous_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_Est_Previous_Pct_Reason = returnModel.EngMaths59_Tot_Est_Previous_Pct_Coded.Reason;
            returnModel.EngMaths79_Boy_Est_Current_Pct = returnModel.EngMaths79_Boy_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Boy_Est_Current_Pct_Reason = returnModel.EngMaths79_Boy_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Grl_Est_Current_Pct = returnModel.EngMaths79_Grl_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Grl_Est_Current_Pct_Reason = returnModel.EngMaths79_Grl_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_Est_Current_Pct = returnModel.EngMaths79_Tot_Est_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_Est_Current_Pct_Reason = returnModel.EngMaths79_Tot_Est_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_Est_Previous2_Pct = returnModel.EngMaths79_Tot_Est_Previous2_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_Est_Previous2_Pct_Reason = returnModel.EngMaths79_Tot_Est_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_Est_Previous_Pct = returnModel.EngMaths79_Tot_Est_Previous_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_Est_Previous_Pct_Reason = returnModel.EngMaths79_Tot_Est_Previous_Pct_Coded.Reason;

            return returnModel;
        }
    }
}
