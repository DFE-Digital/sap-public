using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.Entities.Performance;

public class KS5EstablishmentPerformance
{
    public string Id { get; set; } = string.Empty;

    // A level Total number of students who completed at least one of this qualification type - Current
    public CodedDouble TALLPUP_ALEV_1618_Est_Current_Num_Coded { get; set; }

    // A level Total number of students who completed at least one of this qualification type - Previous
    public CodedDouble TALLPUP_ALEV_1618_Est_Previous_Num_Coded { get; set; }

    // A level Total number of students who completed at least one of this qualification type - TwoYearsAgo
    public CodedDouble TALLPUP_ALEV_1618_Est_Previous2_Num_Coded { get; set; }

    // A level Progress score for the school / college
    public CodedDouble VA_INS_ALEV_Est_Current_Num_Coded { get; set; }

    // A level Progress banding for the school / college
    public CodedString PROGRESS_BAND_ALEV_Est_Current { get; set; }

    // A level Progress confidence interval for the school / college upper
    public CodedDouble UCI_INS_ALEV_Est_Current_Num_Coded { get; set; }

    // A level Progress confidence interval for the school / college lower
    public CodedDouble LCI_INS_ALEV_Est_Current_Num_Coded { get; set; }

    // A level Average result points for the school / college lower - Current
    public CodedDouble TALLPPE_ALEV_1618_Est_Current_Num_Coded { get; set; }

    // A level Average result points for the school / college lower - Previous
    public CodedDouble TALLPPE_ALEV_1618_Est_Previous_Num_Coded { get; set; }

    // A level Average result points for the school / college lower - TwoYearsAgo
    public CodedDouble TALLPPE_ALEV_1618_Est_Previous2_Num_Coded { get; set; }

    // A level Average result grade for the school / college - Current
    public CodedString TALLPPEGRD_ALEV_1618_Est_Current { get; set; }

    // A level Average result grade for the school / college - Previous
    public CodedString TALLPPEGRD_ALEV_1618_Est_Previous { get; set; }

    // A level Average result grade for the school / college - TwoYearsAgo
    public CodedString TALLPPEGRD_ALEV_1618_Est_Previous2 { get; set; }

    // Academic qualifications Total number of students who completed at least one of this qualification type - Current
    public CodedDouble TALLPUP_ACAD_1618_Est_Current_Num_Coded { get; set; }

    // Academic qualifications Total number of students who completed at least one of this qualification type - Previous
    public CodedDouble TALLPUP_ACAD_1618_Est_Previous_Num_Coded { get; set; }

    // Academic qualifications Total number of students who completed at least one of this qualification type - Previous2
    public CodedDouble TALLPUP_ACAD_1618_Est_Previous2_Num_Coded { get; set; }

    // Academic qualifications Progress score for the school / college
    public CodedDouble VA_INS_ACAD_Est_Current_Num_Coded { get; set; }

    // Academic qualifications Progress banding for the school / college
    public CodedString PROGRESS_BAND_ACAD_Est_Current { get; set; }

    // Academic qualifications Progress confidence interval for the school / college upper
    public CodedDouble UCI_INS_ACAD_Est_Current_Num_Coded { get; set; }

    // Academic qualifications Progress confidence interval for the school / college lower
    public CodedDouble LCI_INS_ACAD_Est_Current_Num_Coded { get; set; }

    // Academic qualifications Average result points for the school / college - Current
    public CodedDouble TALLPPE_ACAD_1618_Est_Current_Num_Coded { get; set; }

    // Academic qualifications Average result points for the school / college - Previous
    public CodedDouble TALLPPE_ACAD_1618_Est_Previous_Num_Coded { get; set; }

    // Academic qualifications Average result points for the school / college - Previous2
    public CodedDouble TALLPPE_ACAD_1618_Est_Previous2_Num_Coded { get; set; }

    // Academic qualifications Average result grade for the school / college - Current
    public CodedString TALLPPEGRD_ACAD_1618_Est_Current { get; set; }

