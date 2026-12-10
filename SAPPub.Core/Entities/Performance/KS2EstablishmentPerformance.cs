using SAPPub.Core.ValueObjects;
using System.Diagnostics.CodeAnalysis;

namespace SAPPub.Core.Entities.Performance;

[ExcludeFromCodeCoverage]
public class KS2EstablishmentPerformance
{
    public string Id { get; set; } = string.Empty;

    public CodedString MATPROG_DESCR_Est_Previous2_Num_Coded { get; set; }
    public CodedString READPROG_DESCR_Est_Previous2_Num_Coded { get; set; }
    public CodedString WRITPROG_DESCR_Est_Previous2_Num_Coded { get; set; }
    // Current year bandings (1-5)
    public CodedString MATPROG_DESCR_Est_Current_Num_Coded { get; set; }
    public CodedString READPROG_DESCR_Est_Current_Num_Coded { get; set; }
    public CodedString WRITPROG_DESCR_Est_Current_Num_Coded { get; set; }
    // Current year progress significance (1 = significant, 0 = not significant)
    public CodedString MATPROG_SIGNIFICANCE_Est_Current_Num_Coded { get; set; }
    public CodedString READPROG_SIGNIFICANCE_Est_Current_Num_Coded { get; set; }
    public CodedString WRITPROG_SIGNIFICANCE_Est_Current_Num_Coded { get; set; }

    public CodedDouble MAT_AVERAGE_Est_Current_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_Est_Previous_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_3YR_Est_Current_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_B_Est_Current_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_EAL_Est_Current_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_FSM6CLA1A_Est_Current_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_G_Est_Current_Num_Coded { get; set; }
    public CodedDouble MAT_AVERAGE_MOBN_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble MATPROG_Est_Previous_Num_Coded { get; set; }
    public CodedDouble MATPROG_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_FSM6CLA1A_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_EAL_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_G_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_B_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_LOW_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_MID_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_HIGH_Est_Current_Num_Coded { get; set; }

    public CodedDouble MATPROG_MOBN_Est_Current_Num_Coded { get; set; }
    public CodedDouble MATPROG_LOWER_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble MATPROG_UPPER_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble PTGPS_EXP_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTGPS_HIGH_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_Est_Previous2_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_Est_Previous_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_3YR_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_B_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_EAL_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_FSM6CLA1A_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_G_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_EXP_MOBN_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_Est_Previous2_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_Est_Previous_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_3YR_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_B_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_EAL_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_FSM6CLA1A_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_G_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PTRWM_HIGH_MOBN_Est_Current_Pct_Coded { get; set; }
    public CodedDouble READ_AVERAGE_Est_Current_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_Est_Previous_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_3YR_Est_Current_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_B_Est_Current_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_EAL_Est_Current_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_FSM6CLA1A_Est_Current_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_G_Est_Current_Num_Coded { get; set; }
    public CodedDouble READ_AVERAGE_MOBN_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble READPROG_Est_Previous_Num_Coded { get; set; }
    public CodedDouble READPROG_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_FSM6CLA1A_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_EAL_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_B_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_G_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_LOW_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_MID_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_HIGH_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_MOBN_Est_Current_Num_Coded { get; set; }
    public CodedDouble READPROG_LOWER_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble READPROG_UPPER_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble WRITPROG_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble WRITPROG_Est_Previous_Num_Coded { get; set; }
    public CodedDouble WRITPROG_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_FSM6CLA1A_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_EAL_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_B_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_G_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_LOW_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_MID_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_HIGH_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_MOBN_Est_Current_Num_Coded { get; set; }
    public CodedDouble WRITPROG_LOWER_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble WRITPROG_UPPER_Est_Previous2_Num_Coded { get; set; }
    public CodedDouble BELIG_Est_Current_Num_Coded { get; set; }
    public CodedDouble GELIG_Est_Current_Num_Coded { get; set; }
    public CodedDouble PSENELE_Est_Current_Pct_Coded { get; set; }
    public CodedDouble PSENELK_Est_Current_Pct_Coded { get; set; }
    public CodedDouble TEALGRP2_Est_Current_Num_Coded { get; set; }
    public CodedDouble TELIG_Est_Current_Num_Coded { get; set; }
    public CodedDouble TPUPYEAR_Est_Current_Num_Coded { get; set; }
    public CodedDouble TFSM6CLA1A_Est_Current_Num_Coded { get; set; }
    public CodedDouble TMOBN_Est_Current_Num_Coded { get; set; }
    public CodedDouble PTRWM_Low_Exp_St_Pup_Pct_Coded { get; set; }
    public CodedDouble PTRWM_Low_Hgr_St_Pup_Pct_Coded { get; set; }
    public CodedDouble PTRWM_Med_Exp_St_Pup_Pct_Coded { get; set; }
    public CodedDouble PTRWM_Med_Hgr_St_Pup_Pct_Coded { get; set; }
    public CodedDouble PTRWM_High_Exp_St_Pup_Pct_Coded { get; set; }
    public CodedDouble PTRWM_High_Hgr_St_Pup_Pct_Coded { get; set; }
    public CodedDouble PTR_Low_Avg_Scr_Pct_Coded { get; set; }
    public CodedDouble PTM_Low_Avg_Scr_Pct_Coded { get; set; }
    public CodedDouble PTR_Mid_Avg_Scr_Pct_Coded { get; set; }
    public CodedDouble PTM_Mid_Avg_Scr_Pct_Coded { get; set; }
    public CodedDouble PTR_High_Avg_Scr_Pct_Coded { get; set; }
    public CodedDouble PTM_High_Avg_Scr_Pct_Coded { get; set; }

    // Current year eligible pupil counts (for progress bandings) - comes from the readcov, writecov and mathscov columns
    public CodedDouble READPROG_ELIG_Est_Current_Pct_Coded { get; set; }
    public CodedDouble WRITPROG_ELIG_Est_Current_Pct_Coded { get; set; }
    public CodedDouble MATPROG_ELIG_Est_Current_Pct_Coded { get; set; }
}
