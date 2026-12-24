using SAPPub.Core.ValueObjects;
using System.Diagnostics.CodeAnalysis;

namespace SAPPub.Core.Entities.Performance;

[ExcludeFromCodeCoverage]
public class KS5EnglandPerformance
{
    public string Id { get; set; } = string.Empty;

    // A level Progress score for England average
    public CodedDouble VA_INS_ALEV_Eng_Current_Num_Coded { get; set; }

    // Alevel Average result points for England - Current
    public CodedDouble TALLPPE_ALEV_1618_Eng_Current_Num_Coded { get; set; }

    // Alevel Average result points for England - Previous
    public CodedDouble TALLPPE_ALEV_1618_Eng_Previous_Num_Coded { get; set; }

    // Alevel Average result points for England - TwoYearsAgo
    public CodedDouble TALLPPE_ALEV_1618_Eng_Previous2_Num_Coded { get; set; }

    // A level Average result grade for England - Current
    public CodedString TALLPPEGRD_ALEV_1618_Eng_Current { get; set; }

    // A level Average result grade for England - Previous
    public CodedString TALLPPEGRD_ALEV_1618_Eng_Previous { get; set; }

    // A level Average result grade for England - TwoYearsAgo
    public CodedString TALLPPEGRD_ALEV_1618_Eng_Previous2 { get; set; }

    // Academic qualifications Progress score for England average
    public CodedDouble VA_INS_ACAD_Eng_Current_Num_Coded { get; set; }

    // Academic qualifications Average result points for England - Current
    public CodedDouble TALLPPE_ACAD_1618_Eng_Current_Num_Coded { get; set; }

    // Academic qualifications Average result points for England - Previous
    public CodedDouble TALLPPE_ACAD_1618_Eng_Previous_Num_Coded { get; set; }

    // Academic qualifications Average result points for England - Previous2
    public CodedDouble TALLPPE_ACAD_1618_Eng_Previous2_Num_Coded { get; set; }

    // Academic qualifications Average result grade for England - Current
    public CodedString TALLPPEGRD_ACAD_1618_Eng_Current { get; set; }

    // Academic qualifications Average result grade for England - Previous
    public CodedString TALLPPEGRD_ACAD_1618_Eng_Previous { get; set; }

    // Academic qualifications Average result grade for England - Previous2
    public CodedString TALLPPEGRD_ACAD_1618_Eng_Previous2 { get; set; }

    // Applied general qualifications Progress score for England average
    public CodedDouble VA_INS_AGEN_Eng_Current_Num_Coded { get; set; }

    // Applied general qualifications Average result points for England - Current
    public CodedDouble TALLPPE_AGEN_Eng_Current_Num_Coded { get; set; }

    // Applied general qualifications Average result points for England - Previous
    public CodedDouble TALLPPE_AGEN_Eng_Previous_Num_Coded { get; set; }

    // Applied general qualifications Average result points for England - Previous2
    public CodedDouble TALLPPE_AGEN_Eng_Previous2_Num_Coded { get; set; }

    // Applied general qualifications Average result grade for England - Current
    public CodedString TALLPPEGRD_AGEN_Eng_Current { get; set; }

    // Applied general qualifications Average result grade for England - Previous
    public CodedString TALLPPEGRD_AGEN_Eng_Previous { get; set; }

    // Applied general qualifications Average result grade for England - Previous2
    public CodedString TALLPPEGRD_AGEN_Eng_Previous2 { get; set; }

    // Tech level Progress score for England average
    public CodedDouble VA_INS_TECHLEV_Eng_Current_Num_Coded { get; set; }

    // Tech level Average result points for England - Current
    public CodedDouble TALLPPE_TECHLEV_Eng_Current_Num_Coded { get; set; }

    // Tech level Average result points for England - Previous
    public CodedDouble TALLPPE_TECHLEV_Eng_Previous_Num_Coded { get; set; }

    // Tech level Average result points for England - Previous2
    public CodedDouble TALLPPE_TECHLEV_Eng_Previous2_Num_Coded { get; set; }