    // Academic qualifications Average result grade for the school / college - Previous
    public CodedString TALLPPEGRD_ACAD_1618_Est_Previous { get; set; }

    // Academic qualifications Average result grade for the school / college - Previous2
    public CodedString TALLPPEGRD_ACAD_1618_Est_Previous2 { get; set; }

    // Applied general qualifications Total number of students who completed at least one of this qualification type - Current
    public CodedDouble TALLPUP_AGEN_Est_Current_Num_Coded { get; set; }

    // Applied general qualifications Total number of students who completed at least one of this qualification type - Previous
    public CodedDouble TALLPUP_AGEN_Est_Previous_Num_Coded { get; set; }

    // Applied general qualifications Total number of students who completed at least one of this qualification type - Previous2
    public CodedDouble TALLPUP_AGEN_Est_Previous2_Num_Coded { get; set; }

    // Applied general qualifications Progress score for the school / college
    public CodedDouble VA_INS_AGEN_Est_Current_Num_Coded { get; set; }

    // Applied general qualifications Progress banding for the school / college
    public CodedString PROGRESS_BAND_AGEN_Est_Current { get; set; }

    // Applied general qualifications Progress confidence interval for the school / college upper
    public CodedDouble UCI_INS_AGEN_Est_Current_Num_Coded { get; set; }

    // Applied general qualifications Progress confidence interval for the school / college lower
    public CodedDouble LCI_INS_AGEN_Est_Current_Num_Coded { get; set; }

    // Applied general qualifications Average result points for the school / college - Current
    public CodedDouble TALLPPE_AGEN_Est_Current_Num_Coded { get; set; }

    // Applied general qualifications Average result points for the school / college - Previous
    public CodedDouble TALLPPE_AGEN_Est_Previous_Num_Coded { get; set; }

    // Applied general qualifications Average result points for the school / college - Previous2
    public CodedDouble TALLPPE_AGEN_Est_Previous2_Num_Coded { get; set; }

    // Applied general qualifications Average result grade for the school / college - Current
    public CodedString TALLPPEGRD_AGEN_Est_Current { get; set; }

    // Applied general qualifications Average result grade for the school / college - Previous
    public CodedString TALLPPEGRD_AGEN_Est_Previous { get; set; }

    // Applied general qualifications Average result grade for the school / college - Previous2
    public CodedString TALLPPEGRD_AGEN_Est_Previous2 { get; set; }

    // Tech level Total number of students who completed at least one of this qualification type - Current
    public CodedDouble TALLPUP_TECHLEV_Est_Current_Num_Coded { get; set; }

    // Tech level Total number of students who completed at least one of this qualification type - Previous
    public CodedDouble TALLPUP_TECHLEV_Est_Previous_Num_Coded { get; set; }

    // Tech level Total number of students who completed at least one of this qualification type - Previous2
    public CodedDouble TALLPUP_TECHLEV_Est_Previous2_Num_Coded { get; set; }

    // Tech level Progress score for the school / college
    public CodedDouble VA_INS_TECHLEV_Est_Current_Num_Coded { get; set; }

    // Tech level Progress banding for the school / college
    public CodedString PROGRESS_BAND_TECHLEV_Est_Current { get; set; }

    // Tech level Progress confidence interval for the school / college upper
    public CodedDouble UCI_INS_TECHLEV_Est_Current_Num_Coded { get; set; }

    // Tech level Progress confidence interval for the school / college lower
    public CodedDouble LCI_INS_TECHLEV_Est_Current_Num_Coded { get; set; }

    // Tech level Average result points for the school / college - Current
    public CodedDouble TALLPPE_TECHLEV_Est_Current_Num_Coded { get; set; }

    // Tech level Average result points for the school / college - Previous
    public CodedDouble TALLPPE_TECHLEV_Est_Previous_Num_Coded { get; set; }

