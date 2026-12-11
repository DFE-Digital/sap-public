-- AUTO-GENERATED MATERIALIZED VIEW: v_england_ks2_attainment

DROP MATERIALIZED VIEW IF EXISTS v_england_ks2_attainment;

CREATE MATERIALIZED VIEW v_england_ks2_attainment AS
WITH
src_1 AS (
    SELECT
        t."geographic_level" AS "Id",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Well Above Average' AND t."subject" = 'Maths' THEN t."percent_schools"::text END) AS "ProgBand_Math_Band1_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Above Average' AND t."subject" = 'Maths' THEN t."percent_schools"::text END) AS "ProgBand_Math_Band2_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Average' AND t."subject" = 'Maths' THEN t."percent_schools"::text END) AS "ProgBand_Math_Band3_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Below Average' AND t."subject" = 'Maths' THEN t."percent_schools"::text END) AS "ProgBand_Math_Band4_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Well Below Average' AND t."subject" = 'Maths' THEN t."percent_schools"::text END) AS "ProgBand_Math_Band5_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Well Above Average' AND t."subject" = 'Reading' THEN t."percent_schools"::text END) AS "ProgBand_Read_Band1_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Above Average' AND t."subject" = 'Reading' THEN t."percent_schools"::text END) AS "ProgBand_Read_Band2_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Average' AND t."subject" = 'Reading' THEN t."percent_schools"::text END) AS "ProgBand_Read_Band3_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Below Average' AND t."subject" = 'Reading' THEN t."percent_schools"::text END) AS "ProgBand_Read_Band4_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Well Below Average' AND t."subject" = 'Reading' THEN t."percent_schools"::text END) AS "ProgBand_Read_Band5_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Well Above Average' AND t."subject" = 'Writing' THEN t."percent_schools"::text END) AS "ProgBand_Writ_Band1_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Above Average' AND t."subject" = 'Writing' THEN t."percent_schools"::text END) AS "ProgBand_Writ_Band2_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Average' AND t."subject" = 'Writing' THEN t."percent_schools"::text END) AS "ProgBand_Writ_Band3_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Below Average' AND t."subject" = 'Writing' THEN t."percent_schools"::text END) AS "ProgBand_Writ_Band4_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."geographic_level" = 'National' AND t."time_period" = '202526' AND t."progress_banding" = 'Well Below Average' AND t."subject" = 'Writing' THEN t."percent_schools"::text END) AS "ProgBand_Writ_Band5_Eng_Current_Pct_Coded"
    FROM t_ks2_bandings_v100_2bd85151a3 t
    GROUP BY t."geographic_level"
)
,
src_2 AS (
    SELECT
        t."geographic_level" AS "Id",
        MAX(CASE WHEN t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."published_eligible_pupil_number"::text END) AS "TELIG_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."count_key_stage_2_disadvantaged_pupils"::text END) AS "TFSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."count_key_stage_2_pupils_not_disadvantaged"::text END) AS "TNOTFSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."total_count_pupils"::text END) AS "TOTPUPS_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."count_pupils_aged_11"::text END) AS "TPUPYEAR_Eng_Current_Num_Coded"
    FROM t_ks2_la_nat_informati_cd2c612fc7 t
    GROUP BY t."geographic_level"
)
,
src_3 AS (
    SELECT
        t."geographic_level" AS "Id",
        MAX(CASE WHEN t."breakdown_topic" = 'Average (2024 to 2026)' AND t."breakdown" = '3 year average' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "MAT_AVERAGE_3YR_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "MAT_AVERAGE_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Maths' AND t."time_period" = '202425' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "MAT_AVERAGE_Eng_Previous_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Maths' AND t."time_period" = '202324' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "MAT_AVERAGE_Eng_Previous2_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "MAT_AVERAGE_FSM6CLA1A_ENG_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Not known to be disadvantaged' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "MAT_AVERAGE_NOTFSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Grammar, punctuation and spelling' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTGPS_EXP_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Grammar, punctuation and spelling' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTGPS_HIGH_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Average (2024 to 2026)' AND t."breakdown" = '3 year average' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTRWM_EXP_3YR_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTRWM_EXP_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202425' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTRWM_EXP_Eng_Previous_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202324' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTRWM_EXP_Eng_Previous2_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTRWM_EXP_FSM6CLA1A_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Not known to be disadvantaged' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."expected_standard_pupil_percent"::text END) AS "PTRWM_EXP_NOTFSM6CLA1A_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Average (2024 to 2026)' AND t."breakdown" = '3 year average' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTRWM_HIGH_3YR_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTRWM_HIGH_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202425' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTRWM_HIGH_Eng_Previous_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202324' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTRWM_HIGH_Eng_Previous2_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTRWM_HIGH_FSM6CLA1A_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Not known to be disadvantaged' AND t."subject" = 'Reading, writing and maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."higher_standard_pupil_percent"::text END) AS "PTRWM_HIGH_NOTFSM6CLA1A_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Average (2024 to 2026)' AND t."breakdown" = '3 year average' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "READ_AVERAGE_3YR_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "READ_AVERAGE_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading' AND t."time_period" = '202425' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "READ_AVERAGE_Eng_Previous_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading' AND t."time_period" = '202324' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "READ_AVERAGE_Eng_Previous2_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "READ_AVERAGE_FSM6CLA1A_ENG_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'All pupils' AND t."breakdown" = 'Total' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Not known to be disadvantaged' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."average_scaled_score"::text END) AS "READ_AVERAGE_NOTFSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_FSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_FSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Disadvantaged status' AND t."breakdown" = 'Disadvantaged' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_FSM6CLA1A_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'First language' AND t."breakdown" = 'Known or believed to be other than English' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_EAL_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'First language' AND t."breakdown" = 'Known or believed to be other than English' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_EAL_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'First language' AND t."breakdown" = 'Known or believed to be other than English' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_EAL_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Sex' AND t."breakdown" = 'Boys' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_B_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Sex' AND t."breakdown" = 'Boys' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_B_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Sex' AND t."breakdown" = 'Boys' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_B_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Sex' AND t."breakdown" = 'Girls' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_G_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Sex' AND t."breakdown" = 'Girls' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_G_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Sex' AND t."breakdown" = 'Girls' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_G_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'Low attainment at key stage 2' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_LOW_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'Mid attainment at key stage 2' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_MID_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'High attainment at key stage 2' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_HIGH_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'Low attainment at key stage 2' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_LOW_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'Mid attainment at key stage 2' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_MID_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'High attainment at key stage 2' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_HIGH_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'Low attainment at key stage 2' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_LOW_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'Mid attainment at key stage 2' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_MID_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Prior attainment group' AND t."breakdown" = 'High attainment at key stage 2' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_HIGH_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Mobility status' AND t."breakdown" = 'Non mobile' AND t."subject" = 'Maths' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "MATPROG_MOBN_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Mobility status' AND t."breakdown" = 'Non mobile' AND t."subject" = 'Reading' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "READPROG_MOBN_Eng_Current_Num_Coded",
        MAX(CASE WHEN t."breakdown_topic" = 'Mobility status' AND t."breakdown" = 'Non mobile' AND t."subject" = 'Writing' AND t."time_period" = '202526' AND t."geographic_level" = 'National' AND t."establishment_type_group" = 'All state funded' THEN t."progress_measure_score"::text END) AS "WRITPROG_MOBN_Eng_Current_Num_Coded"
    FROM t_ks2_la_nat_attainmen_7b5b318df9 t
    GROUP BY t."geographic_level"
)
,
src_4 AS (
    SELECT
        t."geographic_level" AS "Id",
        MAX(CASE WHEN t."phase_type_grouping" = 'State-funded primary' AND t."hospital_school" = 'No' AND t."establishment_type" = 'Total' AND t."time_period" = '202425' AND t."geographic_level" = 'National' AND t."sen_provision" = 'Education, health and care plan' THEN t."pupil_percent"::text END) AS "PSENELE_Eng_Current_Pct_Coded",
        MAX(CASE WHEN t."phase_type_grouping" = 'State-funded primary' AND t."hospital_school" = 'No' AND t."establishment_type" = 'Total' AND t."time_period" = '202425' AND t."geographic_level" = 'National' AND t."sen_provision" = 'SEN support / SEN without an EHC plan' THEN t."pupil_percent"::text END) AS "PSENELK_Eng_Current_Pct_Coded"
    FROM t_sen_phase_type__9c901a9464 t
    GROUP BY t."geographic_level"
)
,
all_ids AS (
    SELECT "Id" FROM src_1
    UNION SELECT "Id" FROM src_2
    UNION SELECT "Id" FROM src_3
    UNION SELECT "Id" FROM src_4
)

