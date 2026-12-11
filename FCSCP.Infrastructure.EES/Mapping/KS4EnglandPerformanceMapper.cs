using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.Infrastructure.EES.Mapping
{
    public class KS4PerformanceMapper
    {

        public static EnglandPerformance Map(
            CodedLightweightParser _lightweightParser,
            IEnumerable<BandingInformation> bandingInformation,
            KS4EnglandPerformanceDTO performanceDTO,
            KS4EnglandInformationSENDTO sen
        )
        {
            var bandingOne = "Well Above Average";
            var bandingTwo = "Above Average";
            var bandingThree = "Average";
            var bandingFour = "Below Average";
            var bandingFive = "Well Below Average";


            // Mapping this way should be swapped to direct call from EES API. 
            var informationDTO_current = bandingInformation.Where(x => x.TimePeriod == "202526");
            var informationDTO_previous = bandingInformation.Where(x => x.TimePeriod == "202425");
            var informationDTO_previous2 = bandingInformation.Where(x => x.TimePeriod == "202324");


            var returnModel = new EnglandPerformance
            {
                AnyQual_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.AnyQual_Tot_Eng_Current_Pct_Coded),
                Attainment8_Dis_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_Eng_Current_Num_Coded),
                Attainment8_Dis_Eng_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_Eng_Previous2_Num_Coded),
                Attainment8_Dis_Eng_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Dis_Eng_Previous_Num_Coded),
                Attainment8_NDi_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_NDi_Eng_Current_Num_Coded),
                Attainment8_Tot_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_Eng_Current_Num_Coded),
                Attainment8_Tot_Eng_Previous2_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_Eng_Previous2_Num_Coded),
                Attainment8_Tot_Eng_Previous_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Attainment8_Tot_Eng_Previous_Num_Coded),
                EngMaths49_Boy_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Boy_Eng_Current_Pct_Coded),
                EngMaths49_Dis_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Dis_Eng_Current_Pct_Coded),
                EngMaths49_Grl_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Grl_Eng_Current_Pct_Coded),
                EngMaths49_NDi_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_NDi_Eng_Current_Pct_Coded),
                EngMaths49_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_Eng_Current_Pct_Coded),
                EngMaths49_Tot_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_Eng_Previous2_Pct_Coded),
                EngMaths49_Tot_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths49_Tot_Eng_Previous_Pct_Coded),
                EngMaths59_Boy_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Boy_Eng_Current_Pct_Coded),
                EngMaths59_Dis_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Dis_Eng_Current_Pct_Coded),
                EngMaths59_Grl_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Grl_Eng_Current_Pct_Coded),
                EngMaths59_NDi_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_NDi_Eng_Current_Pct_Coded),
                EngMaths59_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_Eng_Current_Pct_Coded),
                EngMaths59_Tot_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_Eng_Previous2_Pct_Coded),
                EngMaths59_Tot_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths59_Tot_Eng_Previous_Pct_Coded),
                EngMaths79_Boy_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Boy_Eng_Current_Pct_Coded),
                EngMaths79_Dis_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Dis_Eng_Current_Pct_Coded),
                EngMaths79_Grl_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Grl_Eng_Current_Pct_Coded),
                EngMaths79_NDi_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_NDi_Eng_Current_Pct_Coded),
                EngMaths79_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_Eng_Current_Pct_Coded),
                EngMaths79_Tot_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_Eng_Previous2_Pct_Coded),
                EngMaths79_Tot_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.EngMaths79_Tot_Eng_Previous_Pct_Coded),
                ExamEntriesGSCE_Dis_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_Dis_Eng_Current_Num_Coded),
                ExamEntriesGSCE_NDi_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_NDi_Eng_Current_Num_Coded),
                ExamEntriesGSCE_Tot_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesGSCE_Tot_Eng_Current_Num_Coded),
                ExamEntriesKS4_Dis_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_Dis_Eng_Current_Num_Coded),
                ExamEntriesKS4_NDi_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_NDi_Eng_Current_Num_Coded),
                ExamEntriesKS4_Tot_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.ExamEntriesKS4_Tot_Eng_Current_Num_Coded),
                More1FL_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.More1FL_Tot_Eng_Current_Pct_Coded),
                Pup_Dis_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Dis_Eng_Current_Num_Coded),
                Pup_NDi_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_NDi_Eng_Current_Num_Coded),
                Pup_Tot_Eng_Current_Num_Coded = _lightweightParser.ParseDouble(performanceDTO.Pup_Tot_Eng_Current_Num_Coded),
                TripSci_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(performanceDTO.TripSci_Tot_Eng_Current_Pct_Coded),

                PupSEN_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(sen.PupSEN_Tot_Eng_Current_Pct_Coded),
                PupEHCP_Tot_Eng_Current_Pct_Coded = _lightweightParser.ParseDouble(sen.PupEHCP_Tot_Eng_Current_Pct_Coded),

                Prog8Band_Band1_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingOne).Select(x=> x.Percentage).FirstOrDefault()),

                Prog8Band_Band1_Eng_Previous_Desc = _lightweightParser.ParseString(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingOne).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band2_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingTwo).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band2_Eng_Previous_Desc = _lightweightParser.ParseString(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingTwo).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band3_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingThree).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band3_Eng_Previous_Desc = _lightweightParser.ParseString(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingThree).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band4_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous.
                        Where(x => x.ProgressBanding == bandingFour).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band4_Eng_Previous_Desc = _lightweightParser.ParseString(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingFour).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band5_Eng_Previous_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous.
                        Where(x => x.ProgressBanding == bandingFive).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band5_Eng_Previous_Desc = _lightweightParser.ParseString(informationDTO_previous.
                    Where(x => x.ProgressBanding == bandingFive).Select(x => x.Description).FirstOrDefault()),


                Prog8Band_Band1_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingOne).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band1_Eng_Previous2_Desc = _lightweightParser.ParseString(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingOne).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band2_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingTwo).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band2_Eng_Previous2_Desc = _lightweightParser.ParseString(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingTwo).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band3_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingThree).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band3_Eng_Previous2_Desc = _lightweightParser.ParseString(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingThree).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band4_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingFour).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band4_Eng_Previous2_Desc = _lightweightParser.ParseString(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingFour).Select(x => x.Description).FirstOrDefault()),

                Prog8Band_Band5_Eng_Previous2_Pct_Coded = _lightweightParser.ParseDouble(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingFive).Select(x => x.Percentage).FirstOrDefault()),

                Prog8Band_Band5_Eng_Previous2_Desc = _lightweightParser.ParseString(informationDTO_previous2.
                    Where(x => x.ProgressBanding == bandingFive).Select(x => x.Description).FirstOrDefault()),  



    };

            returnModel.Attainment8_Tot_Eng_Current_Num = returnModel.Attainment8_Tot_Eng_Current_Num_Coded.Value;
            returnModel.Attainment8_Tot_Eng_Previous2_Num = returnModel.Attainment8_Tot_Eng_Previous2_Num_Coded.Value;
            returnModel.Attainment8_Tot_Eng_Previous_Num = returnModel.Attainment8_Tot_Eng_Previous_Num_Coded.Value;
            returnModel.EngMaths49_Boy_Eng_Current_Pct = returnModel.EngMaths49_Boy_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Grl_Eng_Current_Pct = returnModel.EngMaths49_Grl_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_Eng_Current_Pct = returnModel.EngMaths49_Tot_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_Eng_Previous2_Pct = returnModel.EngMaths49_Tot_Eng_Previous2_Pct_Coded.Value;
            returnModel.EngMaths49_Tot_Eng_Previous_Pct = returnModel.EngMaths49_Tot_Eng_Previous_Pct_Coded.Value;
            returnModel.EngMaths59_Boy_Eng_Current_Pct = returnModel.EngMaths59_Boy_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Grl_Eng_Current_Pct = returnModel.EngMaths59_Grl_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_Eng_Current_Pct = returnModel.EngMaths59_Tot_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_Eng_Previous2_Pct = returnModel.EngMaths59_Tot_Eng_Previous2_Pct_Coded.Value;
            returnModel.EngMaths59_Tot_Eng_Previous_Pct = returnModel.EngMaths59_Tot_Eng_Previous_Pct_Coded.Value;
            returnModel.EngMaths79_Boy_Eng_Current_Pct = returnModel.EngMaths79_Boy_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Grl_Eng_Current_Pct = returnModel.EngMaths79_Grl_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_Eng_Current_Pct = returnModel.EngMaths79_Tot_Eng_Current_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_Eng_Previous2_Pct = returnModel.EngMaths79_Tot_Eng_Previous2_Pct_Coded.Value;
            returnModel.EngMaths79_Tot_Eng_Previous_Pct = returnModel.EngMaths79_Tot_Eng_Previous_Pct_Coded.Value;


            returnModel.Attainment8_Tot_Eng_Current_Num_Reason = returnModel.Attainment8_Tot_Eng_Current_Num_Coded.Reason;
            returnModel.Attainment8_Tot_Eng_Previous2_Num_Reason = returnModel.Attainment8_Tot_Eng_Previous2_Num_Coded.Reason;
            returnModel.Attainment8_Tot_Eng_Previous_Num_Reason = returnModel.Attainment8_Tot_Eng_Previous_Num_Coded.Reason;
            returnModel.EngMaths49_Boy_Eng_Current_Pct_Reason = returnModel.EngMaths49_Boy_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Grl_Eng_Current_Pct_Reason = returnModel.EngMaths49_Grl_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_Eng_Current_Pct_Reason = returnModel.EngMaths49_Tot_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_Eng_Previous2_Pct_Reason = returnModel.EngMaths49_Tot_Eng_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths49_Tot_Eng_Previous_Pct_Reason = returnModel.EngMaths49_Tot_Eng_Previous_Pct_Coded.Reason;
            returnModel.EngMaths59_Boy_Eng_Current_Pct_Reason = returnModel.EngMaths59_Boy_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Grl_Eng_Current_Pct_Reason = returnModel.EngMaths59_Grl_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_Eng_Current_Pct_Reason = returnModel.EngMaths59_Tot_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_Eng_Previous2_Pct_Reason = returnModel.EngMaths59_Tot_Eng_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths59_Tot_Eng_Previous_Pct_Reason = returnModel.EngMaths59_Tot_Eng_Previous_Pct_Coded.Reason;
            returnModel.EngMaths79_Boy_Eng_Current_Pct_Reason = returnModel.EngMaths79_Boy_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Grl_Eng_Current_Pct_Reason = returnModel.EngMaths79_Grl_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_Eng_Current_Pct_Reason = returnModel.EngMaths79_Tot_Eng_Current_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_Eng_Previous2_Pct_Reason = returnModel.EngMaths79_Tot_Eng_Previous2_Pct_Coded.Reason;
            returnModel.EngMaths79_Tot_Eng_Previous_Pct_Reason = returnModel.EngMaths79_Tot_Eng_Previous_Pct_Coded.Reason;

            return returnModel;
        }
    }
}