    // Tech level Average result points for the school / college - Previous2
    public CodedDouble TALLPPE_TECHLEV_Est_Previous2_Num_Coded { get; set; }

    // Tech level Average result grade for the school / college - Current
    public CodedString TALLPPEGRD_TECHLEV_Est_Current { get; set; }

    // Tech level Average result grade for the school / college - Previous
    public CodedString TALLPPEGRD_TECHLEV_Est_Previous { get; set; }

    // Tech level Average result grade for the school / college - Previous2
    public CodedString TALLPPEGRD_TECHLEV_Est_Previous2 { get; set; }

    public CodedDouble TALLPUP_TLEV_Est_Current_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_Est_Previous_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_DIS_Est_Current_Num_Coded { get; set; }
    public CodedDouble TALLPUP_TLEV_NOTDIS_Est_Current_Num_Coded { get; set; }


    public CodedDouble TALLPPE_TLEV_Est_Current_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_Est_Previous_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble TALLPPE_TLEV_DIS_Est_Current_Num_Coded { get; set; }

    public CodedString TALLPPEGRD_TLEV_Est_Current { get; set; }
    public CodedString TALLPPEGRD_TLEV_Est_Previous { get; set; }
    public CodedString TALLPPEGRD_TLEV_Est_Previous2 { get; set; }
    public CodedString TALLPPEGRD_TLEV_DIS_Est_Current { get; set; }
    public CodedString TALLPPEGRD_TLEV_DIS_Est_Previous { get; set; }

    public CodedDouble VA_INS_ALEV_Est_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_ALEV_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_ACAD_Est_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_ACAD_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_AGEN_Est_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_AGEN_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHLEV_Est_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHLEV_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHCERT_Est_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_TECHCERT_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble VA_INS_TLEV_Est_Current_Num_Coded { get; set; }
    public CodedDouble VA_INS_TLEV_Est_Previous_Num_Coded { get; set; }
    public CodedDouble VA_INS_TLEV_Est_Previous2_Num_Coded { get; set; }

    public CodedString PROGRESS_BAND_ALEV_Est_Previous { get; set; }
    public CodedString PROGRESS_BAND_ALEV_Est_Previous2 { get; set; }
    public CodedString PROGRESS_BAND_ACAD_Est_Previous { get; set; }
    public CodedString PROGRESS_BAND_ACAD_Est_Previous2 { get; set; }
    public CodedString PROGRESS_BAND_AGEN_Est_Previous { get; set; }
    public CodedString PROGRESS_BAND_AGEN_Est_Previous2 { get; set; }
    public CodedString PROGRESS_BAND_TECHLEV_Est_Previous { get; set; }
    public CodedString PROGRESS_BAND_TECHLEV_Est_Previous2 { get; set; }
    public CodedString PROGRESS_BAND_TECHCERT_Est_Previous { get; set; }
    public CodedString PROGRESS_BAND_TECHCERT_Est_Previous2 { get; set; }
    public CodedString PROGRESS_BAND_TLEV_Est_Current { get; set; }
    public CodedString PROGRESS_BAND_TLEV_Est_Previous { get; set; }
    public CodedString PROGRESS_BAND_TLEV_Est_Previous2 { get; set; }