SELECT
    a."Id" AS "Id",
    src_3."MAT_AVERAGE_3YR_Eng_Current_Num_Coded" AS "MAT_AVERAGE_3YR_Eng_Current_Num_Coded",
    src_3."MAT_AVERAGE_Eng_Current_Num_Coded" AS "MAT_AVERAGE_Eng_Current_Num_Coded",
    src_3."MAT_AVERAGE_Eng_Previous_Num_Coded" AS "MAT_AVERAGE_Eng_Previous_Num_Coded",
    src_3."MAT_AVERAGE_Eng_Previous2_Num_Coded" AS "MAT_AVERAGE_Eng_Previous2_Num_Coded",
    src_3."MAT_AVERAGE_FSM6CLA1A_ENG_Current_Num_Coded" AS "MAT_AVERAGE_FSM6CLA1A_ENG_Current_Num_Coded",
    src_3."MAT_AVERAGE_NOTFSM6CLA1A_Eng_Current_Num_Coded" AS "MAT_AVERAGE_NOTFSM6CLA1A_Eng_Current_Num_Coded",
    src_3."MATPROG_B_Eng_Current_Num_Coded" AS "MATPROG_B_Eng_Current_Num_Coded",
    src_3."MATPROG_EAL_Eng_Current_Num_Coded" AS "MATPROG_EAL_Eng_Current_Num_Coded",
    src_3."MATPROG_Eng_Current_Num_Coded" AS "MATPROG_Eng_Current_Num_Coded",
    src_3."MATPROG_FSM6CLA1A_Eng_Current_Num_Coded" AS "MATPROG_FSM6CLA1A_Eng_Current_Num_Coded",
    src_3."MATPROG_G_Eng_Current_Num_Coded" AS "MATPROG_G_Eng_Current_Num_Coded",
    src_3."MATPROG_HIGH_Eng_Current_Num_Coded" AS "MATPROG_HIGH_Eng_Current_Num_Coded",
    src_3."MATPROG_LOW_Eng_Current_Num_Coded" AS "MATPROG_LOW_Eng_Current_Num_Coded",
    src_3."MATPROG_MID_Eng_Current_Num_Coded" AS "MATPROG_MID_Eng_Current_Num_Coded",
    src_3."MATPROG_MOBN_Eng_Current_Num_Coded" AS "MATPROG_MOBN_Eng_Current_Num_Coded",
    src_1."ProgBand_Math_Band1_Eng_Current_Pct_Coded" AS "ProgBand_Math_Band1_Eng_Current_Pct_Coded",
    src_1."ProgBand_Math_Band2_Eng_Current_Pct_Coded" AS "ProgBand_Math_Band2_Eng_Current_Pct_Coded",
    src_1."ProgBand_Math_Band3_Eng_Current_Pct_Coded" AS "ProgBand_Math_Band3_Eng_Current_Pct_Coded",
    src_1."ProgBand_Math_Band4_Eng_Current_Pct_Coded" AS "ProgBand_Math_Band4_Eng_Current_Pct_Coded",
    src_1."ProgBand_Math_Band5_Eng_Current_Pct_Coded" AS "ProgBand_Math_Band5_Eng_Current_Pct_Coded",
    src_1."ProgBand_Read_Band1_Eng_Current_Pct_Coded" AS "ProgBand_Read_Band1_Eng_Current_Pct_Coded",
    src_1."ProgBand_Read_Band2_Eng_Current_Pct_Coded" AS "ProgBand_Read_Band2_Eng_Current_Pct_Coded",
    src_1."ProgBand_Read_Band3_Eng_Current_Pct_Coded" AS "ProgBand_Read_Band3_Eng_Current_Pct_Coded",
    src_1."ProgBand_Read_Band4_Eng_Current_Pct_Coded" AS "ProgBand_Read_Band4_Eng_Current_Pct_Coded",
    src_1."ProgBand_Read_Band5_Eng_Current_Pct_Coded" AS "ProgBand_Read_Band5_Eng_Current_Pct_Coded",
    src_1."ProgBand_Writ_Band1_Eng_Current_Pct_Coded" AS "ProgBand_Writ_Band1_Eng_Current_Pct_Coded",
    src_1."ProgBand_Writ_Band2_Eng_Current_Pct_Coded" AS "ProgBand_Writ_Band2_Eng_Current_Pct_Coded",
    src_1."ProgBand_Writ_Band3_Eng_Current_Pct_Coded" AS "ProgBand_Writ_Band3_Eng_Current_Pct_Coded",
    src_1."ProgBand_Writ_Band4_Eng_Current_Pct_Coded" AS "ProgBand_Writ_Band4_Eng_Current_Pct_Coded",
    src_1."ProgBand_Writ_Band5_Eng_Current_Pct_Coded" AS "ProgBand_Writ_Band5_Eng_Current_Pct_Coded",
    src_4."PSENELE_Eng_Current_Pct_Coded" AS "PSENELE_Eng_Current_Pct_Coded",
    src_4."PSENELK_Eng_Current_Pct_Coded" AS "PSENELK_Eng_Current_Pct_Coded",
    src_3."PTGPS_EXP_Eng_Current_Pct_Coded" AS "PTGPS_EXP_Eng_Current_Pct_Coded",
    src_3."PTGPS_HIGH_Eng_Current_Pct_Coded" AS "PTGPS_HIGH_Eng_Current_Pct_Coded",
    src_3."PTRWM_EXP_3YR_Eng_Current_Pct_Coded" AS "PTRWM_EXP_3YR_Eng_Current_Pct_Coded",
    src_3."PTRWM_EXP_Eng_Current_Pct_Coded" AS "PTRWM_EXP_Eng_Current_Pct_Coded",
    src_3."PTRWM_EXP_Eng_Previous_Pct_Coded" AS "PTRWM_EXP_Eng_Previous_Pct_Coded",
    src_3."PTRWM_EXP_Eng_Previous2_Pct_Coded" AS "PTRWM_EXP_Eng_Previous2_Pct_Coded",
    src_3."PTRWM_EXP_FSM6CLA1A_Eng_Current_Pct_Coded" AS "PTRWM_EXP_FSM6CLA1A_Eng_Current_Pct_Coded",
    src_3."PTRWM_EXP_NOTFSM6CLA1A_Eng_Current_Pct_Coded" AS "PTRWM_EXP_NOTFSM6CLA1A_Eng_Current_Pct_Coded",
    src_3."PTRWM_HIGH_3YR_Eng_Current_Pct_Coded" AS "PTRWM_HIGH_3YR_Eng_Current_Pct_Coded",
    src_3."PTRWM_HIGH_Eng_Current_Pct_Coded" AS "PTRWM_HIGH_Eng_Current_Pct_Coded",
    src_3."PTRWM_HIGH_Eng_Previous_Pct_Coded" AS "PTRWM_HIGH_Eng_Previous_Pct_Coded",
    src_3."PTRWM_HIGH_Eng_Previous2_Pct_Coded" AS "PTRWM_HIGH_Eng_Previous2_Pct_Coded",
    src_3."PTRWM_HIGH_FSM6CLA1A_Eng_Current_Pct_Coded" AS "PTRWM_HIGH_FSM6CLA1A_Eng_Current_Pct_Coded",
    src_3."PTRWM_HIGH_NOTFSM6CLA1A_Eng_Current_Pct_Coded" AS "PTRWM_HIGH_NOTFSM6CLA1A_Eng_Current_Pct_Coded",
    src_3."READ_AVERAGE_3YR_Eng_Current_Num_Coded" AS "READ_AVERAGE_3YR_Eng_Current_Num_Coded",
    src_3."READ_AVERAGE_Eng_Current_Num_Coded" AS "READ_AVERAGE_Eng_Current_Num_Coded",
    src_3."READ_AVERAGE_Eng_Previous_Num_Coded" AS "READ_AVERAGE_Eng_Previous_Num_Coded",
    src_3."READ_AVERAGE_Eng_Previous2_Num_Coded" AS "READ_AVERAGE_Eng_Previous2_Num_Coded",
    src_3."READ_AVERAGE_FSM6CLA1A_ENG_Current_Num_Coded" AS "READ_AVERAGE_FSM6CLA1A_ENG_Current_Num_Coded",
    src_3."READ_AVERAGE_NOTFSM6CLA1A_Eng_Current_Num_Coded" AS "READ_AVERAGE_NOTFSM6CLA1A_Eng_Current_Num_Coded",
    src_3."READPROG_B_Eng_Current_Num_Coded" AS "READPROG_B_Eng_Current_Num_Coded",
    src_3."READPROG_EAL_Eng_Current_Num_Coded" AS "READPROG_EAL_Eng_Current_Num_Coded",
    src_3."READPROG_Eng_Current_Num_Coded" AS "READPROG_Eng_Current_Num_Coded",
    src_3."READPROG_FSM6CLA1A_Eng_Current_Num_Coded" AS "READPROG_FSM6CLA1A_Eng_Current_Num_Coded",
    src_3."READPROG_G_Eng_Current_Num_Coded" AS "READPROG_G_Eng_Current_Num_Coded",
    src_3."READPROG_HIGH_Eng_Current_Num_Coded" AS "READPROG_HIGH_Eng_Current_Num_Coded",
    src_3."READPROG_LOW_Eng_Current_Num_Coded" AS "READPROG_LOW_Eng_Current_Num_Coded",
    src_3."READPROG_MID_Eng_Current_Num_Coded" AS "READPROG_MID_Eng_Current_Num_Coded",
    src_3."READPROG_MOBN_Eng_Current_Num_Coded" AS "READPROG_MOBN_Eng_Current_Num_Coded",
    src_2."TELIG_Eng_Current_Num_Coded" AS "TELIG_Eng_Current_Num_Coded",
    src_2."TFSM6CLA1A_Eng_Current_Num_Coded" AS "TFSM6CLA1A_Eng_Current_Num_Coded",
    src_2."TNOTFSM6CLA1A_Eng_Current_Num_Coded" AS "TNOTFSM6CLA1A_Eng_Current_Num_Coded",
    src_2."TOTPUPS_Eng_Current_Num_Coded" AS "TOTPUPS_Eng_Current_Num_Coded",
    src_2."TPUPYEAR_Eng_Current_Num_Coded" AS "TPUPYEAR_Eng_Current_Num_Coded",
    src_3."WRITPROG_B_Eng_Current_Num_Coded" AS "WRITPROG_B_Eng_Current_Num_Coded",
    src_3."WRITPROG_EAL_Eng_Current_Num_Coded" AS "WRITPROG_EAL_Eng_Current_Num_Coded",
    src_3."WRITPROG_Eng_Current_Num_Coded" AS "WRITPROG_Eng_Current_Num_Coded",
    src_3."WRITPROG_FSM6CLA1A_Eng_Current_Num_Coded" AS "WRITPROG_FSM6CLA1A_Eng_Current_Num_Coded",
    src_3."WRITPROG_G_Eng_Current_Num_Coded" AS "WRITPROG_G_Eng_Current_Num_Coded",
    src_3."WRITPROG_HIGH_Eng_Current_Num_Coded" AS "WRITPROG_HIGH_Eng_Current_Num_Coded",
    src_3."WRITPROG_LOW_Eng_Current_Num_Coded" AS "WRITPROG_LOW_Eng_Current_Num_Coded",
    src_3."WRITPROG_MID_Eng_Current_Num_Coded" AS "WRITPROG_MID_Eng_Current_Num_Coded",
    src_3."WRITPROG_MOBN_Eng_Current_Num_Coded" AS "WRITPROG_MOBN_Eng_Current_Num_Coded"
FROM all_ids a
LEFT JOIN src_1 ON src_1."Id" = a."Id"
LEFT JOIN src_2 ON src_2."Id" = a."Id"
LEFT JOIN src_3 ON src_3."Id" = a."Id"
LEFT JOIN src_4 ON src_4."Id" = a."Id"
;