    // Tech level Average result grade for England - Current
    public CodedString TALLPPEGRD_TECHLEV_Eng_Current { get; set; }

    // Tech level Average result grade for England - Previous
    public CodedString TALLPPEGRD_TECHLEV_Eng_Previous { get; set; }

    // Tech level Average result grade for England - Previous2
    public CodedString TALLPPEGRD_TECHLEV_Eng_Previous2 { get; set; }

    public CodedDouble TALLPUP_TLEV_Eng_Current_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_DIS_Eng_Current_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    public CodedDouble TALLPPE_TLEV_Eng_Current_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_DIS_Eng_Current_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }
    public CodedString TALLPPEGRD_TLEV_Eng_Current { get; set; }
    public CodedString TALLPPEGRD_TLEV_Eng_Previous { get; set; }
    public CodedString TALLPPEGRD_TLEV_Eng_Previous2 { get; set; }
    public CodedString TALLPPEGRD_TLEV_DIS_Eng_Current { get; set; }
    public CodedString TALLPPEGRD_TLEV_NOTDIS_Eng_Current { get; set; }

    public CodedDouble VA_INS_ALEV_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_ALEV_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_ACAD_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_ACAD_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_AGEN_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_AGEN_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHLEV_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHLEV_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHCERT_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHCERT_Eng_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_TLEV_Eng_Current_Num_Coded { get; set; }
    public CodedDouble VA_INS_TLEV_Eng_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_TLEV_Eng_Previous2_Num_Coded { get; set; }

    // Tech Cert Progress score for England average
    public CodedDouble VA_INS_TECHCERT_Eng_Current_Num_Coded { get; set; }

    // Tech Cert Average result points for England - Current
    public CodedDouble TALLPPE_TECHCERT_Eng_Current_Num_Coded { get; set; }

    // Tech Cert Average result points for England - Previous
    public CodedDouble TALLPPE_TECHCERT_Eng_Previous_Num_Coded { get; set; }

    // Tech Cert Average result points for England - Previous2
    public CodedDouble TALLPPE_TECHCERT_Eng_Previous2_Num_Coded { get; set; }

    // Tech Cert Average result grade for England - Current
    public CodedString TALLPPEGRD_TECHCERT_Eng_Current { get; set; }

    // Tech Cert Average result grade for England - Previous
    public CodedString TALLPPEGRD_TECHCERT_Eng_Previous { get; set; }

    // Tech Cert Average result grade for England - Previous2
    public CodedString TALLPPEGRD_TECHCERT_Eng_Previous2 { get; set; }

    // A levels additional data england points
    public CodedDouble TB3PTSE_Eng_Current_Num_Coded { get; set; }

    // A levels additional data england grade
    public CodedString TB3PTSE_GRD_Eng_Current { get; set; }

    // Advanced level maths qualification percentage
    public CodedDouble L3M_PER_Eng_Current_Pct_Coded { get; set; }

    // Average progress for English
    public CodedDouble PROGEX_E_Eng_Current_Num_Coded { get; set; }

    // Entered for English qualifications ENG
    public CodedDouble ENTRY_PER_E_Eng_Current_Pct_Coded { get; set; }

    // Average progress for Maths
    public CodedDouble PROGEX_M_Eng_Current_Num_Coded { get; set; }

    // Entered for Maths qualifications ENG
    public CodedDouble ENTRY_PER_M_Eng_Current_Pct_Coded { get; set; }

    // Average progress for England
    // English - Disadvantaged
    public CodedDouble PROGEX_E_DIS_Eng_Current_Num_Coded { get; set; }
    // English - Not Dis.
    public CodedDouble PROGEX_E_NOTDIS_Eng_Current_Num_Coded { get; set; }
    // Maths - Disadvantaged
    public CodedDouble PROGEX_M_DIS_Eng_Current_Num_Coded { get; set; }
    // Maths - Not Dis.
    public CodedDouble PROGEX_M_NOTDIS_Eng_Current_Num_Coded { get; set; }


    //Number of students LA
    // English - Disadvantaged
    public CodedDouble T_SCOPEEX_E_DIS_Eng_Current_Num_Coded { get; set; }
    // English - Not Dis.
    public CodedDouble T_SCOPEEX_E_NOTDIS_Eng_Current_Num_Coded { get; set; }
    // Maths - Disadvantaged
    public CodedDouble T_SCOPEEX_M_DIS_Eng_Current_Num_Coded { get; set; }
    // Maths - Not Dis.
    public CodedDouble T_SCOPEEX_M_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // A Level DisAdvantaged

    // Number of students for England - Disadvantaged - A Level
    public CodedDouble TALLPUP_ALEV_1618_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Disadvantaged - A Level
    public CodedDouble VA_INS_ALEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Disadvantaged - A Level
    public CodedDouble UCI_INS_ALEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Disadvantaged - A Level
    public CodedDouble LCI_INS_ALEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Disadvantaged - A Level
    public CodedString TALLPPEGRD_ALEV_DIS_Eng_Current { get; set; }

    // Points for England - Disadvantaged - A Level
    public CodedDouble TALLPPE_ALEV_1618_DIS_Eng_Current_Num_Coded { get; set; }

    // A Level Non-DisAdvantaged

    // Number of students for England - Non-Disadvantaged - A Level
    public CodedDouble TALLPUP_ALEV_1618_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Non-Disadvantaged - A Level
    public CodedDouble VA_INS_ALEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Non-Disadvantaged - A Level
    public CodedDouble UCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Non-Disadvantaged - A Level
    public CodedDouble LCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Non-Disadvantaged - A Level
    public CodedString TALLPPEGRD_ALEV_NOTDIS_Eng_Current { get; set; }

    // Points for England - Non-Disadvantaged - A Level
    public CodedDouble TALLPPE_ALEV_1618_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Academic qualifications DisAdvantaged

    // Number of students for England - Disadvantaged - Academic qualifications
    public CodedDouble TALLPUP_ACAD_1618_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Disadvantaged - Academic qualifications
    public CodedDouble VA_INS_ACAD_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Disadvantaged - Academic qualifications
    public CodedDouble UCI_INS_ACAD_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Disadvantaged - Academic qualifications
    public CodedDouble LCI_INS_ACAD_DIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Disadvantaged - Academic qualifications
    public CodedString TALLPPEGRD_ACAD_DIS_Eng_Current { get; set; }

    // Points for England - Disadvantaged - Academic qualifications
    public CodedDouble TALLPPE_ACAD_1618_DIS_Eng_Current_Num_Coded { get; set; }

    // Academic qualifications Non-DisAdvantaged

    // Number of students for England - Non-Disadvantaged - Academic qualifications
    public CodedDouble TALLPUP_ACAD_1618_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Non-Disadvantaged - Academic qualifications
    public CodedDouble VA_INS_ACAD_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Non-Disadvantaged - Academic qualifications
    public CodedDouble UCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Non-Disadvantaged - Academic qualifications
    public CodedDouble LCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Non-Disadvantaged - Academic qualifications
    public CodedString TALLPPEGRD_ACAD_NOTDIS_Eng_Current { get; set; }

    // Points for England - Non-Disadvantaged - Academic qualifications
    public CodedDouble TALLPPE_ACAD_1618_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Applied general qualifications DisAdvantaged

    // Number of students for England - Disadvantaged - Applied general qualifications
    public CodedDouble TALLPUP_AGEN_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Disadvantaged - Academic qualifications
    public CodedDouble VA_INS_AGEN_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Disadvantaged - Applied general qualifications
    public CodedDouble UCI_INS_AGEN_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Disadvantaged - Applied general qualifications
    public CodedDouble LCI_INS_AGEN_DIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Disadvantaged - Applied general qualifications
    public CodedString TALLPPEGRD_AGEN_DIS_Eng_Current { get; set; }

    // Points for England - Disadvantaged - Applied general qualifications
    public CodedDouble TALLPPE_AGEN_DIS_Eng_Current_Num_Coded { get; set; }

    // Applied general qualifications Non-DisAdvantaged

    // Number of students for England - Non-Disadvantaged - Applied general qualifications
    public CodedDouble TALLPUP_AGEN_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Non-Disadvantaged - Applied general qualifications
    public CodedDouble VA_INS_AGEN_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Non-Disadvantaged - Applied general qualifications
    public CodedDouble UCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Non-Disadvantaged - Applied general qualifications
    public CodedDouble LCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Non-Disadvantaged - Applied general qualifications
    public CodedString TALLPPEGRD_AGEN_NOTDIS_Eng_Current { get; set; }

    // Points for England - Non-Disadvantaged - Applied general qualifications
    public CodedDouble TALLPPE_AGEN_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Tech Levels DisAdvantaged

    // Number of students for England - Disadvantaged - Tech Levels
    public CodedDouble TALLPUP_TECHLEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Disadvantaged - Academic qualifications
    public CodedDouble VA_INS_TECHLEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Disadvantaged - Tech Levels
    public CodedDouble UCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Disadvantaged - Tech Levels
    public CodedDouble LCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Disadvantaged - Tech Levels
    public CodedString TALLPPEGRD_TECHLEV_DIS_Eng_Current { get; set; }

    // Points for England - Disadvantaged - Tech Levels
    public CodedDouble TALLPPE_TECHLEV_DIS_Eng_Current_Num_Coded { get; set; }

    // Tech Levels Non-DisAdvantaged

    // Number of students for England - Non-Disadvantaged - Tech Levels
    public CodedDouble TALLPUP_TECHLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Non-Disadvantaged - Tech Levels
    public CodedDouble VA_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Non-Disadvantaged - Tech Levels
    public CodedDouble UCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Non-Disadvantaged - Tech Levels
    public CodedDouble LCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Non-Disadvantaged - Tech Levels
    public CodedString TALLPPEGRD_TECHLEV_NOTDIS_Eng_Current { get; set; }

    // Points for England - Non-Disadvantaged - Tech Levels
    public CodedDouble TALLPPE_TECHLEV_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Tech Certificates DisAdvantaged

    // Number of students for England - Disadvantaged - Tech Certificates
    public CodedDouble TALLPUP_TECHCERT_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Disadvantaged - Tech Certificates
    public CodedDouble VA_INS_TECHCERT_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Disadvantaged - Tech Certificates
    public CodedDouble UCI_INS_TECHCERT_DIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Disadvantaged - Tech Certificates
    public CodedDouble LCI_INS_TECHCERT_DIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Disadvantaged - Tech Certificates
    public CodedString TALLPPEGRD_TECHCERT_DIS_Eng_Current { get; set; }

    // Points for England - Disadvantaged - Tech Certificates
    public CodedDouble TALLPPE_TECHCERT_DIS_Eng_Current_Num_Coded { get; set; }

    // Tech Certificates Non-DisAdvantaged

    // Number of students for England - Non-Disadvantaged - Tech Certificates
    public CodedDouble TALLPUP_TECHCERT_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress score for England - Non-Disadvantaged - Tech Certificates
    public CodedDouble VA_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England upper - Non-Disadvantaged - Tech Certificates
    public CodedDouble UCI_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress confidence interval for England lower - Non-Disadvantaged - Tech Certificates
    public CodedDouble LCI_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Grade for England - Non-Disadvantaged - Tech Certificates
    public CodedString TALLPPEGRD_TECHCERT_NOTDIS_Eng_Current { get; set; }

    // Points for England - Non-Disadvantaged - Tech Certificates
    public CodedDouble TALLPPE_TECHCERT_NOTDIS_Eng_Current_Num_Coded { get; set; }

    // Progress banding - percentage of providers in each banding, and reasoning
    // description for each banding, per cohort
    // Current year only
    public CodedDouble ProgBand_Alev_Band1_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Alev_Band1_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Alev_Band2_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Alev_Band2_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Alev_Band3_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Alev_Band3_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Alev_Band4_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Alev_Band4_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Alev_Band5_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Alev_Band5_Eng_Current_Desc { get; set; }

    public CodedDouble ProgBand_Acad_Band1_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Acad_Band1_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Acad_Band2_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Acad_Band2_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Acad_Band3_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Acad_Band3_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Acad_Band4_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Acad_Band4_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Acad_Band5_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Acad_Band5_Eng_Current_Desc { get; set; }

    public CodedDouble ProgBand_Agen_Band1_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Agen_Band1_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Agen_Band2_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Agen_Band2_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Agen_Band3_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Agen_Band3_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Agen_Band4_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Agen_Band4_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Agen_Band5_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Agen_Band5_Eng_Current_Desc { get; set; }

    public CodedDouble ProgBand_TECHLEV_Band1_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_TECHLEV_Band1_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_TECHLEV_Band2_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_TECHLEV_Band2_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_TECHLEV_Band3_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_TECHLEV_Band3_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_TECHLEV_Band4_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_TECHLEV_Band4_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_TECHLEV_Band5_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_TECHLEV_Band5_Eng_Current_Desc { get; set; }

    public CodedDouble ProgBand_Techcert_Band1_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Techcert_Band1_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Techcert_Band2_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Techcert_Band2_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Techcert_Band3_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Techcert_Band3_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Techcert_Band4_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Techcert_Band4_Eng_Current_Desc { get; set; }
    public CodedDouble ProgBand_Techcert_Band5_Eng_Current_Pct_Coded { get; set; }
    public CodedString ProgBand_Techcert_Band5_Eng_Current_Desc { get; set; }

    // A Levels Retained and assessed measures

    // Percentage of students retained and assessed - A Levels - Current
    public CodedDouble PT_RET_ASSESSED_ALEV_Eng_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - A Levels - Previous
    public CodedDouble PT_RET_ASSESSED_ALEV_Eng_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - A Levels - Previous2
    public CodedDouble PT_RET_ASSESSED_ALEV_Eng_Previous2_Pct_Coded { get; set; }

    // Academic qualifications Retained and assessed measures

    // Percentage of students retained and assessed - Academic qualifications - Current
    public CodedDouble PT_RET_ASSESSED_ACAD_Eng_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Academic qualifications - Previous
    public CodedDouble PT_RET_ASSESSED_ACAD_Eng_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Academic qualifications - Previous2
    public CodedDouble PT_RET_ASSESSED_ACAD_Eng_Previous2_Pct_Coded { get; set; }

    // Applied general qualifications Retained and assessed measures

    // Percentage of students retained and assessed - Applied general qualifications - Current
    public CodedDouble PT_RET_ASSESSED_AGEN_Eng_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Applied general qualifications - Previous
    public CodedDouble PT_RET_ASSESSED_AGEN_Eng_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Applied general qualifications - Previous2
    public CodedDouble PT_RET_ASSESSED_AGEN_Eng_Previous2_Pct_Coded { get; set; }

    // Tech Levels Retained and assessed measures

    // Percentage of students retained and assessed - Tech Levels - Current
    public CodedDouble PT_RET_ASSESSED_TECHLEV_Eng_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Tech Levels - Previous
    public CodedDouble PT_RET_ASSESSED_TECHLEV_Eng_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Tech Levels - Previous2
    public CodedDouble PT_RET_ASSESSED_TECHLEV_Eng_Previous2_Pct_Coded { get; set; }

    // Technical Certificates Retained and assessed measures

    // Percentage of students retained and assessed - Technical Certificates - Current
    public CodedDouble PT_RET_ASSESSED_TECHCERT_Eng_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Technical Certificates - Previous
    public CodedDouble PT_RET_ASSESSED_TECHCERT_Eng_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Technical Certificates - Previous2
    public CodedDouble PT_RET_ASSESSED_TECHCERT_Eng_Previous2_Pct_Coded { get; set; }
}