    public CodedString PROGRESS_SIGNIFICANCE_ALEV_Est_Current { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_ALEV_Est_Previous { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_ALEV_Est_Previous2 { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_ACAD_Est_Current { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_ACAD_Est_Previous { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_ACAD_Est_Previous2 { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_AGEN_Est_Current { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_AGEN_Est_Previous { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_AGEN_Est_Previous2 { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_TECHLEV_Est_Current { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous2 { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_TECHCERT_Est_Current { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_TECHCERT_Est_Previous { get; set; }
    public CodedString PROGRESS_SIGNIFICANCE_TECHCERT_Est_Previous2 { get; set; }

    // Tech Cert Total number of students who completed at least one of this qualification type - Current
    public CodedDouble TALLPUP_TECHCERT_Est_Current_Num_Coded { get; set; }

    // Tech Cert Total number of students who completed at least one of this qualification type - Previous
    public CodedDouble TALLPUP_TECHCERT_Est_Previous_Num_Coded { get; set; }

    // Tech Cert Total number of students who completed at least one of this qualification type - Previous2
    public CodedDouble TALLPUP_TECHCERT_Est_Previous2_Num_Coded { get; set; }

    // Tech Cert Progress score for the school / college
    public CodedDouble VA_INS_TECHCERT_Est_Current_Num_Coded { get; set; }

    // Tech Cert Progress banding for the school / college
    public CodedString PROGRESS_BAND_TECHCERT_Est_Current { get; set; }

    // Tech Cert Progress confidence interval for the school / college upper
    public CodedDouble UCI_INS_TECHCERT_Est_Current_Num_Coded { get; set; }

    // Tech Cert Progress confidence interval for the school / college lower
    public CodedDouble LCI_INS_TECHCERT_Est_Current_Num_Coded { get; set; }

    // Tech Cert Average result points for the school / college - Current
    public CodedDouble TALLPPE_TECHCERT_Est_Current_Num_Coded { get; set; }

    // Tech Cert Average result points for the school / college - Previous
    public CodedDouble TALLPPE_TECHCERT_Est_Previous_Num_Coded { get; set; }

    // Tech Cert Average result points for the school / college - Previous2
    public CodedDouble TALLPPE_TECHCERT_Est_Previous2_Num_Coded { get; set; }

    // Tech Cert Average result grade for the school / college - Current
    public CodedString TALLPPEGRD_TECHCERT_Est_Current { get; set; }

    // Tech Cert Average result grade for the school / college - Previous
    public CodedString TALLPPEGRD_TECHCERT_Est_Previous { get; set; }

    // Tech Cert Average result grade for the school / college - Previous2
    public CodedString TALLPPEGRD_TECHCERT_Est_Previous2 { get; set; }

    // A level additional data Number of students
    public CodedDouble TINCLUDE_B3_Est_Current_Num_Coded { get; set; }

    // A level additional data establishment points
    public CodedDouble TB3PTSE_Est_Current_Num_Coded { get; set; }

    // A level additional data establishment grade
    public CodedString TB3PTSE_GRD_Est_Current { get; set; }

    // Advanced level maths qualification percentage
    public CodedDouble L3M_PER_Est_Current_Pct_Coded { get; set; }

    // Number of students for English progress
    public CodedDouble T_SCOPEEX_E_Est_Current_Num_Coded { get; set; }

    // Average progress in English for establishment
    public CodedDouble PROGEX_E_Est_Current_Num_Coded { get; set; }

    // Entered (pct) for English for establishment
    public CodedDouble ENTRY_PER_E_Est_Current_Pct_Coded { get; set; }

    // Number of students for Maths progress
    public CodedDouble T_SCOPEEX_M_Est_Current_Num_Coded { get; set; }

    // Average progress in Maths for establishment
    public CodedDouble PROGEX_M_Est_Current_Num_Coded { get; set; }

    // Entered (pct) for Maths for establishment
    public CodedDouble ENTRY_PER_M_Est_Current_Pct_Coded { get; set; }

    // Average progress for establishment - English - Disadvantaged
    public CodedDouble PROGEX_E_DIS_Est_Current_Num_Coded { get; set; }

    // Average progress for establishment - English - Disadvantaged
    public CodedDouble PROGEX_M_DIS_Est_Current_Num_Coded { get; set; }

    // Number of students for establishment - English - Disadvantaged
    public CodedDouble T_SCOPEEX_E_DIS_Est_Current_Num_Coded { get; set; }

    // Number of students for establishment - Maths - Disadvantaged
    public CodedDouble T_SCOPEEX_M_DIS_Est_Current_Num_Coded { get; set; }

    // A Level DisAdvantaged

    // Number of students for establishment - Disadvantaged - A Level
    public CodedDouble TALLPUP_ALEV_1618_DIS_Est_Current_Num_Coded { get; set; }

    // Progress score for establishment - Disadvantaged - A Level
    public CodedDouble VA_INS_ALEV_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment upper - Disadvantaged - A Level
    public CodedDouble UCI_INS_ALEV_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment lower - Disadvantaged - A Level
    public CodedDouble LCI_INS_ALEV_DIS_Est_Current_Num_Coded { get; set; }

    // Grade for establishment - Disadvantaged - A Level
    public CodedString TALLPPEGRD_ALEV_DIS_Est_Current { get; set; }

    // Points for establishment - Disadvantaged - A Level
    public CodedDouble TALLPPE_ALEV_1618_DIS_Est_Current_Num_Coded { get; set; }

    // Academic qualifications DisAdvantaged

    // Number of students for establishment - Disadvantaged - Academic qualifications
    public CodedDouble TALLPUP_ACAD_1618_DIS_Est_Current_Num_Coded { get; set; }

    // Progress score for establishment - Disadvantaged - Academic qualifications
    public CodedDouble VA_INS_ACAD_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment upper - Disadvantaged - Academic qualifications
    public CodedDouble UCI_INS_ACAD_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment lower - Disadvantaged - Academic qualifications
    public CodedDouble LCI_INS_ACAD_DIS_Est_Current_Num_Coded { get; set; }

    // Grade for establishment - Disadvantaged - Academic qualifications
    public CodedString TALLPPEGRD_ACAD_DIS_Est_Current { get; set; }

    // Points for establishment - Disadvantaged - Academic qualifications
    public CodedDouble TALLPPE_ACAD_1618_DIS_Est_Current_Num_Coded { get; set; }

    // Applied general qualifications DisAdvantaged

    // Number of students for establishment - Disadvantaged - Applied general qualifications
    public CodedDouble TALLPUP_AGEN_DIS_Est_Current_Num_Coded { get; set; }

    // Progress score for establishment - Disadvantaged - Applied general qualifications
    public CodedDouble VA_INS_AGEN_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment upper - Disadvantaged - Applied general qualifications
    public CodedDouble UCI_INS_AGEN_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment lower - Disadvantaged - Applied general qualifications
    public CodedDouble LCI_INS_AGEN_DIS_Est_Current_Num_Coded { get; set; }

    // Grade for establishment - Disadvantaged - Applied general qualifications
    public CodedString TALLPPEGRD_AGEN_DIS_Est_Current { get; set; }

    // Points for establishment - Disadvantaged - Applied general qualifications
    public CodedDouble TALLPPE_AGEN_DIS_Est_Current_Num_Coded { get; set; }

    // Tech Levels DisAdvantaged

    // Number of students for establishment - Disadvantaged - Tech Levels
    public CodedDouble TALLPUP_TECHLEV_DIS_Est_Current_Num_Coded { get; set; }

    // Progress score for establishment - Disadvantaged - Tech Levels
    public CodedDouble VA_INS_TECHLEV_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment upper - Disadvantaged - Tech Levels
    public CodedDouble UCI_INS_TECHLEV_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment lower - Disadvantaged - Tech Levels
    public CodedDouble LCI_INS_TECHLEV_DIS_Est_Current_Num_Coded { get; set; }

    // Grade for establishment - Disadvantaged - Tech Levels
    public CodedString TALLPPEGRD_TECHLEV_DIS_Est_Current { get; set; }

    // Points for establishment - Disadvantaged - Tech Levels
    public CodedDouble TALLPPE_TECHLEV_DIS_Est_Current_Num_Coded { get; set; }

    // Tech Certificates DisAdvantaged

    // Number of students for establishment - Disadvantaged - Tech Certificates
    public CodedDouble TALLPUP_TECHCERT_DIS_Est_Current_Num_Coded { get; set; }

    // Progress score for establishment - Disadvantaged - Tech Certificates
    public CodedDouble VA_INS_TECHCERT_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment upper - Disadvantaged - Tech Certificates
    public CodedDouble UCI_INS_TECHCERT_DIS_Est_Current_Num_Coded { get; set; }

    // Progress confidence interval for establishment lower - Disadvantaged - Tech Certificates
    public CodedDouble LCI_INS_TECHCERT_DIS_Est_Current_Num_Coded { get; set; }

    // Grade for establishment - Disadvantaged - Tech Certificates
    public CodedString TALLPPEGRD_TECHCERT_DIS_Est_Current { get; set; }

    // Points for establishment - Disadvantaged - Tech Certificates
    public CodedDouble TALLPPE_TECHCERT_DIS_Est_Current_Num_Coded { get; set; }

    // A Levels Retained and assessed measures

    // Number of students enrolled - A Levels
    public CodedDouble T_INSCOPE_ALEV_RET_Est_Current_Num_Coded { get; set; }

    // Percentage of students retained and assessed - A Levels - Current
    public CodedDouble PT_RET_ASSESSED_ALEV_Est_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - A Levels - Previous
    public CodedDouble PT_RET_ASSESSED_ALEV_Est_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - A Levels - Previous2
    public CodedDouble PT_RET_ASSESSED_ALEV_Est_Previous2_Pct_Coded { get; set; }

    // Academic qualifications Retained and assessed measures

    // Number of students enrolled - Academic qualifications
    public CodedDouble T_INSCOPE_ACAD_RET_Est_Current_Num_Coded { get; set; }

    // Percentage of students retained and assessed - Academic qualifications - Current
    public CodedDouble PT_RET_ASSESSED_ACAD_Est_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Academic qualifications - Previous
    public CodedDouble PT_RET_ASSESSED_ACAD_Est_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Academic qualifications - Previous2
    public CodedDouble PT_RET_ASSESSED_ACAD_Est_Previous2_Pct_Coded { get; set; }

    // Applied general qualifications Retained and assessed measures

    // Number of students enrolled - Applied general qualifications
    public CodedDouble T_INSCOPE_AGEN_RET_Est_Current_Num_Coded { get; set; }

    // Percentage of students retained and assessed - Applied general qualifications - Current
    public CodedDouble PT_RET_ASSESSED_AGEN_Est_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Applied general qualifications - Previous
    public CodedDouble PT_RET_ASSESSED_AGEN_Est_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Applied general qualifications - Previous2
    public CodedDouble PT_RET_ASSESSED_AGEN_Est_Previous2_Pct_Coded { get; set; }

    // Tech Levels Retained and assessed measures

    // Number of students enrolled - Tech Levels
    public CodedDouble T_INSCOPE_TECHLEV_RET_Est_Current_Num_Coded { get; set; }

    // Percentage of students retained and assessed - Tech Levels - Current
    public CodedDouble PT_RET_ASSESSED_TECHLEV_Est_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Tech Levels - Previous
    public CodedDouble PT_RET_ASSESSED_TECHLEV_Est_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Tech Levels - Previous2
    public CodedDouble PT_RET_ASSESSED_TECHLEV_Est_Previous2_Pct_Coded { get; set; }

    // Technical Certificates Retained and assessed measures

    // Number of students enrolled - Technical Certificates
    public CodedDouble T_INSCOPE_TECHCERT_RET_Est_Current_Num_Coded { get; set; }

    // Percentage of students retained and assessed - Technical Certificates - Current
    public CodedDouble PT_RET_ASSESSED_TECHCERT_Est_Current_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Technical Certificates - Previous
    public CodedDouble PT_RET_ASSESSED_TECHCERT_Est_Previous_Pct_Coded { get; set; }

    // Percentage of students retained and assessed - Technical Certificates - Previous2
    public CodedDouble PT_RET_ASSESSED_TECHCERT_Est_Previous2_Pct_Coded { get; set; }
}
