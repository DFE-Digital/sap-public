namespace SAPPub.Web.Constants;

public static class Constants
{
    public const string Yes = "Yes";
    public const string No = "No";
    public const string LocalCouncilAverage = "Local council average";
    public const string Average = "average";
    public const string EnglandAverage = "England average";
    public const string SchoolOrCollege = "School or college";
    public const string NotRecorded = "Not recorded";
    public const string NotAvailable = "Not available";

    public const string NotApplicable = "Not applicable";
    public const string ActionCompare = "Compare";
    public const string ActionRemove = "Remove";
    public const string ThreeYearAverageHeading = "Three year average";
    public const string ThreeYearAverageDescription = "The three-year average helps show a school's performance over time. It reduces the impact of variations in individual years, such as a small class size, by being weighted by the number of pupils in each year.";
    public const string AllPupils = "All pupils at the school";

    public const string CurrentYear = "2024 to 2025";
    public const string PreviousYear = "2023 to 2024";
    public const string TwoYearsAgo = "2022 to 2023";

    // TempData Key Constants
    public const string CookiesConfirmation = "CookiesConfirmation";
    public const string BannerAddSuccess = "BannerAddSuccess";
    public const string BannerRemoveSuccess = "BannerRemoveSuccess";
    public const string ComparisionLimtReached = "ComparisionLimtReached";
    public const string SelectedEstablishmentUrns = "SelectedEstablishmentUrns";
    public const string SelectedSchoolsForRemoval = "SelectedSchoolsForRemoval";
    public const string RemovedSchoolsCount = "RemovedSchoolsCount";
    public const string BannerModel = "BannerModel";
    public const string SubmitAction = "SubmitAction";

    // HttpContext Key Constants
    public const string Establishments = "Establishments";

    // Chart colours
    public const string EstablishmentChartColour = "#A285D1";
    public const string EnglandAverageChartColour = "#28A197";
    public static readonly string[] ChartColours = { "#A285D1", "#12436D", "#28A197" };

    // School comparison labels/text
    public const string Save = "Save";
    public const string Saved = "Saved";
    public const string MySchoolsSave = "Save to my schools list";
    public const string MySchoolsSaved = "Saved to my schools list";

    public const string MySchoolsListLimitExceeded = "You can only add 100 schools to your list. To add another, you must first remove a school.";
    public const string EditYourSchoolsList = "Edit your schools list";
    public const string CompareYourSchools = "Comparing your schools";

    // Managed Feature Names
    public const string EstablishmentComparisonEnabled = "EstablishmentComparisonEnabled";
    public const string Enable16to19 = "Enable16to19";
    public const string EnablePrimary = "EnablePrimary";
    public const string EnableSecondaryGrade7 = "EnableSecondaryGrade7";
    public const string EnableOverview = "EnableOverview";
    public const string EnableRetentionMeasure = "EnableRetentionMeasure";


    // Accessibility
    public const string ScreenReaderUseTable = "Screen reader users, please view this information as a table.";

    public const string LegendExplainer = "The legend is the same order as the bars in each cluster";

    //Caveats
    public const string Ks2MiddleSchoolProgressCaveat = "We know from published performance data that pupils at middle schools, on average, have lower progress scores at the end of key stage 2 than pupils at primary schools. Also, due to the age range of pupils at middle schools, pupils will have only attended a middle school for a short time before they take their key stage 2 tests and will still have a number of years left at the school. This should be taken into account when comparing their results to schools which start educating their pupils from the beginning of key stage 1.";
}
